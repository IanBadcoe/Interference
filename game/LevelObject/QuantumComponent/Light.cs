using System;
using System.Numerics;
using Godot;
using Interference.Code.QuantumMaths;
using MathNet.Numerics;

namespace Interference.LevelObject.QuantumComponent;

public partial class Light
    : Grabbable
    , ISwitchable
{
    [Export]
    public bool IsOn
    {
        get => IsOnInternal;

        set {
            IsOnInternal = value;
            SetModulate();
        }
    }

    bool IsOnInternal;

    public override void _Ready()
    {
        base._Ready();

        SetModulate();
    }
    
    public void SetSwitchValue(bool on)
    {
        IsOn = on;
    }
    
    void SetModulate()
    {
        Sprite.Modulate = IsOn ? Colors.Green : Colors.Red;
    }
}