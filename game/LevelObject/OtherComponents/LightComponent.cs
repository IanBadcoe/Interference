using Godot;
using Interference.LevelObject.Interfaces;

namespace Interference.LevelObject.OtherComponents;

public partial class LightComponent 
    : Sprite2D
    , ISwitchable
{
    bool IsOnInternal;

    public void SetSwitchValue(bool on)
    {
        IsOnInternal = on;
        SetModulate();
    }

    public bool GetSwitchValue()
    {
        return IsOnInternal;
    }

    void SetModulate()
    {
        Modulate = IsOnInternal ? Colors.Green : Colors.Red;
    }
}