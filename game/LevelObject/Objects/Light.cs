using Godot;
using GrabbableSwitchable = Interference.LevelObject.BaseClasses.GrabbableSwitchable;

namespace Interference.LevelObject.QuantumComponent;

public partial class Light
    : GrabbableSwitchable
{
    [Export]
    public bool IsOn
    {
        get => GetSwitchValue();

        set => SetSwitchValue(value);
    }

    public override void _Ready()
    {
        base._Ready();

        // set initial light colour
        CallDeferred("SetSwitchValue", IsOn);
    }
}