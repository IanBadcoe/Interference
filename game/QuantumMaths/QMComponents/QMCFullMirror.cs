namespace Interference.QuantumMaths.QMComponents;

public class QMCFullMirror(QMDirections.Direction direction, QMCalculator.MirrorType type, string name = "anon mirror")
    : QMComponent(direction, name)
{
    public QMCalculator.MirrorType Type { get; private init; } = type;

    Matrix4x4 Matrix => QMCalculator.BuildMirrorMatrix(Direction, Type);

    protected override void CalculateInner()
    {
        var state = GatherInputs();

        var outputs = Matrix * state;

        ScatterOutputs(outputs);
    }
}