using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Economy
{
    [Serializable]
    public class FoodCraftBuffEffectLineJson
    {
        public string recipeId;
        public string summaryTh;
    }

    [Serializable]
    public class FoodCraftBuffEffectLinesRootJson
    {
        public int schemaVersion;
        public FoodCraftBuffEffectLineJson[] lines;
    }

    /// <summary>§FC — effect copy for craft detail UI (from FoodCraftBuffEffectLines.json).</summary>
    public static class FoodCraftBuffEffectCatalog
    {
        private const string ResourcePath = "Data/FoodCraftBuffEffectLines";

        private static readonly Dictionary<string, string> SummaryByRecipeId =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        private static bool loaded;

        public static void EnsureLoaded()
        {
            if (loaded)
            {
                return;
            }

            loaded = true;
            SummaryByRecipeId.Clear();
            TextAsset ta = Resources.Load<TextAsset>(ResourcePath);
            if (ta == null || string.IsNullOrWhiteSpace(ta.text))
            {
                return;
            }

            try
            {
                FoodCraftBuffEffectLinesRootJson root =
                    JsonUtility.FromJson<FoodCraftBuffEffectLinesRootJson>(ta.text);
                if (root?.lines == null)
                {
                    return;
                }

                for (int i = 0; i < root.lines.Length; i++)
                {
                    FoodCraftBuffEffectLineJson row = root.lines[i];
                    if (row == null || string.IsNullOrWhiteSpace(row.recipeId))
                    {
                        continue;
                    }

                    SummaryByRecipeId[row.recipeId.Trim()] = row.summaryTh ?? string.Empty;
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[FoodCraftBuffEffectCatalog] Parse error: " + ex.Message);
            }
        }

        public static void ClearForTests()
        {
            SummaryByRecipeId.Clear();
            loaded = false;
        }

        public static bool TryGetSummaryForRecipe(string recipeId, out string summaryTh)
        {
            EnsureLoaded();
            summaryTh = null;
            if (string.IsNullOrWhiteSpace(recipeId))
            {
                return false;
            }

            return SummaryByRecipeId.TryGetValue(recipeId.Trim(), out summaryTh) &&
                   !string.IsNullOrWhiteSpace(summaryTh);
        }
    }
}
