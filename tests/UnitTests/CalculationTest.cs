using System.Numerics;
using Interference.QuantumMaths;
using Interference.QuantumMaths.QMComponents;

namespace UnitTests;

public class CalculationTest
{
    // if we converge to one part in a thousand on component inputs
    // there's a leeway for a little more imprecision on component outputs
    readonly QMComplexToleranceComparer Tol = new(QMComplexToleranceComparer.DEFAULT_TOLERANCE * 1.1f);

    [Fact]
    public void ASingleBeamConnectingTwoComponentsConverges()
    {
        // [source]=-----\
        var amplitude = new Complex(3, 4);
        var source = new QMCBeamSource(QMDirections.Direction.E, amplitude);
        var target = new QMCFullMirror(QMDirections.Direction.NW, QMCalculator.MirrorType.TwoSided);
        source.Connect(target, QMDirections.Direction.E, 1);

        QMCalculator.Calculate([source, target]);

        Assert.Equal(target.InPorts[QMDirections.Direction.W].Start, amplitude);
    }

    [Fact]
    public void AnLShapeConverges()
    {
        //             -----
        //               |
        //               |
        // [source]=-----/

        var amplitude = new Complex(3, 4);

        var source = new QMCBeamSource(QMDirections.Direction.E, amplitude);
        var mirror = new QMCFullMirror(QMDirections.Direction.NW, QMCalculator.MirrorType.TwoSided);
        var absorber = new QMCPassiveAbsorber();

        source.Connect(mirror, QMDirections.Direction.E, 1);
        mirror.Connect(absorber, QMDirections.Direction.N, 1);

        QMCalculator.Calculate([source, mirror, absorber]);

        Assert.Equal(absorber.InPorts[QMDirections.Direction.S].Start, amplitude);
    }

    [Fact]
    public void ACrossOfMirrorsConverges()
    {
        //                            ----- mirror1
        //                              |
        //                              | sideways_b_dir 
        //                              v
        //                               
        //                              ^
        //               sideways_f_dir |
        //                              |
        //            f_dir    b_dir   \                       |
        // [source]=------->   <------- \ ------->   <---------| mirror2
        //                               \  f_dir      b_dir   |
        //                           /  |
        //                          /   | sideways_b_dir
        //              splitter_dir    v
        //
        //                              ^
        //                              | sideways_f_dir
        //                              | 
        //                            ----- mirror3

        foreach (var splitter_type in new[]
                     { QMCalculator.BeamSplitterType.HalfSilveredMirror, QMCalculator.BeamSplitterType.PrismCube })
        {
            foreach (var splitter_dir in QMDirections.DiagonalDirections)
            {
                var f_dir = QMDirections.Add(splitter_dir, 3);
                var b_dir = QMDirections.Subtract(splitter_dir, 1);
                var sideways_f_dir = QMDirections.Subtract(splitter_dir, 3);
                var sideways_b_dir = QMDirections.Add(splitter_dir, 1);

                var source = new QMCBeamSource(f_dir, Complex.One);
                var splitter = new QMCBeamSplitter(splitter_dir, splitter_type);
                var mirror1 = new QMCFullMirror(sideways_b_dir, QMCalculator.MirrorType.OneSided, "m1");
                var mirror2 = new QMCFullMirror(b_dir, QMCalculator.MirrorType.OneSided, "m2");
                var mirror3 = new QMCFullMirror(sideways_f_dir, QMCalculator.MirrorType.OneSided, "m3");

                splitter.Connect(source, b_dir, 1);
                splitter.Connect(mirror1, sideways_f_dir, 1);
                splitter.Connect(mirror2, f_dir, 1);
                splitter.Connect(mirror3, sideways_b_dir, 1);

                var passes = QMCalculator.Calculate([source, splitter, mirror1, mirror2, mirror3]);

                Assert.True(passes < QMCalculator.MAX_PASSES);

                // this is the only way out, if we have converged, we need ultimately to have come this way
                Assert.Equal(1, source.InAmplitudes[f_dir].Magnitude, 1e-3);
            }
        }
    }

