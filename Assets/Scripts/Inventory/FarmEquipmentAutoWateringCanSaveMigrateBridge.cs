using System;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using UnityEngine;

namespace FantasyMerchant.Inventory
{
    /// <summary>[5a] §FE-8: migrate deprecated TL001 stacks to TL-WC01 (WateringCan).</summary>
    public static class FarmEquipmentAutoWateringCanSaveMigrateBridge
    {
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

        public static void RunBeforeLoad()
        {
            if (!PlayerPrefs.HasKey(HeroInventorySaveBridge.PlayerPrefsKey))
            {
                return;
            }

            string json = PlayerPrefs.GetString(HeroInventorySaveBridge.PlayerPrefsKey, string.Empty);
            if (string.IsNullOrWhiteSpace(json))
            {
                return;
            }

            try
            {
                SaveRootV1 root = JsonUtility.FromJson<SaveRootV1>(json);
                if (root == null || !RewriteDeprecatedItemIds(root))
                {
                    return;
                }

                PlayerPrefs.SetString(HeroInventorySaveBridge.PlayerPrefsKey, JsonUtility.ToJson(root));
                PlayerPrefs.Save();
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[FarmEquipmentAutoWateringCanSaveMigrateBridge] Save migrate failed: " + ex.Message);
            }
        }

        public static void MigrateRuntimeIfNeeded()
        {
            MigrateHeroBags();
            MigrateWardrobe();
            MigrateMerchantInventory();
        }

        private static void MigrateHeroBags()
        {
            HeroInventorySystem inv = HeroInventorySystem.Instance;
            if (inv == null)
            {
                return;
            }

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

                    MigrateHeroBag(inv, entry.id.Trim());
                }
            }

            MigrateHeroBag(inv, HeroProgressionRules.MerchantHeroId);
            MigrateHeroBag(inv, "HERO_FALLBACK");
        }

        private static void MigrateHeroBag(HeroInventorySystem inv, string heroId)
        {
            if (inv == null || string.IsNullOrWhiteSpace(heroId))
            {
                return;
            }

            int count = inv.CountItem(heroId, FarmEquipmentDeprecatedItemRules.DeprecatedAutoWateringCanId);
            if (count <= 0)
            {
                return;
            }

            if (inv.TryRemoveItem(heroId, FarmEquipmentDeprecatedItemRules.DeprecatedAutoWateringCanId, count))
            {
                inv.TryAddItem(heroId, FarmEquipmentDeprecatedItemRules.AutoWateringCanReplacementId, count);
            }
        }

        private static void MigrateWardrobe()
        {
            WardrobeSystem wardrobe = WardrobeSystem.Instance;
            if (wardrobe == null)
            {
                return;
            }

            var slots = wardrobe.GetSlotsReadOnly();
            bool changed = false;
            var updated = new HeroItemSlot[slots.Count];
            for (int i = 0; i < slots.Count; i++)
            {
                HeroItemSlot slot = slots[i];
                if (!slot.IsEmpty &&
                    FarmEquipmentDeprecatedItemRules.TryGetMigratedItemId(slot.itemId, out string migratedId))
                {
                    updated[i] = new HeroItemSlot
                    {
                        itemId = migratedId,
                        quantity = slot.quantity,
                        upgradeTier = slot.upgradeTier
                    };
                    changed = true;
                }
                else
                {
                    updated[i] = slot;
                }
            }

            if (changed)
            {
                wardrobe.ApplySnapshot(updated);
            }
        }

        private static void MigrateMerchantInventory()
        {
            InventorySystem merchant = InventorySystem.Instance;
            if (merchant == null)
            {
                return;
            }

            int count = merchant.GetCount(FarmEquipmentDeprecatedItemRules.DeprecatedAutoWateringCanId);
            if (count <= 0)
            {
                return;
            }

            if (merchant.RemoveItem(FarmEquipmentDeprecatedItemRules.DeprecatedAutoWateringCanId, count))
            {
                merchant.AddItem(FarmEquipmentDeprecatedItemRules.AutoWateringCanReplacementId, count);
            }
        }

        private static bool RewriteDeprecatedItemIds(SaveRootV1 root)
        {
            bool changed = false;
            if (root.heroBags != null)
            {
                for (int i = 0; i < root.heroBags.Length; i++)
                {
                    if (RewriteItemIdArray(root.heroBags[i]?.itemIds))
                    {
                        changed = true;
                    }
                }
            }

            if (RewriteItemIdArray(root.wardrobeItemIds))
            {
                changed = true;
            }

            return changed;
        }

        private static bool RewriteItemIdArray(string[] itemIds)
        {
            if (itemIds == null)
            {
                return false;
            }

            bool changed = false;
            for (int i = 0; i < itemIds.Length; i++)
            {
                if (FarmEquipmentDeprecatedItemRules.TryGetMigratedItemId(itemIds[i], out string migratedId))
                {
                    itemIds[i] = migratedId;
                    changed = true;
                }
            }

            return changed;
        }
    }
}
