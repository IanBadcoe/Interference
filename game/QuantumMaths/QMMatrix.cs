using System.Numerics;
using MathNet.Numerics.LinearAlgebra;

namespace Interference.QuantumMaths;

using Matrix = Matrix<Complex>;

public class QMMatrix
{
    readonly Matrix Matrix = null;

    public QMMatrix()
    {
        Matrix = Matrix.Build.Dense(4, 4);
    }

    public QMMatrix(Complex[,] values)
    {
        // matrices are column major, but declaring and formatting an array literal to be read as a matrix
        // leads to a row-major arrangement, so swap things here so we can have out literals readable
        Matrix = Matrix.Build.Dense(4, 4, (i, j) => values[j, i]);
    }

    public QMMatrix(Matrix matrix)
    {
        Matrix = matrix;
    }

    public static QMMatrix operator +(QMMatrix lhs, QMMatrix rhs)
    {
        return new(lhs.Matrix + rhs.Matrix);
    }

    public static QMMatrix operator -(QMMatrix lhs, QMMatrix rhs)
    {
        return new(lhs.Matrix - rhs.Matrix);
    }

    public static QMState operator *(QMMatrix lhs, QMState rhs)
    {
        return new QMState(lhs.Matrix * rhs.Vector);
    }

    public static QMMatrix operator *(QMMatrix lhs, Complex rhs)
    {
        return new QMMatrix(lhs.Matrix * rhs);
    }

    public static QMMatrix operator /(QMMatrix lhs, Complex rhs)
    {
        return new QMMatrix(lhs.Matrix / rhs);
    }
}