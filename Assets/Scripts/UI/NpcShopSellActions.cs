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

            if (MarketPriceRules.IsSellBlockedByZeroCap(id))
            {
                UIManager.Instance?.ShowPrompt(SellResultMessageRules.FormatZeroValue(ItemDatabase.GetItemDisplayName(id))); // V9 Q18
                return false;
            }

            if (TrySellViaMarketOrInventory(id, unit, out int goldPaid))
            {
                NotifySellResult(true, id, goldPaid); // V9 K3: show the gold actually paid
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
        /// <summary>Owner name of the replay guard for the NPC-shop fallback path (no MarketSystem in scene).</summary>
        public const string FallbackReplayOwner = "NpcShopSell";

        private static bool TrySellViaMarketOrInventory(string itemId, int unitPrice, out int goldPaid)
        {
            goldPaid = 0;
            MarketSystem market = UnityEngine.Object.FindFirstObjectByType<MarketSystem>();
            if (market != null)
            {
                // V9 K3: one transaction id per command; double-click reuses it → returns the first result, no second sale.
                TransactionId tx = SellCommandIdCache.GetOrCreate(MarketSystem.ReplayOwner, "npc|" + itemId + "|1|" + unitPrice);
                if (market.SellItem(itemId, 1, unitPrice, tx, MarketSellChannel.NpcShop, out goldPaid, out bool wasRetry)) // K4: 0.95
                {
                    if (!wasRetry)
                    {
                        MerchantExpSaleBridge.OnSaleGoldEarned(goldPaid);
                    }

                    return true;
                }
            }

            return TrySellViaInventoryAndLedger(itemId, unitPrice, out goldPaid);
        }

        private static bool TrySellViaInventoryAndLedger(string itemId, int unitPrice, out int goldPaid)
        {
            goldPaid = 0;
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

            // V9 K3: same quote rules + replay guard as MarketSystem (no market context → factors 1.0).
            long quote = MarketPriceRules.QuoteTotal(unitPrice, 1, MarketDemandState.GetQ(itemId), 1.0, 1.0, 1.0,
                MarketChannelRules.Multiplier(MarketSellChannel.NpcShop), // K4: 0.95
                MarketPriceRules.ResolveShopBuyBackCap(itemId)); // §4.3
            TransactionId tx = SellCommandIdCache.GetOrCreate(FallbackReplayOwner, itemId + "|1|" + unitPrice);
            bool ok = GuardedSaleRules.TryCommit(
                FallbackReplayOwner,
                tx,
                SellCommandIdCache.CurrentDayIndex(),
                quote,
                () => inv.RemoveItem(itemId, 1),
                led,
                "NpcShopSell",
                itemId,
                1,
                out goldPaid,
                out bool wasRetry);
            if (ok && !wasRetry)
            {
                MerchantExpSaleBridge.OnSaleGoldEarned(goldPaid);
            }

            return ok;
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
                ui.ShowGlobalStatus(SellResultMessageRules.FormatSold(label, 1, unitPrice));
            }
            else
            {
                ui.ShowPrompt(SellResultMessageRules.FormatFailed(label, 1));
            }
        }
    }
}
