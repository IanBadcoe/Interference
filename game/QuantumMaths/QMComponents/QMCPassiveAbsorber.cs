namespace Interference.QuantumMaths.QMComponents;

public class QMCPassiveAbsorber(string name = "anon absorber")
    : QMComponent(QMDirections.Direction.E, name) // Direction is irrelevant for this
{
    protected override void CalculateInner()
    {
        // do nothing
    }
}