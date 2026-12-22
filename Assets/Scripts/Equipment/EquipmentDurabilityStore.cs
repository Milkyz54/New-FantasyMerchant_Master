using System;
using System.Collections.Generic;
using FantasyMerchant.Inventory;

namespace FantasyMerchant.Equipment
{
    /// <summary>One queue per owner and item. Index zero is in use. Wardrobe stock is shared.</summary>
    public static class EquipmentDurabilityStore
    {
        private const string Wardrobe = "@wardrobe";
        private static readonly Dictionary<string, List<int>> Copies =
            new Dictionary<string, List<int>>(StringComparer.OrdinalIgnoreCase);

        private static string Owner => HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
        private static string Key(string owner, string id) => owner + "|" + id.Trim();

        private static List<int> Stock(string owner, string id)
        {
            string key = Key(owner, id);
            if (!Copies.TryGetValue(key, out var list))
                Copies[key] = list = new List<int>();
            return list;
        }

        private static void Promote(List<int> list)
        {
            if (list.Count < 2 || list[0] > 0) return;
            int i = list.FindIndex(v => v > 0);
            if (i < 0) return;
            list[0] = list[i];
            list[i] = 0;
        }

        public static void RegisterFresh(string id, int quantity, int knownExisting = 0, bool wardrobe = false)
        {
            if (quantity <= 0 || string.IsNullOrWhiteSpace(id)) return;
            var list = Stock(wardrobe ? Wardrobe : Owner, id);
            int max = EquipmentDurabilityRules.GetMaxDurability(id.Trim());
            while (list.Count < knownExisting) list.Add(max);
            for (int i = 0; i < quantity; i++) list.Add(max);
            if (!wardrobe) Promote(list);
        }

        private static int Take(string owner, string id, bool front)
        {
            var list = Stock(owner, id);
            if (list.Count == 0) return EquipmentDurabilityRules.GetMaxDurability(id);
            int index = front ? 0 : list.Count - 1;
            int value = list[index];
            list.RemoveAt(index);
            if (list.Count == 0) Copies.Remove(Key(owner, id));
            return value;
        }

        // Only after a successful inventory transaction. Failed transfers and rollbacks leave wear untouched.
        public static void TransferWardrobe(string id, bool deposit, bool equipped = false)
        {
            if (string.IsNullOrWhiteSpace(id)) return;
            int value = Take(deposit ? Owner : Wardrobe, id, equipped && deposit);
            var list = Stock(deposit ? Wardrobe : Owner, id);
            if (equipped && !deposit) list.Insert(0, value);
            else list.Add(value);
            if (!deposit) Promote(list);
            EquipmentDurabilitySaveBridge.CaptureAndSave();
        }

        public static void RemoveSoldCopy(string id)
        {
            if (string.IsNullOrWhiteSpace(id) || !Copies.ContainsKey(Key(Owner, id))) return;
            Take(Owner, id, false);
            EquipmentDurabilitySaveBridge.CaptureAndSave();
        }

        private static List<int> RepairQueue(string id, out int index)
        {
            var list = Stock(Owner, id);
            index = -1;
            int lowest = int.MaxValue;
            foreach (var candidate in new[] { list, Stock(Wardrobe, id) })
                for (int i = 0; i < candidate.Count; i++)
                    if (candidate[i] < lowest)
                    {
                        lowest = candidate[i];
                        index = i;
                        list = candidate;
                    }
            return list;
        }

        public static int RepairTarget(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return EquipmentDurabilityRules.DefaultMaxDurability;
            var list = RepairQueue(id, out int index);
            return index < 0 ? EquipmentDurabilityRules.GetMaxDurability(id.Trim()) : list[index];
        }

        public static void RepairOne(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return;
            var list = RepairQueue(id, out int index);
            if (index >= 0) list[index] = EquipmentDurabilityRules.GetMaxDurability(id.Trim());
        }

        public static int GetCurrent(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId)) return EquipmentDurabilityRules.DefaultMaxDurability;
            return Copies.TryGetValue(Key(Owner, itemId), out var list) && list.Count > 0
                ? list[0] : EquipmentDurabilityRules.GetMaxDurability(itemId.Trim());
        }

        public static void SetCurrent(string itemId, int current)
        {
            if (string.IsNullOrWhiteSpace(itemId)) return;
            var list = Stock(Owner, itemId);
            int value = UnityEngine.Mathf.Clamp(current, 0, EquipmentDurabilityRules.GetMaxDurability(itemId.Trim()));
            if (list.Count == 0) list.Add(value);
            else list[0] = value;
        }

        public static void RestoreToMax(string itemId)
        {
            if (!string.IsNullOrWhiteSpace(itemId)) SetCurrent(itemId, EquipmentDurabilityRules.GetMaxDurability(itemId.Trim()));
        }

        public static void ApplyWear(string itemId, int damageAmount)
        {
            if (damageAmount <= 0 || string.IsNullOrWhiteSpace(itemId)) return;
            SetCurrent(itemId, GetCurrent(itemId) - damageAmount);
            Promote(Stock(Owner, itemId));
        }

        public static void CaptureSnapshot(out string[] itemIds, out int[] currents)
        {
            var ids = new List<string>();
            var values = new List<int>();
            foreach (var pair in Copies)
                foreach (int value in pair.Value)
                {
                    ids.Add(pair.Key);
                    values.Add(value);
                }
            itemIds = ids.ToArray();
            currents = values.ToArray();
        }

        public static void ApplySnapshot(string[] itemIds, int[] currents)
        {
            Copies.Clear();
            if (itemIds == null || currents == null) return;
            for (int i = 0; i < Math.Min(itemIds.Length, currents.Length); i++)
            {
                if (string.IsNullOrWhiteSpace(itemIds[i])) continue;
                string key = itemIds[i].Trim();
                int split = key.IndexOf('|');
                // Legacy saves had one shared stack. Assign it once, never duplicate it across heroes.
                string owner = split < 0 ? Owner : key.Substring(0, split);
                string id = key.Substring(split + 1).Trim();
                if (owner.Length == 0 || id.Length == 0) continue;
                Stock(owner, id).Add(UnityEngine.Mathf.Clamp(currents[i], 0, EquipmentDurabilityRules.GetMaxDurability(id)));
            }
        }

        public static void ClearForTests() => Copies.Clear();
    }
}
