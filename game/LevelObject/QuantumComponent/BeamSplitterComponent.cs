using Interference.QuantumMaths;
using Interference.QuantumMaths.QMComponents;

namespace Interference.LevelObject.QuantumComponent;

public partial class BeamSplitterComponent : QuantumComponent
{
    public override void _Ready()
    {
        QmComponent = new QMCBeamSplitter(Quantum.FromGodotAngleDegrees(GetGlobalRotation()),
            QMCalculator.BeamSplitterType.HalfSilveredMirror);
        
        base._Ready();
    }
}