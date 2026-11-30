using System;
using System.Numerics;
using Godot;
using Interference.Code.QuantumMaths;
using MathNet.Numerics;

namespace Interference.LevelObject.QuantumComponent;

public partial class Light : Grabbable
{
    [Export]
    public bool IsTriggered
    {
        get => IsTriggeredInternal;

        set {
            IsTriggeredInternal = value;
            SetModulate();
        }
    }

    bool IsTriggeredInternal;

    public override void _Ready()
    {
        base._Ready();

        SetModulate();
    }
    
    public void SetTriggered(bool value)
    {
        IsTriggered = value;
    }
    
    void SetModulate()
    {
        if (IsTriggered)
        {
            Sprite.Modulate = Colors.Green;
        }
        else
        {
            Sprite.Modulate = Colors.Red;
        }
    }
}