using System;
using System.Collections.Generic;
using FantasyMerchant.Inventory;
using UnityEngine;

namespace FantasyMerchant.Equipment
{
    /// <summary>Head / Body / Weapon / Ring L / Ring R per active hero (WeaponCraft v1.3).</summary>
    public static class HeroFiveSlotEquipmentStore
    {
        private const string PrefsPrefix = "fm.hero5slot.";

        private static readonly Dictionary<string, string[]> ByHero =
            new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);

        public static string GetEquipped(string heroId, EquipmentFiveSlotKind slot)
        {
            if (string.IsNullOrWhiteSpace(heroId))
            {
                return null;
            }

            string[] slots = GetOrCreateSlots(heroId.Trim());
            int idx = (int)slot;
            if (idx < 0 || idx >= slots.Length)
            {
                return null;
            }

            return string.IsNullOrWhiteSpace(slots[idx]) ? null : slots[idx];
        }

        public static void SetEquipped(string heroId, EquipmentFiveSlotKind slot, string itemId)
        {
            if (string.IsNullOrWhiteSpace(heroId))
            {
                return;
            }

            string[] slots = GetOrCreateSlots(heroId.Trim());
            int idx = (int)slot;
            if (idx < 0 || idx >= slots.Length)
            {
                return;
            }

            slots[idx] = string.IsNullOrWhiteSpace(itemId) ? null : itemId.Trim();
            Persist(heroId.Trim(), slots);
        }

        public static void ClearSlot(string heroId, EquipmentFiveSlotKind slot)
        {
            SetEquipped(heroId, slot, null);
        }

        public static void ClearForTests()
        {
            ByHero.Clear();
        }

        private static string[] GetOrCreateSlots(string heroId)
        {
            if (ByHero.TryGetValue(heroId, out string[] cached) && cached != null)
            {
                return cached;
            }

            string[] slots = LoadFromPrefs(heroId);
            ByHero[heroId] = slots;
            return slots;
        }

        private static string[] LoadFromPrefs(string heroId)
        {
            string key = PrefsPrefix + heroId;
            string raw = PlayerPrefs.GetString(key, string.Empty);
            if (string.IsNullOrWhiteSpace(raw))
            {
                return NewEmptySlots();
            }

            string[] parts = raw.Split('|');
            string[] slots = NewEmptySlots();
            for (int i = 0; i < slots.Length && i < parts.Length; i++)
            {
                slots[i] = string.IsNullOrWhiteSpace(parts[i]) ? null : parts[i].Trim();
            }

            return slots;
        }

        private static void Persist(string heroId, string[] slots)
        {
            string key = PrefsPrefix + heroId;
            string raw = string.Join("|", slots ?? NewEmptySlots());
            PlayerPrefs.SetString(key, raw);
            PlayerPrefs.Save();
        }

        private static string[] NewEmptySlots()
        {
            return new string[5];
        }

        public static string ResolveActiveHeroId()
        {
            return HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
        }
    }
}