    [Fact]
    public void ASimpleLoopOfMirrorsConverges()
    {
        //            d
        //            ^ 
        //            |
        // source --> s --> m1
        //            ^     |
        //            |     v
        //           m3 <-- m2
        //
        // s = splitter, oriented to send half the source's signal into the loop
        // d = ultimate dest
        // m1-3 = mirrors oriented to form loop
        //
        // directions around components:
        //                                     d
        //                                     |
        //                                     v
        //                                     loop_dir
        //             splitter normal = dir
        //                                  \  reflect_dir
        //                                   \ ^                         
        //                                    \|/                               \
        // source--> transmit_dir    in_dir <--s--> transmit_dir       in_dir <--m1
        //                                    /|                                /|\
        //                                     v                               / v
        //                                     loop_dir        normal = dir + 2  loop_dir
        //                          
        //                                     reflect_dir       normal = dir    reflect_dir
        //                                     ^                             \   ^
        //                                     |   normal = dir - 2           \  |
        //                                     | /                             \ |
        //                                    \|/                               \|/
        //                                    m3-->transmit_dir        in_dir -->m2
        //                                      \                               /

        foreach (var splitter_type in new[]
                     { QMCalculator.BeamSplitterType.HalfSilveredMirror, QMCalculator.BeamSplitterType.PrismCube })
        {
            foreach (var splitter_dir in QMDirections.DiagonalDirections)
            {
                var reflect_dir = QMDirections.Subtract(splitter_dir, 1);
                var transmit_dir = QMDirections.Subtract(splitter_dir, 3);
                var loop_dir = QMDirections.Add(splitter_dir, 3);
                var in_dir = QMDirections.Add(splitter_dir, 1);

                var source = new QMCBeamSource(transmit_dir, Complex.One);
                var splitter = new QMCBeamSplitter(splitter_dir, splitter_type);
                var m1 = new QMCFullMirror(QMDirections.Add(splitter_dir, 2), QMCalculator.MirrorType.OneSided);
                var m2 = new QMCFullMirror(splitter_dir, QMCalculator.MirrorType.OneSided);
                var m3 = new QMCFullMirror(QMDirections.Add(splitter_dir, -2), QMCalculator.MirrorType.OneSided);
                var dest = new QMCPassiveAbsorber();

                splitter.Connect(source, in_dir, 1);
                splitter.Connect(m1, transmit_dir, 1);
                splitter.Connect(m3, loop_dir, 1);
                splitter.Connect(dest, reflect_dir, 1);

                m1.Connect(m2, loop_dir, 1);

                m2.Connect(m3, in_dir, 1);

                var passes = QMCalculator.Calculate([source, splitter, m1, m2, m3, dest]);

                Assert.True(passes < QMCalculator.MAX_PASSES);

                Assert.Equal(dest.InAmplitudes[loop_dir].Magnitude, Complex.One, Tol);
            }
        }
    }

    bool WithinTolerance(double x, double y, double tolerance)
    {
        return Math.Abs(x - y) <= tolerance;
    }

    [Fact]
    public void ComplexLoopsOfMirrorsConverge()
    {
        // as in ASimpleLoopOfMirrorsConverges except.
        // - all mirrors two-sided
        // - I will test all combos of flipped and unflipped mirrors
        //   (adding and removing phase-shifts)
        // - I will test all 4 diagonal orientations of the beam splitter
        //   (they all send something to the loop and might (eventually) to dest,
        //    although I imagine some combos will route all the signal back to the
        //    source...)
        //
        //            d
        //            ^ 
        //            |
        // source --> s --> m1
        //            ^     |
        //            |     v
        //           m3 <-- m2
        //
        // see ASimpleLoopOfMirrorsConverges for the names of the directions

        foreach (var splitter_type in new[]
                     { QMCalculator.BeamSplitterType.HalfSilveredMirror, QMCalculator.BeamSplitterType.PrismCube })
        {
            foreach (var dir in QMDirections.DiagonalDirections) // rotate the whole apparatus
            {
                var reflect_dir = QMDirections.Subtract(dir, 1);
                var transmit_dir = QMDirections.Subtract(dir, 3);
                var loop_dir = QMDirections.Add(dir, 3);
                var in_dir = QMDirections.Add(dir, 1);

                var source = new QMCBeamSource(transmit_dir, Complex.One);
                var dest = new QMCPassiveAbsorber();

                foreach (var splitter_rot in new[] { 0, 2, 4, 6 })
                {
                    var splitter = new QMCBeamSplitter(
                        QMDirections.Add(dir, splitter_rot),
                        splitter_type
                    );

                    foreach (var m1_flip in new[] { 0, 4 })
                    {
                        var m1 = new QMCFullMirror(QMDirections.Add(dir, 2 + m1_flip),
                            QMCalculator.MirrorType.TwoSided, "m1");

                        foreach (var m2_flip in new[] { 0, 4 })
                        {
                            var m2 = new QMCFullMirror(QMDirections.Add(dir, m2_flip),
                                QMCalculator.MirrorType.TwoSided, "m2");

                            foreach (var m3_flip in new[] { 0, 4 })
                            {
                                var m3 = new QMCFullMirror(QMDirections.Add(dir, m3_flip - 2),
                                    QMCalculator.MirrorType.TwoSided, "m3");

                                splitter.Connect(source, in_dir, 1);
                                splitter.Connect(m1, transmit_dir, 1);
                                splitter.Connect(m3, loop_dir, 1);
                                splitter.Connect(dest, reflect_dir, 1);

                                m1.Connect(m2, loop_dir, 1);

                                m2.Connect(m3, in_dir, 1);

                                var passes = QMCalculator.Calculate([source, splitter, m1, m2, m3, dest]);

                                Assert.True(passes < QMCalculator.MAX_PASSES);

                                // var dest_mag = dest.InAmplitudes[loop_dir].Magnitude;
                                // var source_mag = source.InAmplitudes[transmit_dir].Magnitude;

                                var dest_amp = dest.InAmplitudes[loop_dir];
                                var source_amp = source.InAmplitudes[transmit_dir];

                                // we expect an amplitude of +/- 1 coming out either towards dest, or back towards
                                // source, depending on how the phase-shifts cancel out
                                Assert.True(WithinTolerance(Math.Abs(dest_amp.Magnitude), 1, 1.1e-3)
                                            != WithinTolerance(Math.Abs(source_amp.Magnitude), 1, 1.1e-3));
                            }
                        }
                    }
                }
            }
        }
    }

