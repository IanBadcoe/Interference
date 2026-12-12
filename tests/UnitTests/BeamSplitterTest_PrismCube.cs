using System.Numerics;
using Godot;
using Interference.QuantumMaths;
using Interference.QuantumMaths.QMComponents;

namespace UnitTests;

public class BeamSplitterTest_PrismCube
{
    readonly QMComplexToleranceComparer Tol = new();
    
    // A splitter made from two prisms has to have a 90 degree phase difference between
    // the transmitted and reflected beams, so I chose:
    // - transmitted - no shift
    // - reflected - + 90 degrees

    [Fact]
    public void AnOrthogonalSplitterTransmitsHalfAndReturnsHalf()
    {
        foreach(var dir in QMDirections.OrthogonalDirections)
        {
            var rev_dir = QMDirections.Reverse(dir);
            var expected = Complex.One / Mathf.Sqrt2;
        
            var splitter = new QMCBeamSplitter(rev_dir, QMCalculator.BeamSplitterType.PrismCube);
            var source = new QMCBeamSource(dir, Complex.One);
            var dest = new QMCPassiveAbsorber();

            source.Connect(splitter, dir, 1);
            splitter.Connect(dest, dir, 1);

            var passes = QMCalculator.Calculate([source, splitter, dest]);
            
            Assert.True(passes <= 3);
            
            // half amplitude returning to source (which ignores it, but we can examine the value)
            Assert.Equal(expected * Complex.ImaginaryOne, source.InPorts[dir].End, Tol);
            // half amplitude transmitted to dest
            Assert.Equal(expected, dest.InPorts[rev_dir].End, Tol);
        }
    }
    
    [Fact]
    public void AReversedOrthogonalSplitterTransmitsHalfAndReturnsHalf()
    {
        foreach(var dir in QMDirections.OrthogonalDirections)
        {
            var rev_dir = QMDirections.Reverse(dir);
            var expected = Complex.One / Mathf.Sqrt2;
        
            var splitter = new QMCBeamSplitter(dir, QMCalculator.BeamSplitterType.PrismCube);
            var source = new QMCBeamSource(dir, Complex.One);
            var dest = new QMCPassiveAbsorber();

            source.Connect(splitter, dir, 1);
            splitter.Connect(dest, dir, 1);

            var passes = QMCalculator.Calculate([source, splitter, dest]);
            
            Assert.True(passes <= 3);
            
            // half amplitude returning to source, phase-shifted (which ignores it, but we can examine the value)
            Assert.Equal(expected * Complex.ImaginaryOne, source.InPorts[dir].End, Tol);
            // half amplitude transmitted to dest
            Assert.Equal(expected, dest.InPorts[rev_dir].End, Tol);
        }
    }
    
    [Fact]
    public void DiagonalSplitterTransmitsHalfAndReflectsHalf()
    {
        foreach (var dir in QMDirections.DiagonalDirections)
        {
            var expected = Complex.One / Mathf.Sqrt2;

            // these directions are easy to screw up, these two are the directions
            // viewed from the mirror
            var in_dir = QMDirections.Subtract(dir, 1);
            var reflect_dir = QMDirections.Add(dir, 1);
            var transmit_dir = QMDirections.Reverse(in_dir);
            
            //                    S -- sends in direction Reverse(in_dir)
            //                    |
            //                   \|
            //                    \--(reflected)-->D1  
            //                 /  |\                 \
            //                /   |                    receives from direction Reverse(reflect_dir)
            //  mirror detail     v
            //                    d2 -- receives from direction Reverse(transmit_dir)
            //      in_dir
            //        ^
            //        |
            //        M--> reflect_dir
            //        |
            //        v
            //   transmit_dir
            
            var source = new QMCBeamSource(QMDirections.Reverse(in_dir), Complex.One);
            var splitter = new QMCBeamSplitter(dir, QMCalculator.BeamSplitterType.PrismCube);
            var dest1 = new QMCPassiveAbsorber();
            var dest2 = new QMCPassiveAbsorber();
            
            splitter.Connect(source, in_dir, 1);
            splitter.Connect(dest1, reflect_dir, 1);
            splitter.Connect(dest2, transmit_dir, 1);
            
            var passes = QMCalculator.Calculate([source, splitter, dest1, dest2]);
            
            Assert.True(passes <= 3);
            
            Assert.Equal(expected * Complex.ImaginaryOne, dest1.InPorts[QMDirections.Reverse(reflect_dir)].End, Tol);
            Assert.Equal(expected, dest2.InPorts[QMDirections.Reverse(transmit_dir)].End, Tol);
        }
    }
    
    
    [Fact]
    public void ReverseDiagonalSplitterTransmitsHalfAndReflectsHalf()
    {
        foreach (var dir in QMDirections.DiagonalDirections)
        {
            var expected = Complex.One / Mathf.Sqrt2;

            // these directions are easy to screw up, these two are the directions
            // viewed from the mirror
            var in_dir = QMDirections.Subtract(dir, 1);
            var reflect_dir = QMDirections.Add(dir, 1);
            var transmit_dir = QMDirections.Reverse(in_dir);
            
            //                    S -- sends in direction Reverse(in_dir)
            //                    |
            //                   \|
            //                    \--(reflected)-->D1  
            //                 /  |\                 \
            //                /   |                    receives from direction Reverse(reflect_dir)
            //  mirror detail     v
            //                    d2 -- receives from direction Reverse(transmit_dir)
            //      in_dir
            //        ^
            //        |
            //        M--> reflect_dir
            //        |
            //        v
            //   transmit_dir
            
            var source = new QMCBeamSource(QMDirections.Reverse(in_dir), Complex.One);
            var splitter = new QMCBeamSplitter(QMDirections.Reverse(dir), QMCalculator.BeamSplitterType.PrismCube);
            var dest1 = new QMCPassiveAbsorber();
            var dest2 = new QMCPassiveAbsorber();
            
            splitter.Connect(source, in_dir, 1);
            splitter.Connect(dest1, reflect_dir, 1);
            splitter.Connect(dest2, transmit_dir, 1);
            
            var passes = QMCalculator.Calculate([source, splitter, dest1, dest2]);
            
            Assert.True(passes <= 3);
            
            Assert.Equal(expected * Complex.ImaginaryOne, dest1.InPorts[QMDirections.Reverse(reflect_dir)].End, Tol);
            Assert.Equal(expected, dest2.InPorts[QMDirections.Reverse(transmit_dir)].End, Tol);
        }
    }
}