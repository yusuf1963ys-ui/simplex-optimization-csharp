using SimplexApp.Core;
using SimplexApp.IO;
using SimplexApp.Models;
using Xunit;

namespace SimplexApp.Tests;

public class SimplexSolverTests
{
    private readonly ProblemReader _reader = new();
    private readonly SimplexSolver _solver = new();

    [Fact]
    public void TeknolojiSirketi_ShouldReturnExpectedOptimalSolution()
    {
        string input = """
            5 4
            8 6 10 5 4
            2 1 1 1 1 40
            1 2 2 1 1 45
            1 1 1 2 1 35
            2 1 1 1 2 50
            """;

        LinearProgram problem = _reader.Parse(input);
        SimplexResult result = _solver.Solve(problem);

        Assert.Equal(SimplexStatus.Optimal, result.Status);
        Assert.Equal(260.0, result.OptimalValue, 4);
        Assert.Equal(2, result.Iterations);

        Assert.Equal(35.0 / 3.0, result.DecisionVariables[0], 4);
        Assert.Equal(0.0, result.DecisionVariables[1], 4);
        Assert.Equal(50.0 / 3.0, result.DecisionVariables[2], 4);
        Assert.Equal(0.0, result.DecisionVariables[3], 4);
        Assert.Equal(0.0, result.DecisionVariables[4], 4);

        Assert.Equal(0.0, result.SlackVariables[0], 4);
        Assert.Equal(0.0, result.SlackVariables[1], 4);
        Assert.Equal(20.0 / 3.0, result.SlackVariables[2], 4);
        Assert.Equal(10.0, result.SlackVariables[3], 4);
    }

    [Fact]
    public void MinimumLimit5x4_ShouldMatchGamsReference()
    {
        string input = """
            5 4
            12 10 8 15 9
            3 2 4 2 1 240
            2 4 2 3 2 260
            1 2 3 4 3 220
            4 1 2 1 2 200
            """;

        LinearProgram problem = _reader.Parse(input);
        SimplexResult result = _solver.Solve(problem);

        Assert.Equal(SimplexStatus.Optimal, result.Status);
        Assert.Equal(1172.0, result.OptimalValue, 4);

        Assert.Equal(36.0, result.DecisionVariables[0], 4);
        Assert.Equal(20.0, result.DecisionVariables[1], 4);
        Assert.Equal(0.0, result.DecisionVariables[2], 4);
        Assert.Equal(36.0, result.DecisionVariables[3], 4);
        Assert.Equal(0.0, result.DecisionVariables[4], 4);

        Assert.Equal(20.0, result.SlackVariables[0], 4);
        Assert.Equal(0.0, result.SlackVariables[1], 4);
        Assert.Equal(0.0, result.SlackVariables[2], 4);
        Assert.Equal(0.0, result.SlackVariables[3], 4);
    }

    [Fact]
    public void UnboundedProblem_ShouldReturnUnboundedWithoutCrashing()
    {
        string input = """
            2 2
            3 2
            -1 1 4
            -2 -1 6
            """;

        LinearProgram problem = _reader.Parse(input);
        SimplexResult result = _solver.Solve(problem);

        Assert.Equal(SimplexStatus.Unbounded, result.Status);
    }

    [Fact]
    public void TieBreakingAndDegeneracy_ShouldConvergeDeterministically()
    {
        string input = """
            2 2
            5 4
            2 1 10
            4 3 20
            """;

        LinearProgram problem = _reader.Parse(input);
        SimplexResult result = _solver.Solve(problem);

        Assert.Equal(SimplexStatus.Optimal, result.Status);
        Assert.Equal(80.0 / 3.0, result.OptimalValue, 4);
        Assert.Equal(0.0, result.DecisionVariables[0], 4);
        Assert.Equal(20.0 / 3.0, result.DecisionVariables[1], 4);
        Assert.Equal(10.0 / 3.0, result.SlackVariables[0], 4);
        Assert.Equal(0.0, result.SlackVariables[1], 4);
    }
}
