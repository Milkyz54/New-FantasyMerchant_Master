using System.Collections.Generic;
using FantasyMerchant.Economy;
using FantasyMerchant.Fishing;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Sea
{
    /// <summary>
    /// Noland is the only one who buys what lives far out, and only as long as his purse lasts: it is filled on days on which the boat comes, and
    /// better the more electricity the town has. He also takes ribbon kelp and litter for bait.
    /// </summary>
    public static class SeaMarket
    {
        public const int KelpForSilver = 3, LitterForBait = 10;
        private const string Owner = "SeaMarket";

        public static int Budget(int power) => 450 + 150 * Mathf.Clamp(power, 0, 3);

        /// <summary>What is left in his purse on this day.</summary>
        public static int Left(SeaLog log, int day, int power) => !log.Comes(day) ? 0 : Mathf.Max(0, Budget(power) - (log.Fish.soldDay == day ? log.Fish.sold : 0));

        /// <summary>He pays as long as he can. One fish dearer than the whole purse may always be the first of the day, and then the purse is empty.</summary>
        public static bool CanPay(SeaLog log, int day, int power, int price)
        {
            int left = Left(log, day, power), budget = Budget(power);
            return price > 0 && (price <= left || left == budget && price > budget);
        }

        public static void Paid(SeaLog log, int day, int power, int price)
        {
            int budget = Budget(power), before = budget - Left(log, day, power);
            log.Fish.soldDay = day;
            log.Fish.sold = Mathf.Min(budget, before + price);
        }

        /// <summary>What he would take out of the active hero's bag, dearest first.</summary>
        public static List<(SeaFish fish, int count)> InBag()
        {
            var found = new List<(SeaFish, int)>();
            foreach (var fish in SeaFish.All) if (Count(fish.Id) is > 0 and var n) found.Add((fish, n));
            found.Sort((a, b) => b.Item1.Price.CompareTo(a.Item1.Price));
            return found;
        }

        public static int Litter()
        {
            int n = 0;
            foreach (var one in SeaFish.Litter) n += Count(one.Id);
            return n;
        }

        /// <summary>The line above the fish: how much he has left, or why he has nothing.</summary>
        public static string PurseLine()
        {
            var log = SeaSaveBridge.Now;
            int left = Left(log, SeaSaveBridge.Day, SeaNow.Power);
            return left > 0 ? string.Format(SeaWords.PurseLeft, left) : SeaWords.PurseEmpty;
        }

        /// <summary>And what he has to say to what lies in the bag.</summary>
        public static string Remark()
        {
            if (Count("sea_receipt") > 0) return SeaWords.NolandWriting;
            if (Count("sea_boot") > 0) return SeaWords.NolandBoot;
            if (SeaMakings.Ready().Count > 0) return SeaWords.NolandIdea;
            return Litter() > 0 || SeaSaveBridge.Day % 3 == 0 ? SeaWords.NolandBoots : SeaWords.NolandSea;
        }

        /// <summary>What he pays for the next one of these now, and the line under its name: Tully's news makes one kind dearer for a while.</summary>
        public static (int price, string detail) Offer(SeaFish fish, int count)
        {
            var log = SeaSaveBridge.Now;
            int day = SeaSaveBridge.Day;
            return (SeaNews.Price(fish, log, day), SeaNews.Dear(fish, log, day) ? string.Format(SeaWords.TullyPrice, count, SeaNews.Left(log, day)) : $"each · {count} in the bag");
        }

        public static bool TrySell(string id)
        {
            var fish = SeaFish.Of(id);
            var log = SeaSaveBridge.Now;
            int day = SeaSaveBridge.Day, power = SeaNow.Power;
            var bag = HeroInventorySystem.Instance;
            var ledger = LedgerSystem.Instance ? LedgerSystem.Instance : Object.FindFirstObjectByType<LedgerSystem>();
            if (fish == null || fish.Price <= 0 || !bag || !ledger || Count(fish.Id) < 1) return false;
            bool dear = SeaNews.Dear(fish, log, day);
            int price = SeaNews.Price(fish, log, day);
            if (!CanPay(log, day, power, price))
            {
                UIManager.Instance?.ShowPrompt(SeaWords.PurseEmpty);
                return false;
            }
            string hero = NpcShopHeroBagSellBridge.ResolveActiveHeroId();
            var command = SellCommandIdCache.GetOrCreate(Owner, hero + "|" + fish.Id + "|1|" + price);
            // The same guarded sale, and the same name in the ledger, as everything else that is sold over a counter.
            bool sold = GuardedSaleRules.TryCommit(Owner, command, SellCommandIdCache.CurrentDayIndex(), price, () => bag.TryRemoveItem(hero, fish.Id, 1), ledger,
                NpcShopHeroBagSellBridge.ReplayOwner, fish.Id, 1, out int gold, out bool again);
            if (!sold || again) return sold;
            Paid(log, day, power, gold);
            if (dear) SeaNews.Sold(log, day);
            MerchantExpSaleBridge.OnSaleGoldEarned(gold);
            HeroInventorySaveBridge.CaptureAndSave();
            UIManager.Instance?.ShowGlobalStatus(SellResultMessageRules.FormatSold(ItemDatabase.GetItemDisplayName(fish.Id), 1, gold));
            return true;
        }

        /// <summary>Three ribbons of kelp make a silver bait.</summary>
        public static bool TradeKelp() => Trade(FishingBaitUseBridge.SilverBaitId, KelpForSilver, SeaFish.All[0]);

        /// <summary>Ten pieces of litter make a plain one. He keeps the boots.</summary>
        public static bool TradeLitter() => Trade(FishingBaitUseBridge.BasicBaitId, LitterForBait, SeaFish.Litter);

        private static bool Trade(string bait, int pieces, params SeaFish[] from)
        {
            var bag = HeroInventorySystem.Instance;
            string hero = NpcShopHeroBagSellBridge.ResolveActiveHeroId();
            int have = 0;
            foreach (var one in from) have += Count(one.Id);
            if (!bag || have < pieces) return false;
            // Taken first, so that there is room; given back if there is none after all.
            var taken = new List<(string id, int count)>();
            foreach (var one in from)
            {
                int n = Mathf.Min(pieces, Count(one.Id));
                if (n <= 0 || !bag.TryRemoveItem(hero, one.Id, n)) continue;
                taken.Add((one.Id, n));
                pieces -= n;
            }
            if (pieces > 0 || !bag.TryAddItem(hero, bait, 1))
            {
                foreach (var (id, count) in taken) bag.TryAddItem(hero, id, count);
                if (pieces <= 0) ErrorToastBridge.ShowBagFull();
                return false;
            }
            HeroInventorySaveBridge.CaptureAndSave();
            UIManager.Instance?.ShowGlobalStatus(string.Format(SeaWords.Traded, ItemDatabase.GetItemDisplayName(bait)));
            return true;
        }

        /// <summary>How many of these the active hero carries.</summary>
        internal static int Count(string id) => HeroInventorySystem.Instance ? HeroInventorySystem.Instance.CountItem(NpcShopHeroBagSellBridge.ResolveActiveHeroId(), id) : 0;
    }
}
