using System.Linq;
using Godot_Util.Ext;
using Interference.LevelObject.Interfaces;

namespace Interference.LevelObject.BaseClasses;

public partial class GrabbableSwitchable
    : BaseClasses.Grabbable
    , ISwitchable
{
    ISwitchable Switchable;

    public override void _Ready()
    {
        base._Ready();

        Switchable = this.Children<ISwitchable>(true).First();
    }

    public void SetSwitchValue(bool on)
    {
        Switchable.SetSwitchValue(on);
    }

    public bool GetSwitchValue()
    {
        return Switchable.GetSwitchValue();
    }
}