using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class FantasyMerchantDataPipeline
{
    private const string RawDataRoot = "Doc/Data";
    private const string NormalizedDataRoot = "Doc/NormalizedData";
    private const string ValidationReportPath = "Doc/NormalizedData/validation-report.txt";
    private const string CatalogPath = "Doc/NormalizedData/catalog.csv";

    [MenuItem("Tools/Fantasy Merchant/Data/Normalize All CSV")]
    public static void NormalizeAllCsv()
    {
        var projectRoot = Directory.GetCurrentDirectory();
        var rawRootPath = Path.Combine(projectRoot, RawDataRoot);
        var normalizedRootPath = Path.Combine(projectRoot, NormalizedDataRoot);

        if (!Directory.Exists(rawRootPath))
        {
            EditorUtility.DisplayDialog("Normalize CSV", $"Missing raw data folder: {rawRootPath}", "OK");
            return;
        }

        Directory.CreateDirectory(normalizedRootPath);

        var catalogRows = new List<IReadOnlyList<string>>
        {
            new[] { "SourceName", "RawRelativePath", "NormalizedRelativePath", "HeaderRowIndex", "HeaderColumnCount" }
        };

        var normalizedCount = 0;
        var csvFiles = Directory.GetFiles(rawRootPath, "*.csv", SearchOption.AllDirectories)
            .OrderBy(path => path, StringComparer.OrdinalIgnoreCase);

        foreach (var file in csvFiles)
        {
            var relativePath = Path.GetRelativePath(rawRootPath, file);
            var normalizedPath = Path.Combine(normalizedRootPath, relativePath);
            var result = NormalizeCsvFile(file, normalizedPath);

            catalogRows.Add(new[]
            {
                Path.GetFileNameWithoutExtension(file),
                ToProjectRelativePath(file),
                ToProjectRelativePath(normalizedPath),
                result.HeaderRowIndex.ToString(),
                result.HeaderColumnCount.ToString()
            });

            normalizedCount++;
        }

        FantasyMerchantCsvUtility.WriteRowsAsUtf8(Path.Combine(projectRoot, CatalogPath), catalogRows);
        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog(
            "Normalize CSV",
            $"Normalized {normalizedCount} CSV files into {NormalizedDataRoot}",
            "OK");
    }

    [MenuItem("Tools/Fantasy Merchant/Data/Validate Normalized Core Data")]
    public static void ValidateNormalizedCoreData()
    {
        var projectRoot = Directory.GetCurrentDirectory();
        var reportLines = new List<string>
        {
            "Fantasy Merchant Validation Report",
            $"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}",
            string.Empty
        };

        ValidateFileExists(reportLines, Path.Combine(projectRoot, NormalizedDataRoot, "Raw Materials & Supply Chain", "Raw Materials & Supply Chain.csv"));
        ValidateFileExists(reportLines, Path.Combine(projectRoot, NormalizedDataRoot, "Resource Table", "Resource Table.csv"));
        ValidateFileExists(reportLines, Path.Combine(projectRoot, NormalizedDataRoot, "Hero Type", "Hero Type.csv"));
        ValidateFileExists(reportLines, Path.Combine(projectRoot, NormalizedDataRoot, "Monster Type", "Monster Type.csv"));

        ValidateUniqueColumn(
            reportLines,
            Path.Combine(projectRoot, NormalizedDataRoot, "Raw Materials & Supply Chain", "Raw Materials & Supply Chain.csv"),
            "ID");

        ValidateUniqueColumn(
            reportLines,
            Path.Combine(projectRoot, NormalizedDataRoot, "Monster Type", "Monster Type.csv"),
            0);

        ValidateNonEmptyColumn(
            reportLines,
            Path.Combine(projectRoot, NormalizedDataRoot, "Hero Type", "Hero Type.csv"),
            "Hero Type");

        ValidateNonEmptyColumn(
            reportLines,
            Path.Combine(projectRoot, NormalizedDataRoot, "Resource Table", "Resource Table.csv"),
            "Resource Name");

        var outputPath = Path.Combine(projectRoot, ValidationReportPath);
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? throw new InvalidOperationException("Missing validation directory."));
        File.WriteAllLines(outputPath, reportLines, new UTF8Encoding(false));

        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("Validate Data", $"Validation report written to {ValidationReportPath}", "OK");
    }

    public static string GetPreferredCsvPath(string rawRelativePath)
    {
        var normalizedRelativePath = Path.Combine(NormalizedDataRoot, Path.GetRelativePath(RawDataRoot, rawRelativePath));
        var normalizedAbsolutePath = Path.Combine(Directory.GetCurrentDirectory(), normalizedRelativePath);
        if (File.Exists(normalizedAbsolutePath))
        {
            return normalizedAbsolutePath;
        }

        return Path.Combine(Directory.GetCurrentDirectory(), rawRelativePath);
    }

    private static NormalizedCsvResult NormalizeCsvFile(string inputPath, string outputPath)
    {
        var rows = FantasyMerchantCsvUtility.ParseRows(FantasyMerchantCsvUtility.ReadTextWithFallback(inputPath));
        var trimmedRows = TrimRows(rows);
        var headerIndex = DetectHeaderRowIndex(trimmedRows);
        var normalizedRows = headerIndex > 0 ? trimmedRows.Skip(headerIndex).ToList() : trimmedRows;
        normalizedRows = RemoveTrailingEmptyRows(normalizedRows);

        FantasyMerchantCsvUtility.WriteRowsAsUtf8(outputPath, normalizedRows);

        var headerColumnCount = normalizedRows.Count > 0 ? normalizedRows[0].Count : 0;
        return new NormalizedCsvResult(headerIndex, headerColumnCount);
    }

    private static List<List<string>> TrimRows(List<List<string>> rows)
    {
        var firstMeaningfulIndex = 0;
        while (firstMeaningfulIndex < rows.Count && !FantasyMerchantCsvUtility.IsMeaningfulRow(rows[firstMeaningfulIndex]))
        {
            firstMeaningfulIndex++;
        }

        if (firstMeaningfulIndex >= rows.Count)
        {
            return new List<List<string>>();
        }

        return rows.Skip(firstMeaningfulIndex).ToList();
    }

    private static int DetectHeaderRowIndex(IReadOnlyList<List<string>> rows)
    {
        for (var i = 0; i < rows.Count; i++)
        {
            var row = rows[i];
            if (!FantasyMerchantCsvUtility.IsMeaningfulRow(row))
            {
                continue;
            }

            if (row.Count < 2)
            {
                continue;
            }

            if (FantasyMerchantCsvUtility.IsMostlyEmptyRow(row))
            {
                continue;
            }

            var hasLikelyHeaderCell = false;
            for (var j = 0; j < row.Count; j++)
            {
                var cell = row[j];
                if (cell.IndexOf("ID", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    cell.IndexOf("Name", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    cell.IndexOf("Type", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    cell.IndexOf("Cost", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    cell.IndexOf("HP", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    cell.IndexOf("ATK", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    hasLikelyHeaderCell = true;
                    break;
                }
            }

            if (hasLikelyHeaderCell)
            {
                return i;
            }
        }

        return 0;
    }

    private static List<List<string>> RemoveTrailingEmptyRows(List<List<string>> rows)
    {
        var lastMeaningfulIndex = rows.Count - 1;
        while (lastMeaningfulIndex >= 0 && !FantasyMerchantCsvUtility.IsMeaningfulRow(rows[lastMeaningfulIndex]))
        {
            lastMeaningfulIndex--;
        }

        if (lastMeaningfulIndex < 0)
        {
            return new List<List<string>>();
        }

        return rows.Take(lastMeaningfulIndex + 1).ToList();
    }

    private static void ValidateFileExists(ICollection<string> reportLines, string absolutePath)
    {
        var exists = File.Exists(absolutePath);
        reportLines.Add($"{(exists ? "[OK]" : "[Missing]")} {ToProjectRelativePath(absolutePath)}");
    }

    private static void ValidateUniqueColumn(ICollection<string> reportLines, string absolutePath, string headerName)
    {
        if (!File.Exists(absolutePath))
        {
            return;
        }

        var rows = FantasyMerchantCsvUtility.ParseRows(FantasyMerchantCsvUtility.ReadTextWithFallback(absolutePath));
        if (rows.Count == 0)
        {
            reportLines.Add($"[Warning] Empty file: {ToProjectRelativePath(absolutePath)}");
            return;
        }

        var header = rows[0];
        var index = header.FindIndex(cell => string.Equals(cell.Trim(), headerName, StringComparison.OrdinalIgnoreCase));
        if (index < 0)
        {
            reportLines.Add($"[Warning] Column '{headerName}' not found in {ToProjectRelativePath(absolutePath)}");
            return;
        }

        ValidateUniqueColumn(reportLines, absolutePath, index);
    }

    private static void ValidateUniqueColumn(ICollection<string> reportLines, string absolutePath, int index)
    {
        if (!File.Exists(absolutePath))
        {
            return;
        }

        var rows = FantasyMerchantCsvUtility.ParseRows(FantasyMerchantCsvUtility.ReadTextWithFallback(absolutePath));
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var duplicates = new List<string>();

        for (var i = 1; i < rows.Count; i++)
        {
            var row = rows[i];
            if (!FantasyMerchantCsvUtility.IsMeaningfulRow(row))
            {
                continue;
            }

            var value = index < row.Count ? row[index].Trim() : string.Empty;
            if (string.IsNullOrWhiteSpace(value))
            {
                continue;
            }

            if (!seen.Add(value))
            {
                duplicates.Add(value);
            }
        }

        reportLines.Add(duplicates.Count == 0
            ? $"[OK] Unique values at column {index} in {ToProjectRelativePath(absolutePath)}"
            : $"[Duplicate] {ToProjectRelativePath(absolutePath)} -> {string.Join(", ", duplicates.Distinct(StringComparer.OrdinalIgnoreCase))}");
    }

    private static void ValidateNonEmptyColumn(ICollection<string> reportLines, string absolutePath, string headerName)
    {
        if (!File.Exists(absolutePath))
        {
            return;
        }

        var rows = FantasyMerchantCsvUtility.ParseRows(FantasyMerchantCsvUtility.ReadTextWithFallback(absolutePath));
        if (rows.Count == 0)
        {
            return;
        }

        var header = rows[0];
        var index = header.FindIndex(cell => string.Equals(cell.Trim(), headerName, StringComparison.OrdinalIgnoreCase));
        if (index < 0)
        {
            reportLines.Add($"[Warning] Column '{headerName}' not found in {ToProjectRelativePath(absolutePath)}");
            return;
        }

        var missingRows = new List<int>();
        for (var i = 1; i < rows.Count; i++)
        {
            var row = rows[i];
            if (!FantasyMerchantCsvUtility.IsMeaningfulRow(row))
            {
                continue;
            }

            var value = index < row.Count ? row[index].Trim() : string.Empty;
            if (string.IsNullOrWhiteSpace(value))
            {
                missingRows.Add(i + 1);
            }
        }

        reportLines.Add(missingRows.Count == 0
            ? $"[OK] Non-empty '{headerName}' in {ToProjectRelativePath(absolutePath)}"
            : $"[Missing Values] {ToProjectRelativePath(absolutePath)} rows {string.Join(", ", missingRows)}");
    }

    private static string ToProjectRelativePath(string absolutePath)
    {
        var projectRoot = Directory.GetCurrentDirectory().Replace('\\', '/').TrimEnd('/');
        var normalized = absolutePath.Replace('\\', '/');
        return normalized.StartsWith(projectRoot, StringComparison.OrdinalIgnoreCase)
            ? normalized.Substring(projectRoot.Length + 1)
            : normalized;
    }

    private readonly struct NormalizedCsvResult
    {
        public NormalizedCsvResult(int headerRowIndex, int headerColumnCount)
        {
            HeaderRowIndex = headerRowIndex;
            HeaderColumnCount = headerColumnCount;
        }

        public int HeaderRowIndex { get; }
        public int HeaderColumnCount { get; }
    }
}
