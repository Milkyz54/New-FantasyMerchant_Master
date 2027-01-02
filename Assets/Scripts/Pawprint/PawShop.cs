using System;
using System.Collections.Generic;
using FantasyMerchant.Economy;
using FantasyMerchant.House;
using FantasyMerchant.Inventory;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.Player;
using FantasyMerchant.Sea;
using FantasyMerchant.Sounds;
using FantasyMerchant.UI;
using UnityEngine;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.Pawprint
{
    /// <summary>
    /// The three counters of the harbor. Kettle sells a bowl of broth and small dried fish, Purl things for the house, and Biscuit weighs fish for tokens that
    /// buy the rest. Nothing from here can be sold again, and no gold is made here.
    /// </summary>
    public sealed class PawShop : PawPanel
    {
        /// <summary>The dried fish is no thing of the bag: it is given at once, and counted by the log.</summary>
        public const string Snack = "SpratSnack", Charm = "PAW_19", Kind = "paw";

        public static readonly (string Id, int Price)[] Loft = { ("PAW_01", 350), ("PAW_02", 280), ("PAW_03", 420), ("PAW_04", 520), ("PAW_05", 680) };
        public static readonly (string Id, int Price)[] Counter = { ("PAW_06", 8), ("PAW_07", 15), ("PAW_08", 24), ("PAW_09", 40) };

        /// <summary>What each of the nine gives at the fifth knot, in the order of <see cref="PawCat"/>.</summary>
        public static readonly string[] Gifts = { "PAW_10", "PAW_11", "PAW_12", "PAW_13", "PAW_14", "PAW_15", "PAW_16", "PAW_17", "PAW_18" };

        /// <summary>Fish for the scale, with their weight in tokens.</summary>
        public static readonly (string Id, int Tokens)[] Fish = { ("CatchFishCommon", 1), ("CatchFishRare", 4), ("CatchFishLegendary", 20) };

        private static PawLog Log => PawHarbor.Log;
        private static PawAir Air => PawHarbor.Live ? PawHarbor.Live.Air : PawRules.Air(PawHarbor.Carbon);
        private string who, says;

        // ---- what can be done ---------------------------------------------------------------------------------------------------------------

        public static bool Has(string id) => (Log.bought & Bit(id)) != 0;

        /// <summary>One bit for each thing that is sold once.</summary>
        private static int Bit(string id)
        {
            for (int i = 0; i < Loft.Length; i++) if (Loft[i].Id == id) return 1 << i;
            for (int i = 0; i < Counter.Length; i++) if (Counter[i].Id == id) return 1 << i + Loft.Length;
            return 0;
        }

        private static bool Spend(int gold)
        {
            var purse = PearlMarket.Purse;
            if (!purse || purse.Gold < gold || !purse.TryRecordExpense("Pawprint Harbor", gold)) return false;
            UI.TrophyBook.Purchase("Pawprint Shop", gold, purse.Gold);
            return true;
        }

        public static bool Buy(string id)
        {
            int at = Array.FindIndex(Loft, one => one.Id == id);
            var home = HouseDecorationSystem.Instance;
            if (at < 0 || Has(id) || !home || !home.TryGetDefinition(id, out _) || !Spend(Loft[at].Price)) return false;
            home.AddToVirtualInventory(id, 1);
            Log.bought |= Bit(id);
            SoundHost.Noise("coins_out", .6f);
            return true;
        }

        public static bool Change(string id)
        {
            int at = Array.FindIndex(Counter, one => one.Id == id);
            if (at < 0 || Has(id) || !PawRules.ExchangeOpen(Air) || Log.tokens < Counter[at].Price || !PearlMarket.Give(id)) return false;
            Log.tokens -= Counter[at].Price;
            Log.bought |= Bit(id);
            SoundHost.Noise("paw_token", .7f);
            return true;
        }

        /// <summary>How much more the scale holds on this visit.</summary>
        public static int Room => Mathf.Max(0, PawRules.Scale(Air) - Log.tokenValueThisVisit);

        public static bool Weigh(string id)
        {
            int at = Array.FindIndex(Fish, one => one.Id == id);
            if (at < 0 || Fish[at].Tokens > Room || !TakeFromBag(id)) return false;
            Log.tokens += Fish[at].Tokens;
            Log.tokenValueThisVisit += Fish[at].Tokens;
            SoundHost.Noise("paw_token", .7f);
            return true;
        }

        public static bool Broth()
        {
            if (Log.brothThisVisit > 0 || !PlayerStats.Instance || !PawRules.KitchenOpen(Air) || !Spend(PawRules.BrothPrice)) return false;
            Log.brothThisVisit++;
            PlayerStats.Instance.RestoreStamina(PawRules.BrothStamina);
            SoundHost.Noise("eat", .7f);
            return true;
        }

        public static bool BuySnack()
        {
            if (Log.snacksThisVisit >= PawRules.SnacksEachVisit || !PawRules.KitchenOpen(Air) || !Spend(PawRules.SnackPrice)) return false;
            Log.snacksThisVisit++;
            Log.snacks++;
            SoundHost.Noise("coins_out", .6f);
            return true;
        }

        public static int Count(string id) => id == Snack ? Log.snacks : PearlMarket.Count(id);

        public static bool TakeFromBag(string id)
        {
            if (id == Snack)
            {
                if (Log.snacks < 1) return false;
                Log.snacks--;
                return true;
            }
            var bag = HeroInventorySystem.Instance;
            if (!bag || !bag.TryRemoveItem(NpcShopHeroBagSellBridge.ResolveActiveHeroId(), id, 1)) return false;
            HeroInventorySaveBridge.CaptureAndSave();
            return true;
        }

        public static string NameOf(string id) =>
            id == Snack ? PawWords.Snack : HouseDecorationSystem.Instance && HouseDecorationSystem.Instance.TryGetDefinition(id, out var thing) ? thing.nameEn : ItemDatabase.GetItemDisplayName(id);

        public static Sprite Picture(string id) => id == Snack ? PawArt.Get("pp_snack") : id.StartsWith("PAW_", StringComparison.Ordinal) ? World.WorldArt.Get("furn_" + id) : ItemIcons(id);

        private static Sprite ItemIcons(string id) => World.WorldArt.Get("i_" + id);

        // ---- the windows -------------------------------------------------------------------------------------------------------------------

        public static void Show(string who)
        {
            var panel = Open<PawShop>();
            panel.who = who;
            panel.Draw();
        }

        private void Draw()
        {
            if (who == PawPeople.Kettle) Kitchen();
            else if (who == PawPeople.Purl) Shelf(PawWords.LoftShop, Loft, false);
            else Scale();
        }

        private void Foot(string left)
        {
            Write(says ?? left, 44f, Tall - 100f, Broad - 380f, 60f, 24, says == null ? InkSoft : InkRed);
            Knob(PawWords.Close, Broad - 300f, Tall - 100f, 260f, 62f, Skin.Red, Shut);
        }

        private void Done(bool so, string why)
        {
            says = so ? null : why;
            Draw();
        }

        private void Kitchen()
        {
            Paper(PawWords.Galley, 900f, 470f);
            void Row(int i, string id, Sprite picture, string name, string line, int price, bool may, Action does)
            {
                float y = 64f + i * 142f;
                At(Frame(Sheet, id, Skin.Card), 40f, y, 820f, 130f);
                Show(Sheet, picture, 52f, y + 12f, 116f, 106f, 4);
                Write(name, 184f, y + 16f, 420f, 44f, 28, Ink);
                var said = Write(line, 184f, y + 62f, 430f, 56f, 21, InkSoft, TextAnchor.UpperLeft);
                said.horizontalOverflow = HorizontalWrapMode.Wrap;
                Knob(price + " G", 630f, y + 32f, 206f, 66f, Skin.Green, does, may);
            }
            Row(0, "Broth", PawArt.Get("pp_broth"), PawWords.Broth, string.Format(PawWords.BrothLine, PawRules.BrothStamina), PawRules.BrothPrice, Log.brothThisVisit == 0, () => Done(Broth(), PawWords.NoGoldShort));
            Row(1, "Snack", PawArt.Get("pp_snack"), PawWords.Snack, string.Format(PawWords.SnackLine, PawRules.SnacksEachVisit - Log.snacksThisVisit), PawRules.SnackPrice, Log.snacksThisVisit < PawRules.SnacksEachVisit, () => Done(BuySnack(), PawWords.NoGoldShort));
            Foot(string.Format(PawWords.SnackHave, Log.snacks));
        }

        private void Shelf(string title, (string Id, int Price)[] things, bool tokens)
        {
            float wide = 40f + things.Length * 216f + 24f;
            if (!tokens) Paper(title, wide, 480f);
            for (int i = 0; i < things.Length; i++)
            {
                var (id, price) = things[i];
                float x = tokens ? 40f + i * 262f : 40f + i * 216f, y = tokens ? 290f : 62f, w = tokens ? 252f : 206f;
                At(Frame(Sheet, id, Skin.Card), x, y, w, 296f);
                Show(Sheet, Picture(id), x + 12f, y + 12f, w - 24f, 124f, 3);
                var name = Write(NameOf(id), x + 10f, y + 142f, w - 20f, 66f, 22, Ink, TextAnchor.MiddleCenter);
                name.horizontalOverflow = HorizontalWrapMode.Wrap;
                bool had = Has(id);
                Knob(had ? PawWords.SoldOut : tokens ? string.Format(PawWords.EachToken, price) : price + " G", x + 14f, y + 216f, w - 28f, 62f, Skin.Green, () => Done(tokens ? Change(id) : Buy(id), tokens ? PawWords.NoTokens : PawWords.NoGoldShort), !had, 22);
            }
            if (!tokens) Foot(PawWords.BoughtFor);
        }

        private void Scale()
        {
            Paper(PawWords.Exchange, 1128f, 720f);
            Write(PawWords.ExchangeSign, 44f, 52f, 620f, 40f, 26, InkGold);
            Write(string.Format(PawWords.Bag, Log.tokens), 700f, 52f, 384f, 40f, 26, Ink, TextAnchor.MiddleRight);
            for (int i = 0; i < Fish.Length; i++)
            {
                var (id, worth) = Fish[i];
                float x = 40f + i * 352f;
                At(Frame(Sheet, id, Skin.Card), x, 100f, 342f, 176f);
                Show(Sheet, Picture(id), x + 10f, 112f, 96f, 88f, 3);
                var name = Write(NameOf(id), x + 112f, 110f, 220f, 56f, 22, Ink);
                name.horizontalOverflow = HorizontalWrapMode.Wrap;
                Write((worth == 1 ? PawWords.OneToken : string.Format(PawWords.EachToken, worth)) + "   x" + PearlMarket.Count(id), x + 112f, 166f, 220f, 34f, 20, InkSoft);
                Knob(PawWords.Weigh, x + 20f, 208f, 302f, 56f, Skin.Blue, () => Done(Weigh(id), PawWords.NoFish), PearlMarket.Count(id) > 0 && worth <= Room, 22);
            }
            Shelf(PawWords.Exchange, Counter, true);
            Foot(string.Format(PawWords.ScaleLeft, Room));
        }
    }
}
