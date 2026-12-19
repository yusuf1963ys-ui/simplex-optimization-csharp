using System;
using SimplexApp.Core;
using SimplexApp.IO;
using SimplexApp.Models;

namespace SimplexApp;

public class Program
{
    public static void Main(string[] args)
    {
        var reader = new ProblemReader();
        var solver = new SimplexSolver();
        var writer = new ResultWriter();

        try
        {
            LinearProgram problem;
            string? outputPath = args.Length >= 2 ? args[1] : null;

            if (args.Length >= 1)
            {
                problem = reader.ReadFromFile(args[0]);
            }
            else
            {
                Console.Write("Girdi dosyası yolu (elle girmek için boş bırakıp Enter'a basın): ");
                string? inputPath = Console.ReadLine();

                problem = string.IsNullOrWhiteSpace(inputPath)
                    ? reader.ReadFromConsole()
                    : reader.ReadFromFile(inputPath.Trim().Trim('"'));
            }

            SimplexResult result = solver.Solve(problem);
            writer.WriteToConsole(result);

            if (!string.IsNullOrWhiteSpace(outputPath))
            {
                writer.WriteToFile(result, outputPath);
                Console.WriteLine($"Çıktı kaydedildi: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Hata: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
