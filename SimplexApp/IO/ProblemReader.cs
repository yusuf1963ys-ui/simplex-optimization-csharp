using System;
using System.Globalization;
using System.IO;
using System.Linq;
using SimplexApp.Models;

namespace SimplexApp.IO;

public class ProblemReader
{
    public LinearProgram ReadFromFile(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Girdi dosyası bulunamadı: {filePath}", filePath);

        string content = File.ReadAllText(filePath);
        return Parse(content);
    }

    public LinearProgram Parse(string content)
    {
        string[] lines = content
            .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(line => line.Trim())
            .Where(line => !string.IsNullOrWhiteSpace(line) && !line.StartsWith('#'))
            .ToArray();

        if (lines.Length < 3)
            throw new FormatException("Girdi dosyası en az boyutlar, amaç fonksiyonu ve bir kısıt satırı içermelidir.");

        string[] header = lines[0].Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (header.Length != 2)
            throw new FormatException("İlk satır 'değişken_sayısı kısıt_sayısı' biçiminde boşlukla ayrılmış 2 tam sayı içermelidir.");

        int n = int.Parse(header[0], CultureInfo.InvariantCulture);
        int m = int.Parse(header[1], CultureInfo.InvariantCulture);

        if (lines.Length < 2 + m)
            throw new FormatException($"Beklenen kısıt satırı sayısı {m}, ancak dosyada yeterli satır yok.");

        double[] objective = ParseDoubleRow(lines[1], n, "Amaç fonksiyonu");
        double[,] matrix = new double[m, n];
        double[] rhs = new double[m];

        for (int i = 0; i < m; i++)
        {
            double[] row = ParseDoubleRow(lines[2 + i], n + 1, $"Kısıt {i + 1}");
            for (int j = 0; j < n; j++)
            {
                matrix[i, j] = row[j];
            }
            rhs[i] = row[n];
        }

        return new LinearProgram(objective, matrix, rhs);
    }

    public LinearProgram ReadFromConsole()
    {
        Console.Write("Değişken sayısı (n) ve kısıt sayısı (m) [ör. 5 4]: ");
        string? headerLine = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(headerLine))
            throw new FormatException("Değişken ve kısıt sayısı boş bırakılamaz.");

        string[] headerTokens = headerLine.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (headerTokens.Length != 2 ||
            !int.TryParse(headerTokens[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int n) ||
            !int.TryParse(headerTokens[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int m) ||
            n <= 0 || m <= 0)
        {
            throw new FormatException("İlk satır 'n m' biçiminde boşlukla ayrılmış 2 pozitif tam sayı içermelidir (ör. 5 4).");
        }

        Console.Write($"Amaç fonksiyonu katsayıları ({n} adet, boşlukla ayrılmış): ");
        string? objLine = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(objLine))
            throw new FormatException("Amaç fonksiyonu katsayıları boş bırakılamaz.");

        var lines = new string[2 + m];
        lines[0] = headerLine;
        lines[1] = objLine;

        for (int i = 0; i < m; i++)
        {
            Console.Write($"Kısıt {i + 1} ({n} katsayı + 1 RHS, toplam {n + 1} sayı): ");
            lines[2 + i] = Console.ReadLine() ?? string.Empty;
        }

        return Parse(string.Join(Environment.NewLine, lines));
    }

    private static double[] ParseDoubleRow(string line, int expectedCount, string label)
    {
        string[] tokens = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (tokens.Length != expectedCount)
            throw new FormatException($"{label} satırında {expectedCount} değer beklenirken {tokens.Length} değer bulundu.");

        double[] values = new double[expectedCount];
        for (int i = 0; i < expectedCount; i++)
        {
            values[i] = double.Parse(tokens[i], CultureInfo.InvariantCulture);
        }

        return values;
    }
}
