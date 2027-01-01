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

        /// <summary>
        /// V9 round 6 A1 — gold paid for ONE piece right now: the exact quote the sale commits (NpcShop channel 0.95,
        /// per-piece demand Q, §4.3 buy-back cap). Buildings keep their fixed sell-back price. Used by the sell list so
        /// the price shown before selling equals the gold paid.
        /// </summary>
        public static long QuoteSellOne(string itemId, int basePrice)
        {
            if (string.IsNullOrWhiteSpace(itemId) || basePrice <= 0)
            {
                return 0;
            }

            string id = itemId.Trim();
            BuildingDataCatalog.EnsureLoaded();
            if (BuildingDataCatalog.TryGetBuilding(id, out _))
            {
                return basePrice;
            }

            MarketSystem market = UnityEngine.Object.FindFirstObjectByType<MarketSystem>();
            return market != null
                ? market.QuoteSellTotal(id, 1, basePrice, MarketSellChannel.NpcShop) // K4: 0.95
                : MarketPriceRules.QuoteTotal(basePrice, 1, MarketDemandState.GetQ(id), SeasonalPriceRules.SaleFactor(id, null, PriceVolatilitySystem.Active), 1.0, 1.0,
                    MarketChannelRules.Multiplier(MarketSellChannel.NpcShop),
                    MarketPriceRules.ResolveShopBuyBackCap(id)); // §4.3
        }

        /// <summary>V9 round 6 A1 — price shown in the sell list (= <see cref="QuoteSellOne"/> of the base price).</summary>
        public static int GetQuotedSellUnitPrice(string itemId)
        {
            long q = QuoteSellOne(itemId, GetDisplaySellUnitPrice(itemId));
            return q > int.MaxValue ? int.MaxValue : (int)System.Math.Max(0L, q);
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

            if (MarketPriceRules.IsSellBlockedByZeroCap(id))
            {
                UIManager.Instance?.ShowPrompt(SellResultMessageRules.FormatZeroValue(ItemDatabase.GetItemDisplayName(id))); // V9 Q18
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

            if (TrySellHeroBagStack(heroId, id, unit, inv, led, out int goldPaid))
            {
                FantasyMerchant.Equipment.EquipmentDurabilityStore.RemoveSoldCopy(id);
                NotifySellResult(true, id, goldPaid); // V9 K3: show the gold actually paid
                return true;
            }

            NotifySellResult(false, id, unit);
            return false;
        }

        /// <summary>V9 Q20 — selling a building back is a Refund (BuildingSellBack): stays in the Ledger, not active income, no EXP.</summary>
        public static string ResolveLedgerSource(string itemId)
        {
            BuildingDataCatalog.EnsureLoaded();
            return !string.IsNullOrWhiteSpace(itemId) && BuildingDataCatalog.TryGetBuilding(itemId.Trim(), out _)
                ? "BuildingSellBack"
                : "NpcShopHeroBagSell";
        }

        /// <summary>Owner name of the replay guard for hero-bag sales.</summary>
        public const string ReplayOwner = "NpcShopHeroBagSell";

        private static bool TrySellHeroBagStack(
            string heroId,
            string itemId,
            int unitPrice,
            HeroInventorySystem inv,
            LedgerSystem led,
            out int goldPaid)
        {
            // V9 K3: same quote as MarketSystem (buildings keep their fixed sell-back price) + replay guard per command.
            BuildingDataCatalog.EnsureLoaded();
            bool isBuilding = BuildingDataCatalog.TryGetBuilding(itemId, out _);
            long quote = QuoteSellOne(itemId, unitPrice);
            TransactionId tx = SellCommandIdCache.GetOrCreate(ReplayOwner, heroId + "|" + itemId + "|1|" + unitPrice);
            bool ok = GuardedSaleRules.TryCommit(
                ReplayOwner,
                tx,
                SellCommandIdCache.CurrentDayIndex(),
                quote,
                () => inv.TryRemoveItem(heroId, itemId, 1),
                led,
                ResolveLedgerSource(itemId), // Q20
                itemId,
                1,
                out goldPaid,
                out bool wasRetry);
            if (ok && !wasRetry)
            {
                if (!isBuilding)
                {
                    MerchantExpSaleBridge.OnSaleGoldEarned(goldPaid); // Q20: no Merchant EXP for a building refund
                }

                HeroInventorySaveBridge.CaptureAndSave();
            }

            return ok;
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
                ui.ShowGlobalStatus(SellResultMessageRules.FormatSold(label, 1, unitPrice));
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
