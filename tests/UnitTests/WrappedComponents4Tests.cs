using System.Numerics;
using Interference.QuantumMaths;
using Interference.QuantumMaths.QMComponents;

namespace UnitTests;

using PortsDict = System.Collections.Generic.Dictionary<QMDirections.Direction, QMBeam>;

internal class QmcBeamSource4Tests(QMDirections.Direction direction, Complex state) : QMCBeamSource(direction, state)
{
    public new PortsDict InPorts => InPortsInner;
    public new PortsDict OutPorts => OutPortsInner;
}

internal class QmcBeamSplitter4Tests(QMDirections.Direction direction) : QMCBeamSplitter(direction, QMCalculator.BeamSplitterType.HalfSilveredMirror)
{
    public new PortsDict InPorts => InPortsInner;
    public new PortsDict OutPorts => OutPortsInner;
}

internal class QmcFullMirror4Tests(QMDirections.Direction direction, QMCalculator.MirrorType type) : QMCFullMirror(direction, type)
{
    public new PortsDict InPorts => InPortsInner;
    public new PortsDict OutPorts => OutPortsInner;
}





