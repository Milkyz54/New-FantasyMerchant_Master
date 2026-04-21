using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

public static class FantasyMerchantCsvImporter
{
    private const string ImportRoot = "Assets/_Data/Imported";
    private const string ScopeColumnHeader = "Scope (PlanB / PlanA)";

    private static readonly string RawMaterialsCsvPath = Path.Combine(
        "Doc",
        "Data",
        "Raw Materials & Supply Chain",
        "Raw Materials & Supply Chain.csv");

    private static readonly string ResourceTableCsvPath = Path.Combine(
        "Doc",
        "Data",
        "Resource Table",
        "Resource Table.csv");

    private static readonly string HeroTypeCsvPath = Path.Combine(
        "Doc",
        "Data",
        "Hero Type",
        "Hero Type.csv");

    private static readonly string MonsterTypeCsvPath = Path.Combine(
        "Doc",
        "Data",
        "Monster Type",
        "Monster Type.csv");

    [MenuItem("Tools/Fantasy Merchant/Import/Core CSV Data")]
    public static void ImportCoreData()
    {
        ImportCoreDataInternal(planBOnly: false);
    }

    [MenuItem("Tools/Fantasy Merchant/Import/Core CSV Data (Plan B scope)")]
    public static void ImportCoreDataPlanB()
    {
        ImportCoreDataInternal(planBOnly: true);
    }

    private static void ImportCoreDataInternal(bool planBOnly)
    {
        var reportLines = new List<string>();

        try
        {
            EnsureFolder(ImportRoot);

            reportLines.Add(ImportRawMaterials(planBOnly));
            reportLines.Add(ImportResources(planBOnly));
            reportLines.Add(ImportHeroes(planBOnly));
            reportLines.Add(ImportMonsters(planBOnly));

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            var report = string.Join("\n", reportLines);
            if (planBOnly)
            {
                report = "[Plan B scope — rows tagged PlanB in CSV only]\n" + report;
            }

            Debug.Log(report);
            EditorUtility.DisplayDialog(
                planBOnly ? "Fantasy Merchant Import (Plan B)" : "Fantasy Merchant Import",
                report,
                "OK");
        }
        catch (Exception exception)
        {
            Debug.LogError($"CSV import failed.\n{exception}");
            EditorUtility.DisplayDialog("Fantasy Merchant Import", exception.Message, "OK");
        }
    }

    /// <summary>
    /// When <paramref name="planBOnly"/> is true, only rows whose Scope column contains
    /// "PlanB" are imported. Rows with an empty Scope value are included (legacy CSV compatibility).
    /// </summary>
    private static bool IncludeRowForPlanFilter(CsvRow row, bool planBOnly)
    {
        if (!planBOnly)
        {
            return true;
        }

        var scope = row.GetValueOrDefault(ScopeColumnHeader);
        if (string.IsNullOrWhiteSpace(scope))
        {
            return true;
        }

        return scope.IndexOf("PlanB", StringComparison.OrdinalIgnoreCase) >= 0;
    }

    private static ContentScopeKind ParseScopeFromRow(CsvRow row)
    {
        var scope = row.GetValueOrDefault(ScopeColumnHeader);
        if (string.IsNullOrWhiteSpace(scope))
        {
            return ContentScopeKind.PlanB;
        }

        return scope.IndexOf("PlanA", StringComparison.OrdinalIgnoreCase) >= 0
            ? ContentScopeKind.PlanA
            : ContentScopeKind.PlanB;
    }

