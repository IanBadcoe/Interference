using System;
using System.Numerics;
using Godot;
using Interference.LevelObject.BaseClasses;
using Interference.LevelObject.Interfaces;
using Interference.QuantumMaths;
using MathNet.Numerics;

namespace Interference.LevelObject.QuantumComponent;

public partial class Detector
    : GrabbableTrigger
{
    public enum TriggerMode
    {
        AnySignal,
        MatchAmplitude,
        MatchAmplitudeAndPhase,
        AmplitudeAbove,
    }
    
    [Export] TriggerMode MyTriggerMode;

    Complex TriggerValue = new(0.5, 0);

    [Export]
    public float TriggerAmplitude
    {
        get => (float)TriggerValue.Magnitude;

        set => TriggerValue = Complex.FromPolarCoordinates(value, TriggerPhase);
    }

    [Export] 
    public float TriggerPhase
    {
        get => (float)TriggerValue.Phase;

        set => TriggerValue = Complex.FromPolarCoordinates(TriggerAmplitude, value);
    }
    
    [Export] public float MatchThreshold = 0.001f;
    
    [Export] public QuantumComponent Component;

    public override void _Process(double delta)
    {
        base._Process(delta);

        CheckTriggered();
    }

    void CheckTriggered()
    {
        var observed = Component.QmComponent.InAmplitudes[Component.QmComponent.Direction];

        var triggered = MyTriggerMode switch
        {
            TriggerMode.AnySignal => observed.Magnitude > MatchThreshold,
            TriggerMode.MatchAmplitude => Mathf.Abs(TriggerAmplitude - observed.Magnitude) < MatchThreshold,
            TriggerMode.MatchAmplitudeAndPhase => QMCalculator.ComplexEquality(TriggerValue, observed, 0.001f),
            TriggerMode.AmplitudeAbove => observed.MagnitudeSquared() > TriggerAmplitude * TriggerAmplitude,
            _ => throw new ArgumentOutOfRangeException()
        };

        TriggerTriggerSignal(triggered);
    }
}