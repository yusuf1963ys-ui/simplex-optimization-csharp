using System;
using System.Collections.Generic;

namespace SimplexApp.Models;

public class SimplexResult
{
    public SimplexStatus Status { get; }
    public double OptimalValue { get; }
    public IReadOnlyList<double> DecisionVariables { get; }
    public IReadOnlyList<double> SlackVariables { get; }
    public int Iterations { get; }
    public string Message { get; }

    public SimplexResult(
        SimplexStatus status,
        double optimalValue,
        double[] decisionVariables,
        double[] slackVariables,
        int iterations,
        string message)
    {
        Status = status;
        OptimalValue = optimalValue;
        DecisionVariables = Array.AsReadOnly((double[])decisionVariables.Clone());
        SlackVariables = Array.AsReadOnly((double[])slackVariables.Clone());
        Iterations = iterations;
        Message = message;
    }
}
