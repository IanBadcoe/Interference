using Godot;

namespace Interference.LevelObject;

public interface ITrigger
{
    [Signal] public delegate void TriggerChangedEventHandler(bool triggered);
}