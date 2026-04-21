using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

public static class FantasyMerchantCsvUtility
{
    public static string ReadTextWithFallback(string path)
    {
        var encodings = new List<Encoding>
        {
            new UTF8Encoding(false, true),
            Encoding.Unicode,
            Encoding.BigEndianUnicode
        };

        try
        {
            encodings.Add(Encoding.GetEncoding(874));
        }
        catch
        {
            // Some runtimes may not expose this code page.
        }

        string bestText = null;
        var bestScore = int.MaxValue;

        foreach (var encoding in encodings)
        {
            try
            {
                var text = File.ReadAllText(path, encoding);
                var score = ScoreDecodedText(text);
                if (score < bestScore)
                {
                    bestText = text;
                    bestScore = score;
                }
            }
            catch
            {
                // Ignore and try the next encoding.
            }
        }

        if (bestText == null)
        {
            throw new InvalidOperationException($"Unable to read CSV file: {path}");
        }

        return bestText;
    }

    public static List<List<string>> ParseRows(string csvText)
    {
        var rows = new List<List<string>>();
        var normalizedText = csvText.Replace("\r\n", "\n").Replace('\r', '\n');
        var lines = normalizedText.Split('\n');

        foreach (var line in lines)
        {
            rows.Add(ParseLine(line));
        }

        return rows;
    }

    public static List<string> ParseLine(string line)
    {
        var values = new List<string>();
        var builder = new StringBuilder();
        var insideQuotes = false;

        for (var i = 0; i < line.Length; i++)
        {
            var character = line[i];

            if (character == '"')
            {
                if (insideQuotes && i + 1 < line.Length && line[i + 1] == '"')
                {
                    builder.Append('"');
                    i++;
                }
                else
                {
                    insideQuotes = !insideQuotes;
                }

                continue;
            }

            if (character == ',' && !insideQuotes)
            {
                values.Add(builder.ToString().Trim());
                builder.Clear();
                continue;
            }

            builder.Append(character);
        }

        values.Add(builder.ToString().Trim());
        return values;
    }

    public static void WriteRowsAsUtf8(string path, IReadOnlyList<IReadOnlyList<string>> rows)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path) ?? throw new InvalidOperationException("Missing directory."));

        using var writer = new StreamWriter(path, false, new UTF8Encoding(false));
        for (var i = 0; i < rows.Count; i++)
        {
            writer.WriteLine(ToCsvLine(rows[i]));
        }
    }

    public static bool IsMeaningfulRow(IReadOnlyList<string> row)
    {
        for (var i = 0; i < row.Count; i++)
        {
            var cell = row[i];
            if (!string.IsNullOrWhiteSpace(cell))
            {
                return true;
            }
        }

        return false;
    }

    public static bool IsMostlyEmptyRow(IReadOnlyList<string> row)
    {
        var nonEmptyCount = 0;
        for (var i = 0; i < row.Count; i++)
        {
            if (!string.IsNullOrWhiteSpace(row[i]))
            {
                nonEmptyCount++;
            }
        }

        return nonEmptyCount <= 1;
    }

    public static string ToCsvLine(IReadOnlyList<string> values)
    {
        var escapedValues = new string[values.Count];
        for (var i = 0; i < values.Count; i++)
        {
            var value = values[i] ?? string.Empty;
            var needsQuotes = value.Contains(",") || value.Contains("\"") || value.Contains("\n");
            if (value.Contains("\""))
            {
                value = value.Replace("\"", "\"\"");
            }

            escapedValues[i] = needsQuotes ? $"\"{value}\"" : value;
        }

        return string.Join(",", escapedValues);
    }

    private static int ScoreDecodedText(string text)
    {
        var penalty = 0;
        penalty += CountOccurrences(text, '\uFFFD') * 10;
        penalty += CountSubstringOccurrences(text, "เธ") * 2;
        return penalty;
    }

    private static int CountOccurrences(string text, char value)
    {
        var count = 0;
        for (var i = 0; i < text.Length; i++)
        {
            if (text[i] == value)
            {
                count++;
            }
        }

        return count;
    }

    private static int CountSubstringOccurrences(string text, string value)
    {
        var count = 0;
        var startIndex = 0;
        while (true)
        {
            var index = text.IndexOf(value, startIndex, StringComparison.Ordinal);
            if (index < 0)
            {
                return count;
            }

            count++;
            startIndex = index + value.Length;
        }
    }
}
