using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Text;
using UnityEngine;

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = true)]
public sealed class CsvHeaderAttribute : Attribute
{
    public string HeaderName { get; }

    public CsvHeaderAttribute(string headerName)
    {
        HeaderName = headerName;
    }
}

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = false)]
public sealed class CsvRequiredAttribute : Attribute
{
}

public static class CsvReflectionMapper
{
    public static List<T> LoadFromResources<T>(string resourcePath, Func<T, bool> rowFilter = null)
        where T : new()
    {
        var asset = Resources.Load<TextAsset>(resourcePath);
        if (asset != null)
            return ParseText<T>(asset.text, rowFilter);

        string fileName = Path.GetFileName(resourcePath) + ".csv";
        string[] fallbackPaths =
        {
            Path.Combine(Application.dataPath, "Resources", "Data", fileName),
            Path.Combine(Application.dataPath, "Data", fileName),
            Path.Combine(Directory.GetCurrentDirectory(), "Data", fileName),
            Path.Combine(Directory.GetCurrentDirectory(), "Assets", "Resources", "Data", fileName),
        };

        foreach (var fallbackPath in fallbackPaths)
        {
            if (!File.Exists(fallbackPath)) continue;
            try
            {
                return ParseText<T>(File.ReadAllText(fallbackPath), rowFilter);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[CsvReflectionMapper] อ่าน fallback csv ไม่สำเร็จ: {fallbackPath} | {ex.Message}");
            }
        }

        Debug.LogError($"[CsvReflectionMapper] ไม่พบ {resourcePath} ทั้งใน Resources/ และ fallback file paths");
        return new List<T>();
    }

