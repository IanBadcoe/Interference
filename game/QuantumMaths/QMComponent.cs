using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Numerics;
using Godot_Util;

namespace Interference.QuantumMaths;

using PortsDict = Dictionary<QMDirections.Direction, QMBeam>;
using ReadOnlyPortsDict = IReadOnlyDictionary<QMDirections.Direction, QMBeam>;
using ComplexDict = Dictionary<QMDirections.Direction, Complex>;
using ReadOnlyComplexDict = IReadOnlyDictionary<QMDirections.Direction, Complex>;
using ComplexDictionaryKVP = KeyValuePair<QMDirections.Direction, Complex>;

public abstract class QMComponent(QMDirections.Direction direction, string name)
{
    const double ConvergenceThreshold = 0.001;

    static readonly QMComplexToleranceComparer Tol = new();

    // Ports are named for the direction they face, not the direction of the beam they are receiving
    // So InPorts[E] receives a W-going beam,
    // and OutPorts[E] emits a E-going one
    //
    // (currently the only note of a beam direction is the orientation of the ports is connects
    //  but if we need that in the QMBeam too, it should be trivial to add...)
    protected readonly PortsDict InPortsInner = new()
    {
        { QMDirections.Direction.E, null },
        { QMDirections.Direction.N, null },
        { QMDirections.Direction.W, null },
        { QMDirections.Direction.S, null },
    };

    public ReadOnlyPortsDict InPorts => InPortsInner;

    protected readonly PortsDict OutPortsInner = new()
    {
        { QMDirections.Direction.E, null },
        { QMDirections.Direction.N, null },
        { QMDirections.Direction.W, null },
        { QMDirections.Direction.S, null },
    };
    
    public ReadOnlyPortsDict OutPorts => OutPortsInner;

    public ReadOnlyComplexDict InAmplitudes
    {
        get
        {
            return new ReadOnlyDictionary<QMDirections.Direction, Complex>(
                new ComplexDict(InPorts.Select(x
                    => new ComplexDictionaryKVP(x.Key, x.Value?.End ?? Complex.Zero))
                )
            );
        }
    }

    public ReadOnlyComplexDict OutAmplitudes
    {
        get
        {
            return new ReadOnlyDictionary<QMDirections.Direction, Complex>(
                new ComplexDict(OutPorts.Select(x
                    => new ComplexDictionaryKVP(x.Key, x.Value?.Start ?? Complex.Zero))
                )
            );
        }
    }
    
    // when the InPorts do not change between two evaluation cycles, then (according to this component, at least)
    // we have converged (but we need _all_ components to converge to really know)
    readonly ComplexDict InPortArchive = new()
    {
        { QMDirections.Direction.E, Complex.Zero },
        { QMDirections.Direction.N, Complex.Zero },
        { QMDirections.Direction.W, Complex.Zero },
        { QMDirections.Direction.S, Complex.Zero },
    };

    protected bool HasCalculated { get; private set; }

    public string Name { get; private set; } = name;

    public QMDirections.Direction Direction { get; set; } = direction;

    public void Calculate()
    {
        CalculateInner();

        HasCalculated = true;
    }
    
    protected abstract void CalculateInner();

    public virtual bool IsConverged()
    {
        if (!HasCalculated)
        {
            return false;
        }
        
        var ret = true;

        foreach(var dir in QMDirections.OrthogonalDirections)
        {
            var port = InPorts[dir];
            if (port == null) continue;                             // InPorts with no QMBeam are fixed at zero
            
            var prev_port_start = InPortArchive[dir];       // initialized with zero, if we did not receive
                                                                    // anything different to that, then we didn't
                                                                    // change (yet)
                                                                    
            if (!Tol.Equals(prev_port_start, InPorts[dir].End))
            {
                ret = false;
            }

            InPortArchive[dir] = port.Start;
        }

        return ret;
    }

    protected QMState GatherInputs()
    {
        Util.Assert(InPorts.Count == 4);
        
        return new QMState(InPorts.OrderBy(x => x.Key).Select(x => x.Value != null ? x.Value.End : new Complex()));
    }

    protected void ScatterOutputs(QMState qmState)
    {
        Util.Assert(OutPorts.Count == 4);
        
        foreach(var dir in QMDirections.OrthogonalDirections)
        {
            var port = OutPorts[dir];

            if (port != null)
            {
                port.Start = qmState[dir];
            }
        }
    }
    
#region Ports and Beams

    public (QMBeam out_beam, QMBeam in_beam) Connect(
        QMComponent other,
        QMDirections.Direction direction, float length)
    {
        var out_beam = OutConnectInternal(this, other, direction, length);
        var in_beam = OutConnectInternal(other, this, QMDirections.Reverse(direction), length);

        return (out_beam, in_beam);
    }

    static QMBeam OutConnectInternal(QMComponent start, QMComponent end, QMDirections.Direction direction, float length)
    {
        if (start == null && end == null)
        {
            throw new ArgumentNullException(nameof(start), "Start and end cannot both be null");
        }

        var rev_direction = QMDirections.Reverse(direction);

        end?.DisconnectIn(rev_direction);
        start?.DisconnectOut(direction);

        if (start == null || end == null)
        {
            return null;
        }

        var beam = new QMBeam(start, end, length);
        start.OutPortsInner[direction] = beam;
        end.InPortsInner[rev_direction] = beam;

        return beam;
    }

    void DisconnectIn(QMDirections.Direction direction)
    {
        var existing_beam = InPorts[direction];

        if (existing_beam != null)
        {
            existing_beam.From.OutPortsInner[QMDirections.Reverse(direction)] = null;
        }
        
        InPortsInner[direction] = null;
    }

    void DisconnectOut(QMDirections.Direction direction)
    {
        var existing_beam = OutPorts[direction];

        if (existing_beam != null)
        {
            existing_beam.To.InPortsInner[QMDirections.Reverse(direction)] = null;
        }
        
        OutPortsInner[direction] = null;
    }
    
    public void Disconnect(QMDirections.Direction direction)
    {
        Connect(null, direction, 0);
    }
#endregion Ports and Beams
}
