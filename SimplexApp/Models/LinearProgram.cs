using System;

namespace SimplexApp.Models;

public class LinearProgram
{
    private readonly double[] _objectiveCoefficients;
    private readonly double[,] _constraintMatrix;
    private readonly double[] _rightHandSide;

    public int VariableCount { get; }
    public int ConstraintCount { get; }

    public LinearProgram(double[] objectiveCoefficients, double[,] constraintMatrix, double[] rightHandSide)
    {
        if (objectiveCoefficients == null || objectiveCoefficients.Length == 0)
            throw new ArgumentException("Amaç fonksiyonu katsayıları boş olamaz.");

        if (constraintMatrix == null)
            throw new ArgumentException("Kısıt matrisi boş olamaz.");

        if (rightHandSide == null || rightHandSide.Length == 0)
            throw new ArgumentException("Sağ taraf (RHS) değerleri boş olamaz.");

        int m = constraintMatrix.GetLength(0);
        int n = constraintMatrix.GetLength(1);

        if (n != objectiveCoefficients.Length)
            throw new ArgumentException("Kısıt matrisindeki sütun sayısı değişken sayısına eşit olmalıdır.");

        if (m != rightHandSide.Length)
            throw new ArgumentException("Kısıt matrisindeki satır sayısı RHS eleman sayısına eşit olmalıdır.");

        for (int i = 0; i < m; i++)
        {
            if (rightHandSide[i] < 0)
                throw new ArgumentException($"Standart Simplex yöntemi için tüm sağ taraf değerleri negatif olmamalıdır (Satır {i + 1}: {rightHandSide[i]}).");
        }

        VariableCount = n;
        ConstraintCount = m;

        _objectiveCoefficients = (double[])objectiveCoefficients.Clone();
        _constraintMatrix = (double[,])constraintMatrix.Clone();
        _rightHandSide = (double[])rightHandSide.Clone();
    }

    public double GetObjectiveCoefficient(int j) => _objectiveCoefficients[j];
    public double GetConstraintCoefficient(int i, int j) => _constraintMatrix[i, j];
    public double GetRightHandSide(int i) => _rightHandSide[i];
}
