using System;
using FantasyMerchant.City;
using FantasyMerchant.Economy;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// Sell-from-bag at NPC shop overlay: building tokens via <see cref="BuildingSystem.TrySellFromInventory"/>,
    /// other stacks via <see cref="MarketSystem.SellItem"/> (UIManager bind is optional fallback).
    /// </summary>
    public static class NpcShopSellActions
    {
        /// <summary>Item is in this merchant's buy catalog (<see cref="ItemDbEntry.npcShopId"/> + <see cref="ItemDbEntry.npcBuyPrice"/>).</summary>
        public static bool MatchesMerchantCatalog(ItemDbEntry entry, NpcMerchantShopKind merchantKind)
        {
            if (entry == null)
            {
                return false;
            }

            // Dungeon haul sells to any merchant on the lane. Materials carry no npcBuyPrice or shopId,
            // so they could never pass the catalogue check below and had nowhere to be sold at all.
            if (CommerceZoneUniversalSellRules.IsUniversallySellable(entry.category, entry.sellPrice))
            {
                return true;
            }

            if (entry.npcBuyPrice <= 0 || string.IsNullOrWhiteSpace(entry.npcShopId))
            {
                return false;
            }

            if (!ItemDatabase.TryResolveNpcMerchantShopTag(merchantKind, out string tag))
            {
                return false;
            }

            return string.Equals(entry.npcShopId.Trim(), tag, StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsSellEligible(string itemId, NpcMerchantShopKind merchantKind)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            string id = itemId.Trim();
            InventorySystem inv = InventorySystem.Instance;
            if (inv == null || inv.GetCount(id) < 1)
            {
                return false;
            }

            BuildingDataCatalog.EnsureLoaded();
            if (merchantKind == NpcMerchantShopKind.BuildingShop
                && BuildingDataCatalog.TryGetBuilding(id, out _))
            {
                return true;
            }

            ItemDatabase.EnsureLoaded();
            if (!ItemDatabase.TryGetItem(id, out ItemDbEntry e) || e == null)
            {
                return false;
            }

            if (e.sellPrice > 0 && MatchesMerchantCatalog(e, merchantKind))
            {
                return true;
            }

            return MatchesMerchantCatalog(e, merchantKind);
        }

        public static int GetDisplaySellUnitPrice(string itemId, NpcMerchantShopKind merchantKind)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return 0;
            }

            string id = itemId.Trim();
            BuildingDataCatalog.EnsureLoaded();
            if (merchantKind == NpcMerchantShopKind.BuildingShop
                && BuildingDataCatalog.TryGetBuilding(id, out BuildingEntryJson b) && b != null)
            {
                return Mathf.Max(0, b.sellBackPrice);
            }

            ItemDatabase.EnsureLoaded();
            if (!ItemDatabase.TryGetItem(id, out ItemDbEntry e) || e == null)
            {
                return 0;
            }

            if (e.sellPrice > 0)
            {
                return e.sellPrice;
            }

            return MatchesMerchantCatalog(e, merchantKind) ? Mathf.Max(0, e.npcBuyPrice) : 0;
        }

        public static bool TrySellOneFromBag(string itemId, NpcMerchantShopKind merchantKind)
        {
            if (!IsSellEligible(itemId, merchantKind))
            {
                return false;
            }

            string id = itemId.Trim();
            BuildingDataCatalog.EnsureLoaded();
            if (merchantKind == NpcMerchantShopKind.BuildingShop
                && BuildingDataCatalog.TryGetBuilding(id, out _))
            {
                BuildingSystem bs = BuildingSystem.Instance;
                if (bs == null)
                {
                    bs = UnityEngine.Object.FindFirstObjectByType<BuildingSystem>();
                }

                return bs != null && bs.TrySellFromInventory(id, 1);
            }

            int unit = GetDisplaySellUnitPrice(id, merchantKind);
            if (unit <= 0)
            {
                return false;
            }

            if (TrySellViaMarketOrInventory(id, unit))
            {
                NotifySellResult(true, id, unit);
                return true;
            }

            UIManager ui = UIManager.Instance;
            if (ui != null && ui.TrySellInventoryItem(id, 1, unit))
            {
                return true;
            }

            NotifySellResult(false, id, unit);
            return false;
        }

        /// <summary>MarketSystem may exist without <see cref="MarketSystem.Initialize"/> refs in shop scenes — fall back to live singletons.</summary>
        private static bool TrySellViaMarketOrInventory(string itemId, int unitPrice)
        {
            MarketSystem market = UnityEngine.Object.FindFirstObjectByType<MarketSystem>();
            if (market != null && market.SellItem(itemId, 1, unitPrice))
            {
                MerchantExpSaleBridge.OnSaleGoldEarned(unitPrice);
                return true;
            }

            return TrySellViaInventoryAndLedger(itemId, unitPrice);
        }

        private static bool TrySellViaInventoryAndLedger(string itemId, int unitPrice)
        {
            InventorySystem inv = InventorySystem.Instance;
            LedgerSystem led = LedgerSystem.Instance;
            if (led == null)
            {
                led = UnityEngine.Object.FindFirstObjectByType<LedgerSystem>();
            }

            if (inv == null || led == null || unitPrice < 0)
            {
                return false;
            }

            if (!inv.RemoveItem(itemId, 1))
            {
                return false;
            }

            led.RecordIncome("NpcShopSell", unitPrice);
            MerchantExpSaleBridge.OnSaleGoldEarned(unitPrice);
            return true;
        }

        private static void NotifySellResult(bool ok, string itemId, int unitPrice)
        {
            ItemDatabase.EnsureLoaded();
            string label = ItemDatabase.GetItemDisplayName(itemId);
            UIManager ui = UIManager.Instance;
            if (ui == null)
            {
                return;
            }

            if (ok)
            {
                ui.ShowGlobalStatus($"Sold {label} x1 for {unitPrice} each");
            }
            else
            {
                ui.ShowPrompt($"Sell failed: {label} x1");
            }
        }
    }
}
