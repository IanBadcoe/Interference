using Godot;

namespace Interference.LevelObject.BaseClasses;

public partial class GrabbableTrigger : BaseClasses.Grabbable
{
    [Signal] public delegate void TriggerChangedEventHandler(bool triggered);
    
    bool IsTriggered_Pending = false;
    
    [Export] public bool IsTriggered { get; set; }

    public void TriggerTriggerSignal(bool value)
    {
        if (value == IsTriggered_Pending) return;
        
        IsTriggered_Pending = value;

        // IsTriggered_Pending allows us to avoid duplicate signals by noting the real last-seen trigger state
        // but not have IsOn change before anyone is told
        //
        // if this is correctly working, then the effect will be that the detector detects reliably and without
        // duplicate notifications, and just takes 1s to respond to changes 
        
        // is it possible to unit-test this???

        GetTree().CreateTimer(1).Timeout += () =>
        {
            IsTriggered = IsTriggered_Pending;
            EmitSignal(GrabbableTrigger.SignalName.TriggerChanged, IsTriggered);
        };
    }
}