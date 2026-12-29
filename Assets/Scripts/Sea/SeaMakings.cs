using System;
using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.House;
using FantasyMerchant.Inventory;
using FantasyMerchant.UI;

namespace FantasyMerchant.Sea
{
    /// <summary>
    /// What Noland builds of a fish that is kept instead of sold: ten pieces for the house, and sails for the Maybe Tuesday. He takes the fish and no
    /// gold, and no shop has any of it. They can do nothing at all but look well. The pictures are in Doc/Dev/PixelArt/longblue_home.py.
    /// </summary>
    public static class SeaMakings
    {
        /// <summary>One piece: its name, and the creatures he wants for it. The first of them gives it its face.</summary>
        public sealed class Piece
        {
            public readonly string Id, Name;
            public readonly (SeaFish Fish, int Count)[] Needs;

            internal Piece(string id, string name, params (string Art, int Count)[] needs) =>
                (Id, Name, Needs) = (id, name, Array.ConvertAll(needs, one => (SeaFish.Of("sea_" + one.Art), one.Count)));

            /// <summary>What it costs, as the line under its name says it.</summary>
            public string Price => Needs.Length == 1
                ? string.Format(SeaWords.BuiltOfOne, Needs[0].Count, Needs[0].Fish.Name)
                : string.Format(SeaWords.BuiltOfTwo, Needs[0].Count, Needs[0].Fish.Name, Needs[1].Count, Needs[1].Fish.Name);
        }

        /// <summary>The kind they have in the house's own list. The furniture shop in the town leaves it out.</summary>
        public const string Kind = "tide";
        public const string Sails = "sea_sunsail";

        public static readonly Piece[] All =
        {
            new("TIDE_01", "Jelly Lamp", ("jelly", 3)),
            new("TIDE_02", "Seahorse Carousel", ("seahorse", 3)),
            new("TIDE_03", "Moon Ray Rug", ("moonray", 2)),
            new("TIDE_04", "Nautilus Clock", ("nautilus", 1)),
            new("TIDE_05", "Dancer’s Tank", ("betta", 1), ("shrimp", 1)),
            new("TIDE_06", "Angler Lamp", ("angler", 1)),
            new("TIDE_07", "Shark Shelf", ("carpenter", 1)),
            new("TIDE_08", "Star Map", ("manta", 1), ("squid", 1)),
            new("TIDE_09", "Coral Antlers", ("dragon", 1)),
            new("TIDE_10", "Squid Umbrella", ("umbrella", 1)),
            new(Sails, "Sunset Sails", ("sailfish", 1)),
        };

        /// <summary>What a creature is good for besides gold and soup, for its page in the Sea Book; null when he makes nothing of it.</summary>
        public static Piece Of(SeaFish fish) => Array.Find(All, one => one.Needs[0].Fish == fish) ?? Array.Find(All, one => one.Needs.Any(need => need.Fish == fish));

        /// <summary>That line of the Sea Book: what he builds and of how many, or what he needs it for besides another one.</summary>
        public static string Line(SeaFish fish) => Of(fish) is not { } one ? null : one.Needs[0].Fish == fish && one.Needs.Length == 1
            ? string.Format(SeaWords.Builds, one.Needs[0].Count, one.Name)
            : string.Format(SeaWords.BuildsWith, one.Name);

        /// <summary>What he can build out of the active hero's bag now. A boat needs only one set of sails.</summary>
        public static List<Piece> Ready() => All.Where(one => (one.Id != Sails || !SeaSaveBridge.Now.sunSails) && one.Needs.All(need => SeaMarket.Count(need.Fish.Id) >= need.Count)).ToList();

        public static bool TryBuild(Piece one)
        {
            var bag = HeroInventorySystem.Instance;
            var home = HouseDecorationSystem.Instance;
            if (one == null || !bag || !Ready().Contains(one) || one.Id != Sails && (!home || !home.TryGetDefinition(one.Id, out _))) return false;
            string hero = NpcShopHeroBagSellBridge.ResolveActiveHeroId();
            for (int i = 0; i < one.Needs.Length; i++)
            {
                if (bag.TryRemoveItem(hero, one.Needs[i].Fish.Id, one.Needs[i].Count)) continue;
                while (--i >= 0) bag.TryAddItem(hero, one.Needs[i].Fish.Id, one.Needs[i].Count);
                return false;
            }
            if (one.Id == Sails) SeaSaveBridge.Now.sunSails = true;
            else home.AddToVirtualInventory(one.Id, 1);
            HeroInventorySaveBridge.CaptureAndSave();
            Sounds.SoundHost.Noise("hammer", .8f);
            UIManager.Instance?.ShowGlobalStatus(one.Id == Sails ? SeaWords.SailsMade : string.Format(SeaWords.Built, one.Name));
            return true;
        }
    }
}
