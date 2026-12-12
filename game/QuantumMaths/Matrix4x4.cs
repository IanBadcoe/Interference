using System.Numerics;
using MathNet.Numerics.LinearAlgebra;

namespace Interference.QuantumMaths;

using Matrix = Matrix<Complex>;

public class Matrix4x4
{
    readonly Matrix Matrix = null;

    public Matrix4x4()
    {
        Matrix = Matrix.Build.Dense(4, 4);
    }

    public Matrix4x4(Complex[,] values)
    {
        // matrices are column major, but declaring and formatting an array literal to be read as a matrix
        // leads to a row-major arrangement, so swap things here so we can have out literals readable
        Matrix = Matrix.Build.Dense(4, 4, (i, j) => values[j, i]);
    }

    public Matrix4x4(Matrix matrix)
    {
        Matrix = matrix;
    }

    public static Matrix4x4 operator +(Matrix4x4 lhs, Matrix4x4 rhs)
    {
        return new(lhs.Matrix + rhs.Matrix);
    }

    public static Matrix4x4 operator -(Matrix4x4 lhs, Matrix4x4 rhs)
    {
        return new(lhs.Matrix - rhs.Matrix);
    }

    public static QMState operator *(Matrix4x4 lhs, QMState rhs)
    {
        return new QMState(lhs.Matrix * rhs.Vector);
    }

    public static Matrix4x4 operator *(Matrix4x4 lhs, Complex rhs)
    {
        return new Matrix4x4(lhs.Matrix * rhs);
    }

    public static Matrix4x4 operator /(Matrix4x4 lhs, Complex rhs)
    {
        return new Matrix4x4(lhs.Matrix / rhs);
    }
}