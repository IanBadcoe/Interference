using System.Numerics;
using Interference.QuantumMaths.QMComponents;

namespace Interference.LevelObject.QuantumComponent;

public partial class BeamSourceComponent : QuantumComponent
{
    public override void _Ready()
    {
        QmComponent = new QMCBeamSource(Quantum.FromGodotAngleDegrees(GetGlobalRotationDegrees()), Complex.One);
        
        base._Ready();
    }
}