using System;
using System.Collections.Generic;
using FantasyMerchant.Hero;
using UnityEngine;

namespace FantasyMerchant.Inventory
{
    /// <summary>PlayerPrefs persistence for hero bags + wardrobe (HS5).</summary>
    public static class HeroInventorySaveBridge
    {
        public const string PlayerPrefsKey = "FantasyMerchant.HeroInventorySave.v1";
        private static bool _suppressSave;

        [Serializable]
        private sealed class HeroBagSaveRow
        {
            public string heroId;
            public string[] itemIds;
            public int[] quantities;
            public int[] upgradeTiers;
        }

        [Serializable]
        private sealed class SaveRootV1
        {
            public int schemaVersion = 2;
            public HeroBagSaveRow[] heroBags;
            public string[] wardrobeItemIds;
            public int[] wardrobeQuantities;
            public int[] wardrobeUpgradeTiers;
        }

        public static void CaptureAndSave()
        {
            if (_suppressSave)
            {
                return;
            }

            HeroInventorySystem inv = HeroInventorySystem.Instance;
            WardrobeSystem wardrobe = WardrobeSystem.Instance;
            if (inv == null && wardrobe == null)
            {
                return;
            }

            var bagRows = new List<HeroBagSaveRow>();
            if (inv != null)
            {
                HeroRosterRootJson roster = HeroProgressionDataCatalog.HeroRoster;
                if (roster?.heroes != null)
                {
                    for (int i = 0; i < roster.heroes.Length; i++)
                    {
                        HeroRosterEntryJson entry = roster.heroes[i];
                        if (entry == null || string.IsNullOrWhiteSpace(entry.id))
                        {
                            continue;
                        }

                        bagRows.Add(SerializeBag(entry.id.Trim(), inv.CaptureBagSnapshot(entry.id)));
                    }
                }
            }

            HeroItemSlot[] wardrobeSlots = wardrobe != null
                ? wardrobe.CaptureSnapshot()
                : new HeroItemSlot[WardrobeRules.SlotCount];

            SaveRootV1 root = new SaveRootV1
            {
                heroBags = bagRows.ToArray(),
                wardrobeItemIds = ExtractIds(wardrobeSlots),
                wardrobeQuantities = ExtractQtys(wardrobeSlots),
                wardrobeUpgradeTiers = ExtractTiers(wardrobeSlots)
            };

            PlayerPrefs.SetString(PlayerPrefsKey, JsonUtility.ToJson(root));
            PlayerPrefs.Save();
        }

        public static bool TryApplySaved()
        {
            HeroInventorySystem inv = HeroInventorySystem.Instance;
            WardrobeSystem wardrobe = WardrobeSystem.Instance;
            if (inv == null || wardrobe == null)
            {
                return false;
            }

            if (!TryLoad(out SaveRootV1 root) || root == null)
            {
                return false;
            }

            _suppressSave = true;
            try
            {
                inv.EnsureDefaultBagsForRoster();
                if (root.heroBags != null)
                {
                    for (int i = 0; i < root.heroBags.Length; i++)
                    {
                        HeroBagSaveRow row = root.heroBags[i];
                        if (row == null || string.IsNullOrWhiteSpace(row.heroId))
                        {
                            continue;
                        }

                        inv.ApplyBagSnapshot(row.heroId, DeserializeBag(row));
                    }
                }

                wardrobe.ApplySnapshot(DeserializeWardrobe(root));
            }
            finally
            {
                _suppressSave = false;
            }

            return true;
        }

        public static void ClearSaved()
        {
            PlayerPrefs.DeleteKey(PlayerPrefsKey);
            PlayerPrefs.Save();
        }

        private static HeroBagSaveRow SerializeBag(string heroId, HeroItemSlot[] slots)
        {
            return new HeroBagSaveRow
            {
                heroId = heroId,
                itemIds = ExtractIds(slots),
                quantities = ExtractQtys(slots),
                upgradeTiers = ExtractTiers(slots)
            };
        }