    private static string ImportRawMaterials(bool planBOnly)
    {
        var csvPath = FantasyMerchantDataPipeline.GetPreferredCsvPath(RawMaterialsCsvPath);
        var table = CsvTable.Load(
            csvPath,
            row => row.Count >= 13 && CellsMatch(row, "ID", 0) && RowContains(row, "Tier"));

        const string folder = ImportRoot + "/Plants";
        EnsureFolder(folder);

        var importedCount = 0;
        foreach (var row in table.DataRows)
        {
            if (!IncludeRowForPlanFilter(row, planBOnly))
            {
                continue;
            }

            var id = row.GetValueOrDefault("ID");
            if (string.IsNullOrWhiteSpace(id))
            {
                continue;
            }

            var asset = CreateOrLoadAsset<PlantData>($"{folder}/{SanitizeFileName(id)}.asset");
            asset.ApplyImportedPlant(
                id,
                row.GetValueOrDefault(1),
                ParseInt(row.GetValueOrDefault(4)),
                ParseFloat(row.GetValueOrDefault(5)),
                ParseInt(row.GetValueOrDefault(6)),
                row.GetValueOrDefault(2),
                row.GetValueOrDefault(3),
                row.GetValueOrDefault(7),
                row.GetValueOrDefault(8),
                row.GetValueOrDefault(9),
                ParseSignedInt(row.GetValueOrDefault(10)),
                ParseFloat(row.GetValueOrDefault(11)),
                ParseInt(row.GetValueOrDefault(12)),
                row.GetValueOrDefault(9),
                ToProjectRelativePath(csvPath),
                ParseScopeFromRow(row));
            EditorUtility.SetDirty(asset);
            importedCount++;
        }

        return $"Imported {importedCount} plant assets from {ToProjectRelativePath(csvPath)}";
    }

    private static string ImportResources(bool planBOnly)
    {
        var csvPath = FantasyMerchantDataPipeline.GetPreferredCsvPath(ResourceTableCsvPath);
        var table = CsvTable.Load(
            csvPath,
            row => row.Count >= 7 && CellsMatch(row, "Resource Name", 0) && RowContains(row, "Base Value"));

        const string folder = ImportRoot + "/Items";
        EnsureFolder(folder);

        var importedCount = 0;
        foreach (var row in table.DataRows)
        {
            if (!IncludeRowForPlanFilter(row, planBOnly))
            {
                continue;
            }

            var name = row.GetValueOrDefault("Resource Name");
            if (string.IsNullOrWhiteSpace(name))
            {
                continue;
            }

            var id = $"ITEM_{NormalizeId(name)}";
            var item = CreateOrLoadAsset<ItemDefinition>($"{folder}/{SanitizeFileName(id)}.asset");
            item.ApplyImportedItem(
                id,
                name,
                ParseItemType(row.GetValueOrDefault("Type")),
                ParseInt(row.GetValueOrDefault("Base Value")),
                row.GetValueOrDefault("Notes"),
                string.Empty,
                ToProjectRelativePath(csvPath),
                ParseScopeFromRow(row));
            EditorUtility.SetDirty(item);
            importedCount++;
        }

        return $"Imported {importedCount} item assets from {ToProjectRelativePath(csvPath)}";
    }

    private static string ImportHeroes(bool planBOnly)
    {
        var csvPath = FantasyMerchantDataPipeline.GetPreferredCsvPath(HeroTypeCsvPath);
        var table = CsvTable.Load(
            csvPath,
            row => row.Count >= 9 && CellsMatch(row, "Hero Type", 0) && RowContains(row, "Base HP"));

        const string folder = ImportRoot + "/Heroes";
        EnsureFolder(folder);

        var importedCount = 0;
        var rowIndex = 1;
        foreach (var row in table.DataRows)
        {
            if (!IncludeRowForPlanFilter(row, planBOnly))
            {
                continue;
            }

            var heroName = row.GetValueOrDefault("Hero Type");
            if (string.IsNullOrWhiteSpace(heroName))
            {
                continue;
            }

            var id = $"HERO_{NormalizeId(heroName)}_{rowIndex:00}";
            var hero = CreateOrLoadAsset<HeroDefinition>($"{folder}/{SanitizeFileName(id)}.asset");
            hero.ApplyImportedHero(
                id,
                heroName,
                row.GetValueOrDefault("Role"),
                row.GetValueOrDefault("Grade"),
                ParseInt(row.GetValueOrDefault("Base HP")),
                ParseInt(row.GetValueOrDefault("Base ATK")),
                row.GetValueOrDefault("Skill"),
                row.GetValueOrDefault("Scaling"),
                ParseInt(row.GetValueOrDefault("Cost (Gold)")),
                row.GetValueOrDefault("Notes"),
                ToProjectRelativePath(csvPath),
                ParseScopeFromRow(row));
            EditorUtility.SetDirty(hero);
            importedCount++;
            rowIndex++;
        }

        return $"Imported {importedCount} hero assets from {ToProjectRelativePath(csvPath)}";
    }

