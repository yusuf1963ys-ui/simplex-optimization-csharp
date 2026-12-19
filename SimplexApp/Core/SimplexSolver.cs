using System;
using SimplexApp.Models;

namespace SimplexApp.Core;

public class SimplexSolver
{
    private const double Epsilon = 1e-9;
    private readonly int _maxIterations;

    public SimplexSolver(int maxIterations = 1000)
    {
        if (maxIterations <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxIterations), "Maksimum iterasyon sayısı pozitif olmalıdır.");

        _maxIterations = maxIterations;
    }

    public SimplexResult Solve(LinearProgram problem)
    {
        if (problem == null)
            throw new ArgumentNullException(nameof(problem));

        int n = problem.VariableCount;
        int m = problem.ConstraintCount;
        int totalVars = n + m;
        int rhsCol = totalVars;
        int zRow = m;

        // Step 1: Standardize model and build initial Simplex tableau (add slack variables, Z - c^T * x = 0)
        double[,] tableau = new double[m + 1, totalVars + 1];
        int[] basis = new int[m];

        for (int i = 0; i < m; i++)
        {
            for (int j = 0; j < n; j++)
            {
                tableau[i, j] = problem.GetConstraintCoefficient(i, j);
            }

            tableau[i, n + i] = 1.0;
            tableau[i, rhsCol] = problem.GetRightHandSide(i);
            basis[i] = n + i;
        }

        for (int j = 0; j < n; j++)
        {
            tableau[zRow, j] = -problem.GetObjectiveCoefficient(j);
        }

        int iterations = 0;

        while (iterations < _maxIterations)
        {
            // Step 2: Check optimality condition (stopping criterion: all Z-row coefficients >= -1e-9)
            bool isOptimal = true;
            for (int j = 0; j < totalVars; j++)
            {
                if (tableau[zRow, j] < -Epsilon)
                {
                    isOptimal = false;
                    break;
                }
            }

            if (isOptimal)
            {
                return BuildOptimalResult(tableau, basis, n, m, iterations);
            }

            // Step 3: Select entering variable (most negative coefficient in Z-row / pivot column)
            int pivotCol = -1;
            double mostNegative = 0.0;

            for (int j = 0; j < totalVars; j++)
            {
                if (tableau[zRow, j] < -Epsilon && (pivotCol == -1 || tableau[zRow, j] < mostNegative - Epsilon))
                {
                    mostNegative = tableau[zRow, j];
                    pivotCol = j;
                }
            }

            // Step 4: Select leaving variable via minimum ratio test (only entries > 1e-9) & check unboundedness
            int pivotRow = -1;
            double minRatio = double.PositiveInfinity;

            for (int i = 0; i < m; i++)
            {
                double entry = tableau[i, pivotCol];
                if (entry > Epsilon)
                {
                    double ratio = tableau[i, rhsCol] / entry;
                    if (pivotRow == -1 || ratio < minRatio - Epsilon)
                    {
                        minRatio = ratio;
                        pivotRow = i;
                    }
                }
            }

            if (pivotRow == -1)
            {
                return new SimplexResult(
                    SimplexStatus.Unbounded,
                    double.PositiveInfinity,
                    new double[n],
                    new double[m],
                    iterations,
                    "Unbounded: Amaç fonksiyonu sınırsız olarak büyümektedir (pivot sütununda pozitif eleman yok).");
            }

            // Step 5: Perform Gauss-Jordan pivot operation (normalize pivot row, eliminate pivot column elsewhere)
            double pivotElement = tableau[pivotRow, pivotCol];
            for (int j = 0; j <= rhsCol; j++)
            {
                tableau[pivotRow, j] /= pivotElement;
            }

            for (int i = 0; i <= m; i++)
            {
                if (i == pivotRow)
                    continue;

                double factor = tableau[i, pivotCol];
                if (Math.Abs(factor) > Epsilon)
                {
                    for (int j = 0; j <= rhsCol; j++)
                    {
                        tableau[i, j] -= factor * tableau[pivotRow, j];
                    }
                }
            }

            // Step 6: Update basis tracking array, increment iteration counter, and repeat from Step 2
            basis[pivotRow] = pivotCol;
            iterations++;
        }

        return new SimplexResult(
            SimplexStatus.MaxIterationsExceeded,
            double.NaN,
            new double[n],
            new double[m],
            iterations,
            $"Maksimum iterasyon sınırına ({_maxIterations}) ulaşıldı.");
    }

    private static SimplexResult BuildOptimalResult(double[,] tableau, int[] basis, int n, int m, int iterations)
    {
        int rhsCol = n + m;
        double[] decisionVars = new double[n];
        double[] slackVars = new double[m];

        for (int i = 0; i < m; i++)
        {
            double value = CleanZero(tableau[i, rhsCol]);
            int varIndex = basis[i];

            if (varIndex < n)
                decisionVars[varIndex] = value;
            else if (varIndex < n + m)
                slackVars[varIndex - n] = value;
        }

        double optimalValue = CleanZero(tableau[m, rhsCol]);

        return new SimplexResult(
            SimplexStatus.Optimal,
            optimalValue,
            decisionVars,
            slackVars,
            iterations,
            "Optimal çözüm başarıyla bulundu.");
    }

    private static double CleanZero(double value) => Math.Abs(value) < Epsilon ? 0.0 : value;
}