    public static List<T> ParseText<T>(string csvText, Func<T, bool> rowFilter = null)
        where T : new()
    {
        var result = new List<T>();
        if (string.IsNullOrWhiteSpace(csvText)) return result;

        var lines = csvText.Replace("\r\n", "\n").Split('\n');
        if (lines.Length == 0) return result;

        var headers = SplitRow(lines[0]);
        var memberMap = BuildMemberMap<T>(headers);
        if (memberMap.Count == 0) return result;

        // build list of required member indices for better validation
        var requiredIndices = new List<int>();
        var members = typeof(T).GetMembers(BindingFlags.Public | BindingFlags.Instance);
        foreach (var kv in memberMap)
        {
            var member = kv.Value;
            foreach (var attr in member.GetCustomAttributes(typeof(CsvRequiredAttribute), true))
            {
                if (attr is CsvRequiredAttribute)
                {
                    requiredIndices.Add(kv.Key);
                    break;
                }
            }
        }

        for (int i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i])) continue;

            var columns = SplitRow(lines[i]);
            var row = new T();
            bool mappedAny = false;
            var assignedIndices = new System.Collections.Generic.HashSet<int>();

            foreach (var kv in memberMap)
            {
                if (kv.Key >= columns.Length) continue;
                string raw = columns[kv.Key];
                if (string.IsNullOrWhiteSpace(raw)) continue;

                if (!TryAssignValue(row, kv.Value, raw))
                    continue;

                mappedAny = true;
                assignedIndices.Add(kv.Key);
            }

            // Validate required fields presence for this row
            if (requiredIndices.Count > 0)
            {
                foreach (var req in requiredIndices)
                {
                    if (!assignedIndices.Contains(req))
                    {
                        Debug.LogWarning($"[CsvReflectionMapper] Missing required column '{headers[req]}' at line {i + 1}");
                    }
                }
            }

            if (!mappedAny) continue;
            if (rowFilter != null && !rowFilter(row)) continue;
            result.Add(row);
        }

        return result;
    }

    static Dictionary<int, MemberInfo> BuildMemberMap<T>(string[] headers)
    {
        var map = new Dictionary<int, MemberInfo>();
        var members = typeof(T).GetMembers(BindingFlags.Public | BindingFlags.Instance);

        for (int i = 0; i < headers.Length; i++)
        {
            string normalizedHeader = Normalize(headers[i]);
            if (string.IsNullOrWhiteSpace(normalizedHeader)) continue;

            foreach (var member in members)
            {
                if (member.MemberType != MemberTypes.Field && member.MemberType != MemberTypes.Property)
                    continue;

                if (Normalize(member.Name) == normalizedHeader || HasAlias(member, normalizedHeader))
                {
                    map[i] = member;
                    break;
                }
            }
        }

        return map;
    }

    static bool HasAlias(MemberInfo member, string normalizedHeader)
    {
        foreach (var attr in member.GetCustomAttributes(typeof(CsvHeaderAttribute), true))
        {
            if (attr is CsvHeaderAttribute header && Normalize(header.HeaderName) == normalizedHeader)
                return true;
        }
        return false;
    }

    static bool TryAssignValue<T>(T target, MemberInfo member, string raw)
    {
        Type targetType = member switch
        {
            FieldInfo field => field.FieldType,
            PropertyInfo property => property.PropertyType,
            _ => null
        };
        if (targetType == null) return false;

        object converted = ConvertValue(raw, targetType);
        if (converted == null && targetType.IsValueType && Nullable.GetUnderlyingType(targetType) == null)
            return false;

        switch (member)
        {
            case FieldInfo field:
                field.SetValue(target, converted);
                return true;
            case PropertyInfo property when property.CanWrite:
                property.SetValue(target, converted);
                return true;
            default:
                return false;
        }
    }

    static object ConvertValue(string raw, Type targetType)
    {
        Type effectiveType = Nullable.GetUnderlyingType(targetType) ?? targetType;
        string cleaned = raw.Trim();

        if (effectiveType == typeof(string))
            return cleaned;

        if (effectiveType == typeof(int))
        {
            cleaned = ExtractNumericToken(cleaned);
            if (int.TryParse(cleaned, NumberStyles.Integer, CultureInfo.InvariantCulture, out int intValue))
                return intValue;
            if (float.TryParse(cleaned, NumberStyles.Float, CultureInfo.InvariantCulture, out float floatValue))
                return Mathf.RoundToInt(floatValue);
            return 0;
        }

        if (effectiveType == typeof(float))
        {
            cleaned = ExtractNumericToken(cleaned);
            if (float.TryParse(cleaned, NumberStyles.Float, CultureInfo.InvariantCulture, out float floatValue))
                return floatValue;
            return 0f;
        }

        if (effectiveType == typeof(bool))
        {
            if (bool.TryParse(cleaned, out bool boolValue))
                return boolValue;
            return cleaned == "1" || cleaned.Equals("yes", StringComparison.OrdinalIgnoreCase);
        }

        if (effectiveType.IsEnum)
        {
            if (Enum.TryParse(effectiveType, cleaned, true, out object enumValue))
                return enumValue;
        }

        return null;
    }

    static string Normalize(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return string.Empty;

        var sb = new StringBuilder(value.Length);
        foreach (char ch in value)
        {
            if (char.IsLetterOrDigit(ch))
                sb.Append(char.ToLowerInvariant(ch));
        }
        return sb.ToString();
    }

    static string[] SplitRow(string line)
    {
        var result = new List<string>();
        var current = new StringBuilder();
        bool inQuotes = false;

        for (int i = 0; i < line.Length; i++)
        {
            char ch = line[i];
            if (ch == '"')
            {
                if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                {
                    current.Append('"');
                    i++;
                    continue;
                }
                inQuotes = !inQuotes;
                continue;
            }

            if (ch == ',' && !inQuotes)
            {
                result.Add(current.ToString().Trim());
                current.Clear();
            }
            else
            {
                current.Append(ch);
            }
        }

        result.Add(current.ToString().Trim());
        return result.ToArray();
    }

    static string ExtractNumericToken(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return "0";
        string cleaned = raw.Replace(",", "").Replace("%", "");
        var match = Regex.Match(cleaned, @"[-+]?\d+(\.\d+)?");
        return match.Success ? match.Value : "0";
    }
}
