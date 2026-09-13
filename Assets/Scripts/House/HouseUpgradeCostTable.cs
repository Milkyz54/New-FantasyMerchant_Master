using System;
using UnityEngine;

namespace FantasyMerchant.House
{
    [Serializable]
    public sealed class HouseUpgradeCostRow
    {
        public int fromTier;
        public int toTier;
        public int goldCost;
    }

    [Serializable]
    public sealed class HouseUpgradeCostRoot
    {
        public int schemaVersion = 1;
        public HouseUpgradeCostRow[] rows = Array.Empty<HouseUpgradeCostRow>();
    }

    /// <summary>
    /// Loads gold costs to advance house tier from <c>Resources/Data/HouseUpgradeCosts</c>.
    /// </summary>
    public static class HouseUpgradeCostTable
    {
        private const string ResourcePath = "Data/HouseUpgradeCosts";

        private static HouseUpgradeCostRoot cached;
        private static bool loaded;

        /// <summary>Returns gold to advance from <paramref name="currentTier"/> to next, or -1 if none.</summary>
        public static int GetGoldCostToAdvanceFrom(int currentTier)
        {
            EnsureLoaded();
            if (cached?.rows == null)
            {
                return -1;
            }

            int next = currentTier + 1;
            for (int i = 0; i < cached.rows.Length; i++)
            {
                HouseUpgradeCostRow r = cached.rows[i];
                if (r != null && r.fromTier == currentTier && r.toTier == next)
                {
                    return Mathf.Max(0, r.goldCost);
                }
            }

            return -1;
        }

        private static void EnsureLoaded()
        {
            if (loaded)
            {
                return;
            }

            loaded = true;
            TextAsset ta = Resources.Load<TextAsset>(ResourcePath);
            if (ta == null || string.IsNullOrWhiteSpace(ta.text))
            {
                cached = new HouseUpgradeCostRoot
                {
                    rows = new[]
                    {
                        new HouseUpgradeCostRow { fromTier = 1, toTier = 2, goldCost = 100000 },
                        new HouseUpgradeCostRow { fromTier = 2, toTier = 3, goldCost = 300000 }
                    }
                };

                Debug.LogWarning("[HouseUpgradeCostTable] Missing Resources/" + ResourcePath + " — using defaults.");
                return;
            }

            try
            {
                cached = JsonUtility.FromJson<HouseUpgradeCostRoot>(ta.text);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[HouseUpgradeCostTable] Parse failed: " + ex.Message);
                cached = new HouseUpgradeCostRoot();
            }

            if (cached == null || cached.rows == null)
            {
                cached = new HouseUpgradeCostRoot();
            }
        }
    }
}
