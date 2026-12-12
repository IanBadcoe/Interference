using Godot;
using System.Collections.Generic;
using Interference.QuantumMaths;

public partial class Level : Node2D
{
	/// <summary>
	/// All quantum simulation components in the level that need to be part of the quantum state calculation
	/// </summary>
	public HashSet<QMComponent> QuantumComponents { get; } = [];

	private bool _quantumStateDirty = true;
	
	public void MarkQuantumStateDirty()
	{
		_quantumStateDirty = true;
	}

	public override void _Process(double delta)
	{
		if (_quantumStateDirty)
		{
			QMCalculator.Calculate(QuantumComponents);
			_quantumStateDirty = false;
		}
	}
}
