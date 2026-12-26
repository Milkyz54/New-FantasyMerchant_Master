using System;
using System.Linq;
using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using FantasyMerchant.Hero;

namespace FantasyMerchant.UI
{
    /// <summary>What the wardrobe window says about a weapon, a piece of armour, a hat or a ring. Names and plain words only.</summary>
    public static class WardrobeWords
    {
        public const string Title = "Wardrobe", Kept = "Kept in the wardrobe", Bag = "Gear in the hero's bag", PutAway = "Put away", TakeOut = "Take out",
            Nothing = "Nothing is kept here yet.", NoGear = "There is no gear in the bag.", Hint = "Right-click moves a thing at once.",
            Empty = "Weapons, armor, hats and rings can be kept here.", IsPutAway = "It is in the wardrobe now.", IsTakenOut = "It is in the hero's bag now.";

        public static string Places(int taken, int all) => $"{taken} / {all}";
        public static string Pieces(int pieces) => pieces == 0 ? string.Empty : pieces == 1 ? "1 piece" : $"{pieces} pieces";

        /// <summary>What it is, how fine it is and who can use it: "Weapon · Rare · for the Warrior".</summary>
        public static string Kind(string itemId)
        {
            ItemDatabase.EnsureLoaded();
            if (!ItemDatabase.TryGetItem(itemId, out ItemDbEntry entry) || entry == null) return string.Empty;
            string[] heroes = WeaponCraftByHeroEquipLockRules.ResolveHeroLockList(itemId);
            string whose = heroes == null || heroes.Length == 0 ? "for every hero" : "for the " + string.Join(", ", heroes.Select(NpcCraftWorkstationGearHeroFilterBridge.HeroName));
            return string.Join(" · ", new[] { ItemCategoryWords.Of(entry.category), string.IsNullOrWhiteSpace(entry.tier) ? entry.rarity : entry.tier, whose }.Where(w => !string.IsNullOrWhiteSpace(w)));
        }

        /// <summary>What it gives with its own upgrades, whatever another piece of the same kind has.</summary>
        public static string Gives(string itemId, int upgrades)
        {
            string ring = HeroStatsAndRingsRules.DescribeRing(itemId);
            if (!string.IsNullOrEmpty(ring)) return ring;
            if (!EquipmentDefenseDamageBridge.TryGetBonuses(itemId, out int attack, out int defense)) return string.Empty;
            attack = EquipmentUpgradeRules.ComputeAttackBonus(attack, upgrades);
            defense = EquipmentUpgradeRules.ComputeDefenseBonus(defense, upgrades);
            return string.Join(", ", new[] { attack > 0 ? $"ATK +{attack}" : null, defense > 0 ? $"DEF +{defense}" : null }.Where(w => w != null));
        }

        /// <summary>Coats and robes hang on a hanger; a shield is armour too, but it has no shoulders.</summary>
        public static string RestOf(string itemId)
        {
            ItemDatabase.EnsureLoaded();
            if (!ItemDatabase.TryGetItem(itemId, out ItemDbEntry entry) || entry == null) return null;
            return entry.category?.Trim().ToLowerInvariant() switch
            {
                "armor" => (entry.nameEn ?? string.Empty).IndexOf("shield", StringComparison.OrdinalIgnoreCase) < 0 ? "hanger" : null,
                "ring" => "cushion",
                "head" => "block",
                _ => null,
            };
        }
    }
}