    private static string ImportMonsters(bool planBOnly)
    {
        var csvPath = FantasyMerchantDataPipeline.GetPreferredCsvPath(MonsterTypeCsvPath);
        var table = CsvTable.Load(
            csvPath,
            row => row.Count >= 9 && RowContains(row, "Monster Type") && RowContains(row, "HP") && RowContains(row, "ATK"));

        const string folder = ImportRoot + "/Monsters";
        EnsureFolder(folder);

        var importedCount = 0;
        foreach (var row in table.DataRows)
        {
            if (!IncludeRowForPlanFilter(row, planBOnly))
            {
                continue;
            }

            var id = row.GetValueOrDefault(0);
            var monsterName = row.GetValueOrDefault("Monster Type");
            if (string.IsNullOrWhiteSpace(monsterName))
            {
                continue;
            }

            if (string.IsNullOrWhiteSpace(id))
            {
                id = $"MON_{NormalizeId(monsterName)}";
            }

            var (goldMin, goldMax) = ParseRange(row.GetValueOrDefault("Drop Gold"));
            var monster = CreateOrLoadAsset<MonsterDefinition>($"{folder}/{SanitizeFileName(id)}.asset");
            monster.ApplyImportedMonster(
                id,
                monsterName,
                row.GetValueOrDefault("Level Range"),
                ParseInt(row.GetValueOrDefault("HP")),
                ParseInt(row.GetValueOrDefault("ATK")),
                goldMin,
                goldMax,
                row.GetValueOrDefault("Drop Item"),
                row.GetValueOrDefault("Drop Rate"),
                row.GetValueOrDefault("Notes"),
                ToProjectRelativePath(csvPath),
                ParseScopeFromRow(row));
            EditorUtility.SetDirty(monster);
            importedCount++;
        }

        return $"Imported {importedCount} monster assets from {ToProjectRelativePath(csvPath)}";
    }

    private static T CreateOrLoadAsset<T>(string assetPath) where T : ScriptableObject
    {
        var existing = AssetDatabase.LoadAssetAtPath<T>(assetPath);
        if (existing != null)
        {
            return existing;
        }

        var asset = ScriptableObject.CreateInstance<T>();
        AssetDatabase.CreateAsset(asset, assetPath);
        return asset;
    }

    private static void EnsureFolder(string folderPath)
    {
        var parts = folderPath.Split('/');
        var current = parts[0];
        for (var i = 1; i < parts.Length; i++)
        {
            var next = $"{current}/{parts[i]}";
            if (!AssetDatabase.IsValidFolder(next))
            {
                AssetDatabase.CreateFolder(current, parts[i]);
            }

            current = next;
        }
    }

    private static string NormalizeId(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return "UNNAMED";
        }

