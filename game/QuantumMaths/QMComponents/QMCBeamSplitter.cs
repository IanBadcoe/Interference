namespace Interference.QuantumMaths.QMComponents;

public class QMCBeamSplitter(
    QMDirections.Direction direction,
    QMCalculator.BeamSplitterType type,
    string name = "anon splitter") : QMComponent(direction, name)
{
    public QMCalculator.BeamSplitterType Type { get; private set; } = type;      // can be read/write if we ever need that

    Matrix4x4 Matrix => QMCalculator.BuildSplitterMatrix(Direction, Type);

    protected override void CalculateInner()
    {
        var state = GatherInputs();

        var outputs = Matrix * state;

        ScatterOutputs(outputs);
    }
}