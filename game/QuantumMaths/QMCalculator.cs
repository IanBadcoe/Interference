using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Godot;
using MathNet.Numerics;

namespace Interference.QuantumMaths;

public static class QMCalculator
{
    public const int MAX_PASSES = 1000;

    public enum BeamSplitterType
    {
        HalfSilveredMirror,
        PrismCube
    }

    public enum MirrorType
    {
        OneSided,
        TwoSided
    }

    public static int Calculate(ICollection<QMComponent> components, int max_passes = MAX_PASSES)
    {
        var count = 0;
        while(!CalculationStep(components) && count < max_passes)
            count++;

        return count;
    }

    // useful to be able to investigate the convergence process
    public static bool CalculationStep(ICollection<QMComponent> components)
    {
        foreach (var comp in components)
        {
            comp.Calculate();
        }
        
        return components.All(x => x.IsConverged());
    }

    private static bool CalculateComponentStep(QMComponent comp)
    {

        return comp.IsConverged();
    }

    public static Complex MoveForward(Complex state, float distance)
    {
        var phase_shift = (distance - Mathf.Floor(distance)) * 2 * Mathf.Pi;

        var ret_state = state;

        if (phase_shift != 0)   // let's avoid rounding errors if we do not need to do a calculation
        {
            ret_state *= Complex.FromPolarCoordinates(1.0, phase_shift);
        }

        return ret_state;
    }

    public static Complex MoveBackwards(Complex state, float distance)
    {
        var phase_shift = (distance - Mathf.Floor(distance)) * 2 * Mathf.Pi;

        var ret_state = state;

        if (phase_shift != 0)   // let's avoid rounding errors if we do not need to do a calculation
        {
            ret_state *= Complex.FromPolarCoordinates(1.0, -phase_shift);
        }

        return ret_state;
    }
    
    // opposite pairs, such as NE and SW are equivalent if TwoSided is also set
    // otherwise, we only reflect *to/from* the direction given here
    public static Matrix4x4 BuildMirrorMatrix(QMDirections.Direction direction, QMCalculator.MirrorType type)
    {
        // array rows and columns are in the order E, N, W, S...

        var values = direction switch
        {
            QMDirections.Direction.E => new Complex[,]
            {
                { Complex.One, Complex.Zero, Complex.Zero, Complex.Zero },
                { Complex.Zero, Complex.Zero, Complex.Zero, Complex.Zero },
                { Complex.Zero, Complex.Zero, Complex.Zero, Complex.Zero },
                { Complex.Zero, Complex.Zero, Complex.Zero, Complex.Zero }
            },
            QMDirections.Direction.NE => new Complex[,]
            {
                { Complex.Zero, Complex.One, Complex.Zero, Complex.Zero },
                { Complex.One, Complex.Zero, Complex.Zero, Complex.Zero },
                { Complex.Zero, Complex.Zero, Complex.Zero, Complex.Zero },
                { Complex.Zero, Complex.Zero, Complex.Zero, Complex.Zero }
            },
            QMDirections.Direction.N => new Complex[,]
            {
                { Complex.Zero, Complex.Zero, Complex.Zero, Complex.Zero },
                { Complex.Zero, Complex.One, Complex.Zero, Complex.Zero },
                { Complex.Zero, Complex.Zero, Complex.Zero, Complex.Zero },
                { Complex.Zero, Complex.Zero, Complex.Zero, Complex.Zero }
            },
            QMDirections.Direction.NW => new Complex[,]
            {
                { Complex.Zero, Complex.Zero, Complex.Zero, Complex.Zero },
                { Complex.Zero, Complex.Zero, Complex.One, Complex.Zero },
                { Complex.Zero, Complex.One, Complex.Zero, Complex.Zero },
                { Complex.Zero, Complex.Zero, Complex.Zero, Complex.Zero }
            },
            QMDirections.Direction.W => new Complex[,]
            {
                { Complex.Zero, Complex.Zero, Complex.Zero, Complex.Zero },
                { Complex.Zero, Complex.Zero, Complex.Zero, Complex.Zero },
                { Complex.Zero, Complex.Zero, Complex.One, Complex.Zero },
                { Complex.Zero, Complex.Zero, Complex.Zero, Complex.Zero }
            },
            QMDirections.Direction.SW => new Complex[,]
            {
                { Complex.Zero, Complex.Zero, Complex.Zero, Complex.Zero },
                { Complex.Zero, Complex.Zero, Complex.Zero, Complex.Zero },
                { Complex.Zero, Complex.Zero, Complex.Zero, Complex.One },
                { Complex.Zero, Complex.Zero, Complex.One, Complex.Zero }
            },
            QMDirections.Direction.S => new Complex[,]
            {
                { Complex.Zero, Complex.Zero, Complex.Zero, Complex.Zero },
                { Complex.Zero, Complex.Zero, Complex.Zero, Complex.Zero },
                { Complex.Zero, Complex.Zero, Complex.Zero, Complex.Zero },
                { Complex.Zero, Complex.Zero, Complex.Zero, Complex.One }
            },
            QMDirections.Direction.SE => new Complex[,]
            {
                { Complex.Zero, Complex.Zero, Complex.Zero, Complex.One },
                { Complex.Zero, Complex.Zero, Complex.Zero, Complex.Zero },
                { Complex.Zero, Complex.Zero, Complex.Zero, Complex.Zero },
                { Complex.One, Complex.Zero, Complex.Zero, Complex.Zero }
            },
            _ => null
        };

        var ret = new Matrix4x4(values);

        if (type == QMCalculator.MirrorType.TwoSided)
        {
            ret -= BuildMirrorMatrix(QMDirections.Reverse(direction), QMCalculator.MirrorType.OneSided);
        }

        return ret;
    }

