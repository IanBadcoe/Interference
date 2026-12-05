using Godot;

namespace Interference.LevelObject;

public interface ITriggerable
{
    [Signal] public delegate void TriggerChangedEventHandler(bool triggered);
}