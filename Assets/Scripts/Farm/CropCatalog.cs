using System;
using System.Collections.Generic;
using System.Globalization;
using FantasyMerchant.Core;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    public readonly struct CropDefinition
    {
        public readonly string CropId;
        public readonly string SeedItemId;
        public readonly string HarvestItemId;
        public readonly int GrowDays;
        public readonly int YieldCount;
        public readonly string SeasonSpec;

        public CropDefinition(
            string cropId,
            string seedItemId,
            string harvestItemId,
            int growDays,
            int yieldCount,
            string seasonSpec = "Any")
        {
            CropId = cropId;
            SeedItemId = seedItemId;
            HarvestItemId = harvestItemId;
            GrowDays = growDays;
            YieldCount = yieldCount;
            SeasonSpec = string.IsNullOrWhiteSpace(seasonSpec) ? "Any" : seasonSpec.Trim();
        }
    }

    public static class CropCatalog
    {
        private static bool loaded;
        private static Dictionary<string, CropDefinition> bySeedId =
            new Dictionary<string, CropDefinition>(StringComparer.OrdinalIgnoreCase);
        private static Dictionary<string, CropDefinition> byCropId =
            new Dictionary<string, CropDefinition>(StringComparer.OrdinalIgnoreCase);

        public static void EnsureLoaded(CsvDataLibrary library = null)
        {
            if (loaded)
            {
                return;
            }

            TextAsset csv = null;
            if (library != null && library.CropDataTable != null)
            {
                csv = library.CropDataTable;
            }

            if (csv == null)
            {
                csv = Resources.Load<TextAsset>("Data/CropData");
            }

            if (csv == null || string.IsNullOrWhiteSpace(csv.text))
            {
                loaded = true;
                return;
            }

            Parse(csv.text);
            loaded = true;
        }

        public static IEnumerable<CropDefinition> All
        {
            get
            {
                EnsureLoaded();
                return byCropId.Values;
            }
        }

        public static bool TryGetByCropId(string cropId, out CropDefinition def)
        {
            EnsureLoaded();
            def = default;
            if (string.IsNullOrWhiteSpace(cropId))
            {
                return false;
            }

            return byCropId.TryGetValue(cropId.Trim(), out def);
        }

        public static bool TryGetBySeedItemId(string seedItemId, out CropDefinition def)
        {
            EnsureLoaded();
            def = default;
            if (string.IsNullOrWhiteSpace(seedItemId))
            {
                return false;
            }

            return bySeedId.TryGetValue(ResolveSeedKey(seedItemId), out def);
        }

        /// <summary>V9 §26 H1 — HEART_T1–3 plant the crop whose seed is the generic BossHeart (Magic Fruit).</summary>
        private static string ResolveSeedKey(string seedItemId)
        {
            string id = seedItemId.Trim();
            return FantasyMerchant.Inventory.BossHeartItemRules.IsHeartId(id)
                ? FantasyMerchant.Inventory.BossHeartItemRules.LegacyBossHeart
                : id;
        }

        public static bool IsRegisteredPlantingItem(string itemId)
        {
            EnsureLoaded();
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            return bySeedId.ContainsKey(ResolveSeedKey(itemId));
        }

        private static void Parse(string text)
        {
            bySeedId = new Dictionary<string, CropDefinition>(StringComparer.OrdinalIgnoreCase);
            byCropId = new Dictionary<string, CropDefinition>(StringComparer.OrdinalIgnoreCase);
            string[] lines = text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            if (lines.Length < 2)
            {
                return;
            }

            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (string.IsNullOrEmpty(line) || line.StartsWith("#", StringComparison.Ordinal))
                {
                    continue;
                }

                string[] cols = SplitCsvLine(line);
                if (cols.Length < 5)
                {
                    continue;
                }

                string cropId = cols[0].Trim();
                string seedItemId = cols[1].Trim();
                string harvestItemId = cols[2].Trim();
                if (!int.TryParse(cols[3].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int growDays))
                {
                    growDays = 1;
                }

                if (!int.TryParse(cols[4].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int yieldCount))
                {
                    yieldCount = 1;
                }

                string seasonSpec = cols.Length >= 8 ? cols[7].Trim() : "Any";

                if (string.IsNullOrEmpty(seedItemId))
                {
                    continue;
                }

                var def = new CropDefinition(
                    cropId,
                    seedItemId,
                    harvestItemId,
                    Mathf.Max(1, growDays),
                    Mathf.Max(1, yieldCount),
                    seasonSpec);
                bySeedId[seedItemId] = def;
                if (!string.IsNullOrEmpty(cropId))
                {
                    byCropId[cropId] = def;
                }
            }
        }

        private static string[] SplitCsvLine(string line)
        {
            var list = new List<string>();
            bool inQuotes = false;
            var current = new System.Text.StringBuilder();
            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (c == '"')
                {
                    inQuotes = !inQuotes;
                    continue;
                }

                if (c == ',' && !inQuotes)
                {
                    list.Add(current.ToString());
                    current.Length = 0;
                    continue;
                }

                current.Append(c);
            }

            list.Add(current.ToString());
            return list.ToArray();
        }
    }
}