    public static Matrix4x4 BuildSplitterMatrix(QMDirections.Direction direction, BeamSplitterType type)
    {
        switch(type)
        {
            case BeamSplitterType.HalfSilveredMirror:
                return (BuildMirrorMatrix(direction, QMCalculator.MirrorType.TwoSided)
                        + BuildTransmissionMatrix()) / Mathf.Sqrt2;
            case BeamSplitterType.PrismCube:
                return BuildPrismCubeSplitterMatrix(direction);
            default:
                throw new ArgumentOutOfRangeException(nameof(type), type, null);
        }
    }

    static Matrix4x4 BuildPrismCubeSplitterMatrix(QMDirections.Direction direction)
    {
        // complete 180 degree symmetry
        if ((int)direction > 3)
        {
            direction = QMDirections.Subtract(direction, 4);
        }

        Complex[,] values = direction switch
        {
            QMDirections.Direction.E => new[,]
            {
                { Complex.ImaginaryOne, Complex.Zero, Complex.One, Complex.Zero },
                { Complex.Zero, Complex.Zero, Complex.Zero, Complex.Zero },
                { Complex.One, Complex.Zero, Complex.ImaginaryOne, Complex.Zero },
                { Complex.Zero, Complex.Zero, Complex.Zero, Complex.Zero }
            },
            QMDirections.Direction.NE => new[,]
            {
                { Complex.Zero, Complex.ImaginaryOne, Complex.One, Complex.Zero },
                { Complex.ImaginaryOne, Complex.Zero, Complex.Zero, Complex.One },
                { Complex.One, Complex.Zero, Complex.Zero, Complex.ImaginaryOne },
                { Complex.Zero, Complex.One, Complex.ImaginaryOne, Complex.Zero }
            },
            QMDirections.Direction.N => new[,]
            {
                { Complex.Zero, Complex.Zero, Complex.Zero, Complex.Zero },
                { Complex.Zero, Complex.ImaginaryOne, Complex.Zero, Complex.One },
                { Complex.Zero, Complex.Zero, Complex.Zero, Complex.Zero },
                { Complex.Zero, Complex.One, Complex.Zero, Complex.ImaginaryOne }
            },
            QMDirections.Direction.NW => new[,]
            {
                { Complex.Zero, Complex.Zero, Complex.One, Complex.ImaginaryOne },
                { Complex.Zero, Complex.Zero, Complex.ImaginaryOne, Complex.One },
                { Complex.One, Complex.ImaginaryOne, Complex.Zero, Complex.Zero },
                { Complex.ImaginaryOne, Complex.One, Complex.Zero, Complex.Zero }
            },
            _ => throw new InvalidOperationException()
        };

        return new Matrix4x4(values) / Mathf.Sqrt2;
    }

    public static Matrix4x4 BuildTransmissionMatrix()
    {
        var values = new Complex[,]
        {
            { Complex.Zero, Complex.Zero,  Complex.One, Complex.Zero },
            { Complex.Zero, Complex.Zero, Complex.Zero, Complex.One },
            { Complex.One, Complex.Zero, Complex.Zero, Complex.Zero },
            { Complex.Zero,  Complex.One, Complex.Zero, Complex.Zero },
        };

        return new(values);
    }

    public static bool ComplexEquality(Complex expected, Complex actual, float threshold = 0)
    {
        return (actual - expected).MagnitudeSquared() < threshold * threshold;
    }
}