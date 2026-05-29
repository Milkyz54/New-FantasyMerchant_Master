using System;
using System.Collections.Generic;

namespace FantasyMerchant.Equipment
{
    /// <summary>Per-item durability (§HS9b). Key = itemId (same as upgrade tier).</summary>
    public static class EquipmentDurabilityStore
    {
        private static readonly Dictionary<string, int> CurrentByItem =
            new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        public static int GetCurrent(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return EquipmentDurabilityRules.DefaultMaxDurability;
            }

            string id = itemId.Trim();
            if (CurrentByItem.TryGetValue(id, out int current))
            {
                return current;
            }

            return EquipmentDurabilityRules.GetMaxDurability(id);
        }

        public static void SetCurrent(string itemId, int current)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return;
            }

            string id = itemId.Trim();
            int max = EquipmentDurabilityRules.GetMaxDurability(id);
            CurrentByItem[id] = UnityEngine.Mathf.Clamp(current, 0, max);
        }

        public static void RestoreToMax(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return;
            }

            string id = itemId.Trim();
            CurrentByItem[id] = EquipmentDurabilityRules.GetMaxDurability(id);
        }

        public static void ApplyWear(string itemId, int damageAmount)
        {
            if (damageAmount <= 0 || string.IsNullOrWhiteSpace(itemId))
            {
                return;
            }

            string id = itemId.Trim();
            int max = EquipmentDurabilityRules.GetMaxDurability(id);
            int next = GetCurrent(id) - damageAmount;
            CurrentByItem[id] = UnityEngine.Mathf.Clamp(next, 0, max);
        }

        public static void CaptureSnapshot(out string[] itemIds, out int[] currents)
        {
            if (CurrentByItem.Count == 0)
            {
                itemIds = Array.Empty<string>();
                currents = Array.Empty<int>();
                return;
            }

            itemIds = new string[CurrentByItem.Count];
            currents = new int[CurrentByItem.Count];
            int i = 0;
            foreach (KeyValuePair<string, int> pair in CurrentByItem)
            {
                itemIds[i] = pair.Key;
                currents[i] = pair.Value;
                i++;
            }
        }

        public static void ApplySnapshot(string[] itemIds, int[] currents)
        {
            CurrentByItem.Clear();
            if (itemIds == null || currents == null)
            {
                return;
            }

            int count = UnityEngine.Mathf.Min(itemIds.Length, currents.Length);
            for (int i = 0; i < count; i++)
            {
                if (string.IsNullOrWhiteSpace(itemIds[i]))
                {
                    continue;
                }

                SetCurrent(itemIds[i], currents[i]);
            }
        }

        public static void ClearForTests()
        {
            CurrentByItem.Clear();
        }
    }
}
