using System;
using System.Collections.Generic;

namespace FantasyMerchant.Equipment
{
    /// <summary>Front copy takes wear. Identical spares use the same order across saves.</summary>
    public static class EquipmentDurabilityStore
    {
        private static readonly Dictionary<string, int> CurrentByItem =
            new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        private static readonly Dictionary<string, List<int>> Spares =
            new Dictionary<string, List<int>>(StringComparer.OrdinalIgnoreCase);

        public static void RegisterFresh(string id, int quantity, int knownExisting = 0)
        {
            if (quantity <= 0 || string.IsNullOrWhiteSpace(id)) return;
            id = id.Trim();
            int max = EquipmentDurabilityRules.GetMaxDurability(id);
            // Legacy saves omit untouched copies. Only backfill copies known to be owned.
            if (knownExisting > 0)
            {
                if (!CurrentByItem.ContainsKey(id)) SetCurrent(id, max);
                int tracked = 1 + (Spares.TryGetValue(id, out var existing) ? existing.Count : 0);
                for (int i = tracked; i < knownExisting; i++) Append(id, max);
            }
            if (!CurrentByItem.ContainsKey(id))
            {
                SetCurrent(id, max);
                quantity--;
            }
            for (int i = 0; i < quantity; i++) Append(id, max);
            PromoteIfBroken(id);
        }

        private static void Append(string id, int value)
        {
            if (!Spares.TryGetValue(id, out var list)) Spares[id] = list = new List<int>();
            list.Add(UnityEngine.Mathf.Clamp(value, 0, EquipmentDurabilityRules.GetMaxDurability(id)));
        }

        private static void PromoteIfBroken(string id)
        {
            if (GetCurrent(id) > 0 || !Spares.TryGetValue(id, out var list)) return;
            int i = list.FindIndex(v => v > 0);
            if (i < 0) return;
            CurrentByItem[id] = list[i];
            list[i] = 0;
        }

        public static void RemoveSoldCopy(string id)
        {
            if (!CurrentByItem.ContainsKey(id)) return;
            if (Spares.TryGetValue(id, out var list) && list.Count > 0)
                list.RemoveAt(list.Count - 1);
            else CurrentByItem.Remove(id);
            EquipmentDurabilitySaveBridge.CaptureAndSave();
        }

        public static int RepairTarget(string id)
        {
            int value = GetCurrent(id);
            if (!string.IsNullOrWhiteSpace(id) && Spares.TryGetValue(id.Trim(), out var list))
                foreach (int other in list) value = Math.Min(value, other);
            return value;
        }

        public static void RepairOne(string id)
        {
            int lowest = RepairTarget(id);
            if (lowest == GetCurrent(id)) RestoreToMax(id);
            else Spares[id][Spares[id].IndexOf(lowest)] = EquipmentDurabilityRules.GetMaxDurability(id);
        }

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
            PromoteIfBroken(id);
        }

        public static void CaptureSnapshot(out string[] itemIds, out int[] currents)
        {
            if (CurrentByItem.Count == 0)
            {
                itemIds = Array.Empty<string>();
                currents = Array.Empty<int>();
                return;
            }

            int size = CurrentByItem.Count;
            foreach (var list in Spares.Values) size += list.Count;
            itemIds = new string[size];
            currents = new int[size];
            int i = 0;
            foreach (KeyValuePair<string, int> pair in CurrentByItem)
            {
                itemIds[i] = pair.Key;
                currents[i] = pair.Value;
                i++;
                if (Spares.TryGetValue(pair.Key, out var copies))
                    foreach (int value in copies)
                    {
                        itemIds[i] = pair.Key;
                        currents[i++] = value;
                    }
            }
        }

        public static void ApplySnapshot(string[] itemIds, int[] currents)
        {
            CurrentByItem.Clear();
            Spares.Clear();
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

                string id = itemIds[i].Trim();
                if (CurrentByItem.ContainsKey(id)) Append(id, currents[i]);
                else SetCurrent(id, currents[i]);
            }
        }

        public static void ClearForTests()
        {
            CurrentByItem.Clear();
            Spares.Clear();
        }
    }
}
