using System;
using System.Collections.Generic;
using FantasyMerchant.City;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>NPC shop Sell tab — lists hero bag (I) stacks · sell at any merchant (§HS12 UX).</summary>
    public static class NpcShopHeroBagSellBridge
    {
        public static string ResolveActiveHeroId()
        {
            string id = HeroUnlockStateSystem.Instance?.ActiveHeroId;
            return string.IsNullOrWhiteSpace(id) ? HeroProgressionRules.MerchantHeroId : id.Trim();
        }

        public static List<(string id, int qty, string sortKey)> CollectSellRows()
        {
            var rows = new List<(string id, int qty, string sortKey)>();
            HeroInventorySystem inv = HeroInventorySystem.Instance;
            if (inv == null)
            {
                return rows;
            }

            string heroId = ResolveActiveHeroId();
            IReadOnlyList<HeroItemSlot> bag = inv.GetBagReadOnly(heroId);
            if (bag == null)
            {
                return rows;
            }

            var counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < bag.Count; i++)
            {
                HeroItemSlot slot = bag[i];
                if (slot.IsEmpty || string.IsNullOrWhiteSpace(slot.itemId))
                {
                    continue;
                }

                string id = slot.itemId.Trim();
                if (!IsSellEligible(id))
                {
                    continue;
                }

                if (counts.TryGetValue(id, out int existing))
                {
                    counts[id] = existing + slot.quantity;
                }
                else
                {
                    counts[id] = slot.quantity;
                }
            }

            foreach (KeyValuePair<string, int> pair in counts)
            {
                rows.Add((pair.Key, pair.Value, ResolveSortKey(pair.Key)));
            }

            rows.Sort((a, b) => string.Compare(a.sortKey, b.sortKey, StringComparison.OrdinalIgnoreCase));
            return rows;
        }

        public static bool IsSellEligible(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            string id = itemId.Trim();
            HeroInventorySystem inv = HeroInventorySystem.Instance;
            if (inv == null || inv.CountItem(ResolveActiveHeroId(), id) < 1)
            {
                return false;
            }

            return GetDisplaySellUnitPrice(id) > 0;
        }

        public static int GetDisplaySellUnitPrice(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return 0;
            }

            string id = itemId.Trim();
            BuildingDataCatalog.EnsureLoaded();
            if (BuildingDataCatalog.TryGetBuilding(id, out BuildingEntryJson building) && building != null)
            {
                return Mathf.Max(0, building.sellBackPrice);
            }

            ItemDatabase.EnsureLoaded();
            if (!ItemDatabase.TryGetItem(id, out ItemDbEntry entry) || entry == null)
            {
                return 0;
            }

            if (entry.sellPrice > 0)
            {
                return entry.sellPrice;
            }

            return Mathf.Max(0, entry.npcBuyPrice);
        }

        public static bool TrySellOneFromHeroBag(string itemId)
        {
            if (!IsSellEligible(itemId))
            {
                return false;
            }

            string id = itemId.Trim();
            int unit = GetDisplaySellUnitPrice(id);
            if (unit <= 0)
            {
                return false;
            }

            string heroId = ResolveActiveHeroId();
            HeroInventorySystem inv = HeroInventorySystem.Instance;
            LedgerSystem led = LedgerSystem.Instance ??
                UnityEngine.Object.FindFirstObjectByType<LedgerSystem>();
            if (inv == null || led == null)
            {
                return false;
            }

            if (TrySellHeroBagStack(heroId, id, unit, inv, led))
            {
                NotifySellResult(true, id, unit);
                return true;
            }

            NotifySellResult(false, id, unit);
            return false;
        }

        private static bool TrySellHeroBagStack(
            string heroId,
            string itemId,
            int unitPrice,
            HeroInventorySystem inv,
            LedgerSystem led)
        {
            if (!inv.TryRemoveItem(heroId, itemId, 1))
            {
                return false;
            }

            led.RecordIncome("NpcShopHeroBagSell", unitPrice);
            MerchantExpSaleBridge.OnSaleGoldEarned(unitPrice);
            HeroInventorySaveBridge.CaptureAndSave();
            return true;
        }

        private static void NotifySellResult(bool ok, string itemId, int unitPrice)
        {
            ItemDatabase.EnsureLoaded();
            string label = ItemDatabase.GetItemDisplayName(itemId);
            BuildingDataCatalog.EnsureLoaded();
            if (BuildingDataCatalog.TryGetBuilding(itemId, out BuildingEntryJson b) && b != null)
            {
                label = BuildingDataCatalog.GetBuildingDisplayName(b);
            }

            UIManager ui = UIManager.Instance;
            if (ui == null)
            {
                return;
            }

            if (ok)
            {
                ui.ShowGlobalStatus($"Sold {label} x1 for {unitPrice} gold");
            }
            else
            {
                ui.ShowPrompt($"Sell failed: {label} x1");
            }
        }

        private static string ResolveSortKey(string itemId)
        {
            BuildingDataCatalog.EnsureLoaded();
            if (BuildingDataCatalog.TryGetBuilding(itemId, out _))
            {
                return BuildingDataCatalog.GetBuildingDisplayName(itemId);
            }

            ItemDatabase.EnsureLoaded();
            if (ItemDatabase.TryGetItem(itemId, out ItemDbEntry e) && e != null && !string.IsNullOrWhiteSpace(e.nameEn))
            {
                return e.nameEn.Trim();
            }

            return itemId;
        }
    }
}
