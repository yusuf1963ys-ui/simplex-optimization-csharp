using System;
using System.Globalization;
using System.IO;
using System.Text;
using SimplexApp.Models;

namespace SimplexApp.IO;

public class ResultWriter
{
    public string FormatResult(SimplexResult result)
    {
        var sb = new StringBuilder();
        sb.AppendLine("=== SIMPLEX ÇÖZÜM SONUCU ===");
        sb.AppendLine($"Durum      : {result.Status}");
        sb.AppendLine($"Mesaj      : {result.Message}");
        sb.AppendLine($"İterasyon  : {result.Iterations}");

        if (result.Status == SimplexStatus.Optimal)
        {
            sb.AppendLine($"Optimal Z* : {result.OptimalValue.ToString("F4", CultureInfo.InvariantCulture)}");

            sb.AppendLine("Karar Değişkenleri:");
            for (int i = 0; i < result.DecisionVariables.Count; i++)
            {
                sb.AppendLine($"  x{i + 1} = {result.DecisionVariables[i].ToString("F4", CultureInfo.InvariantCulture)}");
            }

            sb.AppendLine("Slack Değişkenleri:");
            for (int i = 0; i < result.SlackVariables.Count; i++)
            {
                sb.AppendLine($"  s{i + 1} = {result.SlackVariables[i].ToString("F4", CultureInfo.InvariantCulture)}");
            }
        }

        return sb.ToString();
    }

    public void WriteToConsole(SimplexResult result)
    {
        Console.WriteLine(FormatResult(result));
    }

    public void WriteToFile(SimplexResult result, string filePath)
    {
        string? directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.WriteAllText(filePath, FormatResult(result), Encoding.UTF8);
    }
}
