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
                if (Price(slot.itemId) is > 0 and var price) found.Add((slot.itemId, Count(slot.itemId), price));
            }
            found.Sort((a, b) => b.Price.CompareTo(a.Price));
            return found;
        }

        /// <summary>What she pays for one of them.</summary>
        public static int Price(string id) => City.CityRepute.Pays(PearlRules.Pays(ItemDatabase.GetSuggestedSellPrice(id)));

        /// <summary>How many of those in the bag she takes now.</summary>
        public static int Takes(string id, int price) => Mathf.Min(Count(id), SeaSaveBridge.Now.Pearl.Takes(id, price, SeaSaveBridge.Day, SeaNow.Power));

        public static bool TrySell(string id, int amount = 1)
        {
            var bag = HeroInventorySystem.Instance;
            var ledger = Purse;
            if (!bag || !ledger || !ItemDatabase.TryGetItem(id, out var item) || item.category != Harvest) return false;
            int price = Price(id);
            if (amount < 1 || amount > Takes(id, price)) return false;
            string hero = Hero;
            var command = SellCommandIdCache.GetOrCreate(Owner, hero + "|" + id + "|" + amount + "|" + price);
            bool sold = GuardedSaleRules.TryCommit(Owner, command, SellCommandIdCache.CurrentDayIndex(), (long)price * amount, () => bag.TryRemoveItem(hero, id, amount), ledger, NpcShopHeroBagSellBridge.ReplayOwner, id, amount, out int gold, out bool again);
            if (!sold || again) return sold;
            for (int i = 0; i < amount; i++) SeaSaveBridge.Now.Pearl.Sell(id, price, SeaSaveBridge.Day);
            MerchantExpSaleBridge.OnSaleGoldEarned(gold);
            HeroInventorySaveBridge.CaptureAndSave();
            SoundHost.Noise("coins_in", .6f);
            return true;
        }

        /// <summary>What her furniture costs the hero at the counter: the Merchant and the rings pay less, as in the city.</summary>
        public static int Asks(int price) => HeroStatsAndRingsRules.ApplyShopDiscount(price);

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

        /// <summary>It lies in the house or stands there.</summary>
        public static bool Owns(string id)
        {
            var home = HouseDecorationSystem.Instance;
            if (!home) return false;
            if (home.GetVirtualCount(id) > 0) return true;
            foreach (var one in home.GetPlacedItems()) if (one != null && one.itemId == id) return true;
            return false;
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

        /// <summary>The oyster with the crown goes to the Queen, once.</summary>
        public static bool TryGiveKing(PearlLog log)
        {
            var bag = HeroInventorySystem.Instance;
            if (log.king || !bag || Count(PearlRules.Oyster) < 1 || !bag.TryRemoveItem(Hero, PearlRules.Oyster, 1)) return false;
            log.king = true;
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

    /// <summary>
    /// Ottoline's counter. She sits over it with her purse, so one sees what she still can pay; on the left goes what the hero brought, one or all of a
    /// kind, with a pearl for each of the ten she takes in a week; on the right stands what she has for a house.
    /// </summary>
    public sealed class PearlShop : PearlPanel
    {
        private const int Rows = 5;
        private readonly List<string> kinds = new();
        private int page;

        public static void Browse() => Open<PearlShop>().Draw();

        private void Draw()
        {
            Window(PearlWords.Shop, 1376f, 800f);
            var log = SeaSaveBridge.Now.Pearl;
            int day = SeaSaveBridge.Day, most = PearlRules.Purse(SeaNow.Power), left = log.Left(day, SeaNow.Power);
            Counter(day, left, most);
            Harvest(log, day);
            Put(City.CityRepute.News("\n"), 118f, 684f, 208f, 72f, BodyText, PearlSkin.Ink);          // what she has heard of the city, beside the pages
            for (int i = 0; i < 9; i++) PearlSkin.Piece(Card, "string", 834f, 226f + i * 48f);
            PearlSkin.Piece(Card, "drop", 824f, 658f);
            House();
            Button(PearlWords.Back, 1100f, 690f, 220f, 60f, "shell", Shut);
        }

        private void Counter(int day, int left, int most)
        {
            PearlSkin.Piece(Card, "shelf", 48f, 46f);
            PearlSkin.Piece(Card, "medal", 62f, 46f);
            Picture(Card, PearlArt.Get("mer_ottoline"), 76f, 60f, 140f, 140f, 2);
            At(PearlSkin.Frame(Card, "Say", "say"), 262f, 64f, 510f, 130f);
            PearlSkin.Piece(Card, "tail", 232f, 150f);
            // Her purse counts as empty when it does not even pay for the cheapest of what the hero brought.
            var brought = PearlMarket.InBag();
            bool empty = left <= 0 || brought.Count > 0 && brought[^1].Price > left;
            Put(empty ? string.Format(PearlWords.Empty, PearlRules.Refilled(day)) : PearlWords.Offer, 288f, 70f, 460f, 118f, HeadText, PearlSkin.Ink);
            var purse = PearlSkin.Frame(Card, "Purse", "deep");
            At(purse, 988f, 58f, 332f, 144f);
            PearlSkin.Piece(purse.transform, "purse", 20f, 34f);
            At(Label(purse.transform, "Whose", PearlWords.HerPurse, BodyText, PearlSkin.Gold), 120f, 16f, 192f, 26f);
            At(Label(purse.transform, "Gold", $"{left:N0} / {most:N0} G", HeadText, PearlSkin.Cream), 120f, 42f, 200f, 38f);
            var groove = PearlSkin.Frame(purse.transform, "Bar", "groove");
            At(groove, 120f, 88f, 192f, 36f);
            float full = Mathf.Round(176f * left / Mathf.Max(1, most) * .5f) * 2f;
            if (left > 0) At(PearlSkin.Frame(groove.transform, "Left", "fill"), 8f, 8f, Mathf.Max(20f, full), 20f);
        }

        private void Harvest(PearlLog log, int day)
        {
            Band(PearlWords.SellHead, 60f, 222f, 760f, "head_sea");
            // Whatever is sold out keeps its row while the window is open: a second click must not meet the next harvest.
            foreach (var one in PearlMarket.InBag()) if (!kinds.Contains(one.Id)) kinds.Add(one.Id);
            if (kinds.Count == 0)
            {
                Nothing();
                return;
            }
            Put(PearlWords.Pays, 320f, 280f, 130f, 26f, SmallText, PearlSkin.Soft, TextAnchor.MiddleCenter);
            Put(PearlWords.TakenWeek, 426f, 280f, 164f, 26f, SmallText, PearlSkin.Soft, TextAnchor.MiddleCenter);
            int pages = (kinds.Count + Rows - 1) / Rows;
            page = Mathf.Clamp(page, 0, pages - 1);
            for (int i = 0; i < Rows && page * Rows + i < kinds.Count; i++)
            {
                string id = kinds[page * Rows + i];
                int count = PearlMarket.Count(id), price = PearlMarket.Price(id), sold = log.Sold(id, day), takes = PearlMarket.Takes(id, price);
                var row = PearlSkin.Frame(Card, id, takes > 0 ? "card" : "card_off");
                At(row, 60f, 308f + i * 76f, 760f, 70f);
                PearlSkin.Piece(row.transform, "bubble", 6f, 3f);
                Picture(row.transform, WorldArt.Get("i_" + id), 14f, 11f, 48f, 48f, 2);
                At(Label(row.transform, "Name", ItemDatabase.GetItemDisplayName(id), HeadText, takes > 0 ? PearlSkin.Ink : PearlSkin.Soft), 80f, 4f, 196f, 36f);
                At(Label(row.transform, "Have", string.Format(PearlWords.Have, count), SmallText, PearlSkin.Soft), 80f, 40f, 196f, 24f);
                Coins(row.transform, price, 278f, 14f, PearlSkin.Price);
                for (int k = 0; k < PearlRules.MostOfAKind; k++) PearlSkin.Piece(row.transform, k < sold ? "full" : "free", 396f + k % 5 * 20f, 15f + k / 5 * 20f);
                Give(row.transform, "Sell", PearlWords.Sell, 508f, 116f, id, takes > 0 ? 1 : 0);
                // All of them, or as many as she takes: then the button says how many that is.
                bool some = takes > 1 && takes < count;
                Give(row.transform, "SellAll", some ? string.Format(PearlWords.SellSome, takes) : PearlWords.SellAll, 630f, 124f, id, some || takes == count ? takes : 0);
            }
            if (pages > 1) Button((page + 1) + " / " + pages, 330f, 690f, 220f, 60f, "shell", () => { page = (page + 1) % pages; Draw(); });
        }

        private void Give(Transform row, string name, string words, float x, float w, string id, int amount)
        {
            var button = PearlSkin.Press(row, name, words, "sea", HeadText, amount > 0);
            At(button, x, 6f, w, 58f);
            button.onClick.AddListener(() =>
            {
                PearlMarket.TrySell(id, amount);
                Draw();
            });
        }

        // An empty bag: what she would like to see in it.
        private void Nothing()
        {
            string[] wanted = { "Tomato", "Grape", "Apple", "StarMelon", "MagicFruit" };
            for (int i = 0; i < wanted.Length; i++)
            {
                float x = 260f + i * 74f, y = 372f + (i % 2) * 22f;
                PearlSkin.Piece(Card, "bubble", x, y);
                Picture(Card, WorldArt.Get("i_" + wanted[i]), x + 8f, y + 8f, 48f, 48f, 2);
            }
            Put(PearlWords.NothingGrown, 80f, 476f, 720f, 44f, HeadText, PearlSkin.Ink, TextAnchor.MiddleCenter);
            Put(PearlWords.Bring, 120f, 524f, 640f, 56f, BodyText, PearlSkin.Soft, TextAnchor.UpperCenter);
        }

        private void House()
        {
            Band(PearlWords.ForHouse, 872f, 222f, 448f, "head_coral");
            var home = HouseDecorationSystem.Instance;
            var purse = PearlMarket.Purse;
            for (int i = 0; i < PearlMarket.Furniture.Length; i++)
            {
                string id = PearlMarket.Furniture[i].Id;
                int price = PearlMarket.Asks(PearlMarket.Furniture[i].Price);
                bool may = home && purse && purse.Gold >= price;
                var row = PearlSkin.Frame(Card, id, "card");
                At(row, 872f, 286f + i * 134f, 448f, 128f);
                PearlSkin.Piece(row.transform, "niche", 4f, 2f);
                if (WorldArt.Get("furn_" + id) is { } art) At(Icon(row.transform, "Picture", art), 76f - art.rect.width, 110f - art.rect.height * 2f, art.rect.width * 2f, art.rect.height * 2f);
                At(Label(row.transform, "Name", home && home.TryGetDefinition(id, out var known) ? known.nameEn : id, HeadText, PearlSkin.Ink), 164f, 6f, 276f, 38f);
                if (!may) At(Label(row.transform, "Short", PearlWords.NoGold, SmallText, PearlSkin.Red), 164f, 42f, 276f, 24f);
                Coins(row.transform, price, 164f, 70f, may ? PearlSkin.Price : PearlSkin.Red);
                var buy = PearlSkin.Press(row.transform, "Buy", PearlWords.Buy, "coral", HeadText, may);
                At(buy, 298f, 62f, 142f, 60f);
                buy.onClick.AddListener(() =>
                {
                    if (PearlMarket.TryBuy(id, price)) UIManager.Instance?.ShowGlobalStatus(PearlWords.ToHouse);
                    Draw();
                });
            }
            Put(PearlWords.YourGold, 876f, 688f, 214f, 26f, SmallText, PearlSkin.Soft);
            if (purse) Coins(Card, purse.Gold, 876f, 712f, PearlSkin.Price);
        }

        private static void Coins(Transform on, int gold, float x, float y, Color color)
        {
            At(Icon(on, "Coin", PixelUi.Picture("coin")), x, y + 7f, 28f, 28f);
            At(Label(on, "Price", $"{gold:N0} G", HeadText, color), x + 34f, y, 130f, 42f);
        }
    }
}
