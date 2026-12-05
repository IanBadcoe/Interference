using System.Transactions;
using Interference.Code.QuantumMaths.Components;

namespace Interference.LevelObject.QuantumComponent;

public partial class PassiveAbsorberComponent : QuantumComponent
{
    public PassiveAbsorberComponent()
    {
        NeverHasOutputBeam = true;
    }
    
    public static PassiveAbsorberComponent Create()
    {
        return PackedScenes.Instance.PassiveAbsorber.Instantiate<PassiveAbsorberComponent>();
    }
    
    public override void _Ready()
    {
        Component = new PassiveAbsorber();
        base._Ready();
    }
}