using System.Collections.Generic;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.House;
using FantasyMerchant.Inventory;
using FantasyMerchant.Player;
using FantasyMerchant.Sea;
using FantasyMerchant.Sounds;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.UI;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.Pearlmere
{
    /// <summary>What changes hands in Pearlmere: harvest for gold, gold for furniture, noodles and bread. It uses the game's own bag, purse and furniture store.</summary>
    public static class PearlMarket
    {
        private const string Owner = "PearlMarket", Harvest = "crop_harvest";

        public static readonly (string Id, int Price)[] Furniture = { ("MER_01", 480), ("MER_02", 360), ("MER_03", 240) };
        public const string Bell = "MER_04", Shell = "MER_05";

        public static LedgerSystem Purse => LedgerSystem.Instance ? LedgerSystem.Instance : Object.FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include);
        private static string Hero => NpcShopHeroBagSellBridge.ResolveActiveHeroId();

        public static int Count(string id) => HeroInventorySystem.Instance ? HeroInventorySystem.Instance.CountItem(Hero, id) : 0;

        /// <summary>What grew in the sun and lies in the active hero's bag, dearest first.</summary>
        public static List<(string Id, int Count, int Price)> InBag()
        {
            var found = new List<(string Id, int Count, int Price)>();
            if (!HeroInventorySystem.Instance) return found;
            foreach (var slot in HeroInventorySystem.Instance.GetBagReadOnly(Hero))
            {
                if (slot.quantity <= 0 || found.Exists(one => one.Id == slot.itemId)) continue;
                if (!ItemDatabase.TryGetItem(slot.itemId, out var item) || item.category != Harvest) continue;
                if (ItemDatabase.GetSuggestedSellPrice(slot.itemId) is > 0 and var price) found.Add((slot.itemId, Count(slot.itemId), PearlRules.Pays(price)));
            }
            found.Sort((a, b) => b.Price.CompareTo(a.Price));
            return found;
        }

        public static bool TrySell(string id)
        {
            var log = SeaSaveBridge.Now.Pearl;
            int day = SeaSaveBridge.Day, power = SeaNow.Power;
            var bag = HeroInventorySystem.Instance;
            var ledger = Purse;
            if (!bag || !ledger || Count(id) < 1 || !ItemDatabase.TryGetItem(id, out var item) || item.category != Harvest) return false;
            int price = PearlRules.Pays(ItemDatabase.GetSuggestedSellPrice(id));
            if (!log.Buys(id, price, day, power)) return false;
            string hero = Hero;
            var command = SellCommandIdCache.GetOrCreate(Owner, hero + "|" + id + "|1|" + price);
            bool sold = GuardedSaleRules.TryCommit(Owner, command, SellCommandIdCache.CurrentDayIndex(), price, () => bag.TryRemoveItem(hero, id, 1), ledger, NpcShopHeroBagSellBridge.ReplayOwner, id, 1, out int gold, out bool again);
            if (!sold || again) return sold;
            log.Sell(id, price, day);
            MerchantExpSaleBridge.OnSaleGoldEarned(gold);
            HeroInventorySaveBridge.CaptureAndSave();
            SoundHost.Noise("coins_in", .6f);
            return true;
        }

        public static bool TryBuy(string id, int price)
        {
            var home = HouseDecorationSystem.Instance;
            var ledger = Purse;
            if (!home || !ledger || ledger.Gold < price || !home.TryGetDefinition(id, out _) || !ledger.TryRecordExpense("Pearlmere", price)) return false;
            home.AddToVirtualInventory(id, 1);
            SoundHost.Noise("coins_out", .6f);
            return true;
        }

        /// <summary>A present goes straight to the house.</summary>
        public static bool Give(string id)
        {
            var home = HouseDecorationSystem.Instance;
            if (!home || !home.TryGetDefinition(id, out _)) return false;
            home.AddToVirtualInventory(id, 1);
            return true;
        }

        /// <summary>One bowl for each visit; rain above makes it a fuller one.</summary>
        public static bool TryEat(PearlLog log, int day)
        {
            var ledger = Purse;
            var hero = PlayerStats.Instance;
            if (!hero || !ledger || log.noodleDay == day || ledger.Gold < PearlRules.NoodlePrice || !ledger.TryRecordExpense("Kelp Noodles", PearlRules.NoodlePrice)) return false;
            log.noodleDay = day;
            hero.RestoreStamina(PearlRules.Noodles(SeaNow.Sky));
            SoundHost.Noise("eat", .7f);
            return true;
        }

        /// <summary>After the story there is bread again on Baker's Row: one loaf with every tide, and it costs nothing.</summary>
        public static bool TryLoaf(PearlLog log, int day)
        {
            var hero = PlayerStats.Instance;
            if (!hero || !log.Told || log.loafDay == day) return false;
            log.loafDay = day;
            hero.RestoreStamina(PearlRules.LoafStamina);
            SoundHost.Noise("crust", .9f);
            return true;
        }

        /// <summary>Takes the pieces of a Breath Pearl out of the bag: the oyster first, for it does it alone.</summary>
        public static bool TakePearl()
        {
            var bag = HeroInventorySystem.Instance;
            if (!bag) return false;
            string hero = Hero;
            bool parts = System.Array.TrueForAll(PearlRules.BreathPearl, part => Count(part.Id) >= part.Count);
            if (parts)
            {
                foreach (var (id, count) in PearlRules.BreathPearl) bag.TryRemoveItem(hero, id, count);
            }
            else if (Count(PearlRules.Oyster) < 1 || !bag.TryRemoveItem(hero, PearlRules.Oyster, 1)) return false;
            HeroInventorySaveBridge.CaptureAndSave();
            return true;
        }

        public static bool TakeFare()
        {
            var bag = HeroInventorySystem.Instance;
            if (!bag || Count(PearlRules.Shell) < PearlRules.Fare || !bag.TryRemoveItem(Hero, PearlRules.Shell, PearlRules.Fare)) return false;
            HeroInventorySaveBridge.CaptureAndSave();
            return true;
        }
    }

    /// <summary>Ottoline's counter: left what she buys, right what she sells.</summary>
    public sealed class PearlShop : PearlPanel
    {
        private const int Rows = 6;
        private int page;

        public static void Browse() => Open<PearlShop>().Draw();

        private void Draw()
        {
            var log = SeaSaveBridge.Now.Pearl;
            int day = SeaSaveBridge.Day, power = SeaNow.Power, left = log.Left(day, power);
            Window(PearlWords.Shop, 1360f, 740f);
            Picture(Card, PearlArt.Get("mer_ottoline"), 40f, 10f, 130f, 120f, 2);
            Put(left > 0 ? string.Format(PearlWords.Purse, left) : PearlWords.Empty, 180f, 80f, 1000f, 36f, 24, InkGold, TextAnchor.MiddleCenter);
            Put(PearlWords.Buys, 60f, 126f, 600f, 40f, HeadText, Ink);
            var bag = PearlMarket.InBag();
            if (bag.Count == 0) Put(PearlWords.NothingGrown, 60f, 190f, 640f, 60f, 24, InkSoft);
            int pages = Mathf.Max(1, (bag.Count + Rows - 1) / Rows);
            page = Mathf.Clamp(page, 0, pages - 1);
            for (int i = 0; i < Rows && page * Rows + i < bag.Count; i++)
            {
                var (id, count, price) = bag[page * Rows + i];
                float y = 176f + i * 74f;
                var row = Frame(Card, id, Skin.Card);
                At(row, 60f, y, 700f, 68f);
                At(Icon(row.transform, "Icon", WorldArt.Get("i_" + id)), 12f, 8f, 52f, 52f);
                At(Label(row.transform, "Name", ItemDatabase.GetItemDisplayName(id) + "  ×" + count, 24, Ink), 76f, 8f, 270f, 50f);
                At(Label(row.transform, "Price", price + " G", 24, InkGold, TextAnchor.MiddleRight), 340f, 8f, 90f, 50f);
                At(Label(row.transform, "Sold", string.Format(PearlWords.OfTen, log.Sold(id, day)), SmallText, InkSoft, TextAnchor.MiddleRight), 436f, 8f, 100f, 50f);
                var sell = Press(row.transform, "Sell", PearlWords.Sell, Skin.Green, 22);
                At(sell, 550f, 8f, 138f, 52f);
                sell.interactable = log.Buys(id, price, day, power);
                sell.onClick.AddListener(() =>
                {
                    PearlMarket.TrySell(id);
                    Draw();
                });
            }
            if (pages > 1) Button((page + 1) + " / " + pages, 300f, 640f, 220f, 56f, Skin.Wood, () => { page = (page + 1) % pages; Draw(); });
            Put(PearlWords.Sells, 800f, 126f, 300f, 40f, HeadText, Ink);
            Put(PearlWords.ForHouse, 1080f, 130f, 220f, 36f, SmallText, InkSoft, TextAnchor.MiddleRight);
            var home = HouseDecorationSystem.Instance;
            var purse = PearlMarket.Purse;
            for (int i = 0; i < PearlMarket.Furniture.Length; i++)
            {
                var (id, price) = PearlMarket.Furniture[i];
                var row = Frame(Card, id, Skin.Card);
                At(row, 800f, 176f + i * 148f, 500f, 138f);
                Picture(row.transform, WorldArt.Get("furn_" + id), 14f, 8f, 130f, 122f);
                string name = home && home.TryGetDefinition(id, out var known) ? known.nameEn : id;
                At(Label(row.transform, "Name", name, 26, Ink), 160f, 16f, 320f, 40f);
                At(Label(row.transform, "Price", price + " G", 24, InkGold), 160f, 70f, 120f, 46f);
                var buy = Press(row.transform, "Buy", PearlWords.Buy, Skin.Green, 24);
                At(buy, 300f, 66f, 180f, 56f);
                buy.interactable = home && purse && purse.Gold >= price;
                buy.onClick.AddListener(() =>
                {
                    if (PearlMarket.TryBuy(id, price)) UIManager.Instance?.ShowGlobalStatus(PearlWords.ToHouse);
                    Draw();
                });
            }
            Button(PearlWords.Back, 960f, 640f, 220f, 56f, Skin.Wood, Shut);
        }
    }
}