    [Fact]
    public void ChainsOfPerpendicularSplittersConverge()
    {
        foreach (var dir in QMDirections.OrthogonalDirections) // rotate the whole apparatus
        {
            var source = new QMCBeamSource(dir, Complex.One);
            var dest = new QMCPassiveAbsorber();

            foreach (var splitter_type in new[]
                         { QMCalculator.BeamSplitterType.HalfSilveredMirror, QMCalculator.BeamSplitterType.PrismCube })
            {
                for (var chain_len = 2; chain_len < 10; chain_len++)
                {
                    List<QMComponent> comps = [source];

                    QMComponent curr = source;

                    for (var i = 0; i < chain_len; i++)
                    {
                        var splitter = new QMCBeamSplitter(dir, splitter_type, $"splitter{i}");
                        comps.Add(splitter);
                        curr.Connect(splitter, dir, 1);
                        curr = splitter;
                    }

                    comps.Add(dest);
                    curr.Connect(dest, dir, 1);

                    var passes = QMCalculator.Calculate(comps);

                    Assert.True(passes < QMCalculator.MAX_PASSES);
                    
//                    Debug.WriteLine($"{chain_len}:{passes}");
                }
            }
        }
    }
    
    // [Fact]
    // public void ChainsOfPerpendicularSplittersExamineConvergence()
    // {
    //     foreach (var dir in QMDirections.OrthogonalDirections) // rotate the whole apparatus
    //     {
    //         var source = new QMCBeamSource(dir, Complex.One);
    //         var dest = new QMCPassiveAbsorber();
    //
    //         foreach (var splitter_type in new[]
    //                      { QMCalculator.BeamSplitterType.HalfSilveredMirror, QMCalculator.BeamSplitterType.PrismCube })
    //         {
    //             for (var chain_len = 2; chain_len < 10; chain_len++)
    //             {
    //                 List<QMComponent> comps = [source];
    //
    //                 QMComponent curr = source;
    //
    //                 for (var i = 0; i < chain_len; i++)
    //                 {
    //                     var splitter = new QMCBeamSplitter(dir, splitter_type, $"splitter{i}");
    //                     comps.Add(splitter);
    //                     curr.Connect(splitter, dir, 1);
    //                     curr = splitter;
    //                 }
    //
    //                 comps.Add(dest);
    //                 curr.Connect(dest, dir, 1);
    //
    //                 var passes = 0;
    //
    //                 while(!QMCalculator.CalculationStep(comps) && passes < QMCalculator.MAX_PASSES)
    //                 {
    //                     passes++;
    //
    //                     var s = comps.Skip(1).SkipLast(1).Aggregate("", (s, c) => s + $"{c.OutAmplitudes[dir].Magnitude:F3}:");
    //
    //                     var rev_dir = QMDirections.Reverse(dir);
    //                     
    //                     s = $"({source.OutAmplitudes[dir].Magnitude:F3},{source.InAmplitudes[dir].Magnitude:F3}):{s}:({dest.InAmplitudes[rev_dir].Magnitude})";
    //                     Debug.WriteLine(s);
    //                 }
    //                 Debug.WriteLine("");
    //                 
    //                 Assert.True(passes < QMCalculator.MAX_PASSES);
    //             }
    //         }
    //     }
    // }
}