        private static HeroItemSlot[] DeserializeBag(HeroBagSaveRow row)
        {
            var bag = new HeroItemSlot[HeroInventoryRules.SlotsPerHero];
            if (row?.itemIds == null || row.quantities == null)
            {
                return bag;
            }

            int count = Mathf.Min(HeroInventoryRules.SlotsPerHero, row.itemIds.Length, row.quantities.Length);
            for (int i = 0; i < count; i++)
            {
                string id = row.itemIds[i];
                int qty = row.quantities[i];
                if (string.IsNullOrWhiteSpace(id) || qty <= 0)
                {
                    bag[i] = HeroItemSlot.Empty;
                }
                else
                {
                    int tier = row.upgradeTiers != null && i < row.upgradeTiers.Length
                        ? row.upgradeTiers[i]
                        : 0;
                    bag[i] = new HeroItemSlot { itemId = id.Trim(), quantity = qty, upgradeTier = tier };
                }
            }

            HeroInventorySaveTierLegacyBridge.ApplyLegacyGlobalTiersToBag(bag);
            return bag;
        }

        private static HeroItemSlot[] DeserializeWardrobe(SaveRootV1 root)
        {
            var slots = new HeroItemSlot[WardrobeRules.SlotCount];
            if (root?.wardrobeItemIds == null || root.wardrobeQuantities == null)
            {
                return slots;
            }

            int count = Mathf.Min(WardrobeRules.SlotCount, root.wardrobeItemIds.Length, root.wardrobeQuantities.Length);
            for (int i = 0; i < count; i++)
            {
                string id = root.wardrobeItemIds[i];
                int qty = root.wardrobeQuantities[i];
                if (string.IsNullOrWhiteSpace(id) || qty <= 0)
                {
                    slots[i] = HeroItemSlot.Empty;
                }
                else
                {
                    int tier = root.wardrobeUpgradeTiers != null && i < root.wardrobeUpgradeTiers.Length
                        ? root.wardrobeUpgradeTiers[i]
                        : 0;
                    slots[i] = new HeroItemSlot { itemId = id.Trim(), quantity = qty, upgradeTier = tier };
                }
            }

            HeroInventorySaveTierLegacyBridge.ApplyLegacyGlobalTiersToBag(slots);
            return slots;
        }

        private static string[] ExtractIds(HeroItemSlot[] slots)
        {
            if (slots == null)
            {
                return Array.Empty<string>();
            }

            var ids = new string[slots.Length];
            for (int i = 0; i < slots.Length; i++)
            {
                ids[i] = slots[i].IsEmpty ? string.Empty : slots[i].itemId;
            }

            return ids;
        }

        private static int[] ExtractQtys(HeroItemSlot[] slots)
        {
            if (slots == null)
            {
                return Array.Empty<int>();
            }

            var qtys = new int[slots.Length];
            for (int i = 0; i < slots.Length; i++)
            {
                qtys[i] = slots[i].IsEmpty ? 0 : slots[i].quantity;
            }

            return qtys;
        }

        private static int[] ExtractTiers(HeroItemSlot[] slots)
        {
            if (slots == null)
            {
                return Array.Empty<int>();
            }

            var tiers = new int[slots.Length];
            for (int i = 0; i < slots.Length; i++)
            {
                tiers[i] = slots[i].IsEmpty
                    ? 0
                    : HeroInventoryGearTierStackRules.GetSlotTier(slots[i]);
            }

            return tiers;
        }

        private static bool TryLoad(out SaveRootV1 root)
        {
            root = null;
            if (!PlayerPrefs.HasKey(PlayerPrefsKey))
            {
                return false;
            }

            string json = PlayerPrefs.GetString(PlayerPrefsKey, string.Empty);
            if (string.IsNullOrWhiteSpace(json))
            {
                return false;
            }

            try
            {
                root = JsonUtility.FromJson<SaveRootV1>(json);
                return root != null;
            }
            catch
            {
                return false;
            }
        }
    }
}
