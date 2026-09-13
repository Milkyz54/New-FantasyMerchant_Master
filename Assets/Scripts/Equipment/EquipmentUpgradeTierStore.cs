using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Equipment
{
    /// <summary>Runtime tier per equipment item id (persists via <see cref="EquipmentUpgradeSaveBridge"/>).</summary>
    public static class EquipmentUpgradeTierStore
    {
        private static readonly Dictionary<string, int> TierByItemId =
            new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        public static int GetTier(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return 0;
            }

            string id = itemId.Trim();
            return TierByItemId.TryGetValue(id, out int tier) ? ClampTier(tier) : 0;
        }

        public static void SetTier(string itemId, int tier)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return;
            }

            string id = itemId.Trim();
            int clamped = ClampTier(tier);
            if (clamped <= 0)
            {
                TierByItemId.Remove(id);
                return;
            }

            TierByItemId[id] = clamped;
        }

        public static void ApplySnapshot(string[] itemIds, int[] tiers)
        {
            TierByItemId.Clear();
            if (itemIds == null || tiers == null)
            {
                return;
            }

            int count = Math.Min(itemIds.Length, tiers.Length);
            for (int i = 0; i < count; i++)
            {
                if (string.IsNullOrWhiteSpace(itemIds[i]))
                {
                    continue;
                }

                SetTier(itemIds[i], tiers[i]);
            }
        }

        public static void CaptureSnapshot(out string[] itemIds, out int[] tiers)
        {
            if (TierByItemId.Count == 0)
            {
                itemIds = Array.Empty<string>();
                tiers = Array.Empty<int>();
                return;
            }

            itemIds = new string[TierByItemId.Count];
            tiers = new int[TierByItemId.Count];
            int i = 0;
            foreach (KeyValuePair<string, int> pair in TierByItemId)
            {
                itemIds[i] = pair.Key;
                tiers[i] = pair.Value;
                i++;
            }
        }

        public static void ClearForTests()
        {
            TierByItemId.Clear();
        }

        private static int ClampTier(int tier)
        {
            return Mathf.Max(0, Mathf.Min(tier, EquipmentUpgradeRules.GetMaxTier()));
        }
    }
}