        var normalized = Regex.Replace(value.ToUpperInvariant(), @"[^A-Z0-9]+", "_");
        return normalized.Trim('_');
    }

    private static string SanitizeFileName(string value)
    {
        var sanitized = value;
        foreach (var invalidChar in Path.GetInvalidFileNameChars())
        {
            sanitized = sanitized.Replace(invalidChar, '_');
        }

        return sanitized.Replace(' ', '_');
    }

    private static bool CellsMatch(IReadOnlyList<string> row, string expectedValue, int index)
    {
        return row.Count > index &&
               string.Equals(row[index].Trim(), expectedValue, StringComparison.OrdinalIgnoreCase);
    }

    private static bool RowContains(IReadOnlyList<string> row, string expectedValue)
    {
        for (var i = 0; i < row.Count; i++)
        {
            if (row[i].IndexOf(expectedValue, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return true;
            }
        }

        return false;
    }

    private static ItemType ParseItemType(string value)
    {
        var normalized = value.Trim().ToLowerInvariant();
        return normalized switch
        {
            "currency" => ItemType.Currency,
            "material" => ItemType.Material,
            "consumable" => ItemType.Consumable,
            "tool" => ItemType.Tool,
            "equipment" => ItemType.Equipment,
            "seed" => ItemType.Seed,
            "resource" => ItemType.Resource,
            "rare" => ItemType.Resource,
            _ => ItemType.Unknown
        };
    }

    private static int ParseInt(string value)
    {
        var match = Regex.Match(value ?? string.Empty, @"-?\d[\d,]*");
        if (!match.Success)
        {
            return 0;
        }

        var digits = match.Value.Replace(",", string.Empty);
        return int.TryParse(digits, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsedValue)
            ? parsedValue
            : 0;
    }

    private static int ParseSignedInt(string value)
    {
        return ParseInt(value);
    }

    private static float ParseFloat(string value)
    {
        var match = Regex.Match(value ?? string.Empty, @"-?\d+(?:[.,]\d+)?");
        if (!match.Success)
        {
            return 0f;
        }

        var digits = match.Value.Replace(",", string.Empty);
        return float.TryParse(digits, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsedValue)
            ? parsedValue
            : 0f;
    }

    private static (int min, int max) ParseRange(string value)
    {
        var matches = Regex.Matches(value ?? string.Empty, @"\d+");
        if (matches.Count == 0)
        {
            return (0, 0);
        }

        if (matches.Count == 1)
        {
            var single = ParseInt(matches[0].Value);
            return (single, single);
        }

        var min = ParseInt(matches[0].Value);
        var max = ParseInt(matches[1].Value);
        return (min, Mathf.Max(min, max));
    }

    private static string ToProjectRelativePath(string absolutePath)
    {
        var projectRoot = Directory.GetCurrentDirectory().Replace('\\', '/').TrimEnd('/');
        var normalized = absolutePath.Replace('\\', '/');
        return normalized.StartsWith(projectRoot, StringComparison.OrdinalIgnoreCase)
            ? normalized.Substring(projectRoot.Length + 1)
            : normalized;
    }

    private sealed class CsvTable
    {
        private readonly Dictionary<string, int> headerIndexMap = new(StringComparer.OrdinalIgnoreCase);
        private readonly List<CsvRow> dataRows = new();

        public IReadOnlyList<CsvRow> DataRows => dataRows;

        public static CsvTable Load(string path, Func<List<string>, bool> headerMatcher)
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException($"CSV file not found: {path}");
            }

            var rows = FantasyMerchantCsvUtility.ParseRows(FantasyMerchantCsvUtility.ReadTextWithFallback(path));
            var headerIndex = rows.FindIndex(headerMatcher);
            if (headerIndex < 0)
            {
                throw new InvalidOperationException($"Could not find a header row in {path}");
            }

            var table = new CsvTable();
            table.Initialize(rows[headerIndex]);

            for (var i = headerIndex + 1; i < rows.Count; i++)
            {
                var row = rows[i];
                if (IsEmptyRow(row))
                {
                    continue;
                }

                table.dataRows.Add(new CsvRow(table.headerIndexMap, row));
            }

            return table;
        }

        private void Initialize(List<string> headers)
        {
            for (var i = 0; i < headers.Count; i++)
            {
                var header = headers[i].Trim();
                if (!string.IsNullOrWhiteSpace(header) && !headerIndexMap.ContainsKey(header))
                {
                    headerIndexMap.Add(header, i);
                }
            }
        }

        private static bool IsEmptyRow(IReadOnlyList<string> row)
        {
            for (var i = 0; i < row.Count; i++)
            {
                if (!string.IsNullOrWhiteSpace(row[i]))
                {
                    return false;
                }
            }

            return true;
        }
    }

    private sealed class CsvRow
    {
        private readonly IReadOnlyDictionary<string, int> headerIndexMap;
        private readonly IReadOnlyList<string> values;

        public CsvRow(IReadOnlyDictionary<string, int> headerIndexMap, IReadOnlyList<string> values)
        {
            this.headerIndexMap = headerIndexMap;
            this.values = values;
        }

        public string GetValueOrDefault(string headerName)
        {
            return headerIndexMap.TryGetValue(headerName, out var index) ? GetValueOrDefault(index) : string.Empty;
        }

        public string GetValueOrDefault(int index)
        {
            return index >= 0 && index < values.Count ? values[index].Trim() : string.Empty;
        }
    }
}
