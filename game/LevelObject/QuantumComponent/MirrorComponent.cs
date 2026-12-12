using Godot;
using Interference.QuantumMaths;
using Interference.QuantumMaths.QMComponents;

namespace Interference.LevelObject.QuantumComponent;

public partial class MirrorComponent : QuantumComponent
{
    [Export]
    private QMCalculator.MirrorType MirrorType { get; set; }
    
    public override void _Ready()
    {
        QmComponent = new QMCFullMirror(Quantum.FromGodotAngleDegrees(GetGlobalRotation()), MirrorType);
        base._Ready();
    }
}