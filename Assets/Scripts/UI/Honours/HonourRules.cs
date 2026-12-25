using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.City;
using FantasyMerchant.Hero;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// What stands on the roads of the achievements page. Nothing is made up here: the rewards of farming and fishing are the milestone rows
    /// of SkillProgressionData, those of the shop level are the buildings that BuildingDB opens at that level.
    /// </summary>
    public static class HonourRules
    {
        /// <summary>The settings a medal can have: iron, bronze, silver, gold, crowned.</summary>
        public const int Medals = 5;

        public readonly struct Gift
        {
            public readonly int Level;
            public readonly string Picture, Words;
            public Gift(int level, string picture, string words) { Level = level; Picture = picture; Words = words; }
        }

        private static readonly Gift[] None = { };

        /// <summary>Buildings with a picture of their own; the others are shown as a house.</summary>
        private static readonly Dictionary<string, string> Sights = new()
        {
            ["AM001"] = "gift-carousel", ["AM002"] = "gift-coaster", ["AM003"] = "gift-haunted", ["AM005"] = "gift-water", ["AM006"] = "gift-park", ["AM009"] = "gift-zoo", ["RS003"] = "gift-mansion",
        };

        /// <summary>A better medal with every quarter of the way to the highest level; the crowned one at the end.</summary>
        public static int Medal(int level, int maxLevel) => Mathf.Clamp(level * (Medals - 1) / Mathf.Max(1, maxLevel), 0, Medals - 1);

        /// <summary>How far along its road a level is, counted in levels from the first one.</summary>
        public static float Way(SkillProgressionRules.ExpProgress at) => at.isMax ? Mathf.Max(1, at.maxLevel) - 1 : at.level - 1 + Mathf.Clamp(at.fill01, 0f, .999f);

        public static IReadOnlyList<Gift> Gifts(HeroDetailBarKind kind) => kind switch
        {
            HeroDetailBarKind.MerchantLevel => Buildings(),
            HeroDetailBarKind.FarmingSkill => Skill(HeroProgressionDataCatalog.SkillProgression?.farming?.milestoneBonuses, "Farming"),
            HeroDetailBarKind.FishingSkill => Skill(HeroProgressionDataCatalog.SkillProgression?.fishing?.milestoneBonuses, "Fishing"),
            _ => None,
        };

        /// <summary>The line under a road: the next reward, or that there is none left.</summary>
        public static string Next(IReadOnlyList<Gift> gifts, int level)
        {
            foreach (Gift gift in gifts) if (gift.Level > level) return $"Next, Lv.{gift.Level}: {gift.Words}";
            return "Every reward of this road is yours.";
        }

        /// <summary>The line under a road while the pointer rests on one of its rewards.</summary>
        public static string Told(Gift gift, int level) => gift.Level <= level ? $"Lv.{gift.Level}, yours: {gift.Words}" : $"Lv.{gift.Level}: {gift.Words}";

        private static IReadOnlyList<Gift> Skill(SkillMilestoneBonusJson[] rows, string skill) => rows == null ? None : rows
            .Where(r => r != null).OrderBy(r => r.level).Select(r => Bonus(r, skill)).Where(g => g.Words != null).ToArray();

        private static Gift Bonus(SkillMilestoneBonusJson row, string skill)
        {
            int percent = Mathf.RoundToInt(row.value * 100f);
            return row.type switch
            {
                SkillMilestoneBonusRules.DoubleCropChance => new Gift(row.level, "gift-crops", $"{percent}% chance of a double harvest"),
                SkillMilestoneBonusRules.GrowTimeReduction => new Gift(row.level, "gift-time", $"crops need {percent}% less time to grow"),
                SkillMilestoneBonusRules.GoldenHarvest => new Gift(row.level, "gift-gold", $"Golden Harvest, every harvest x{row.value:0.#}"),
                SkillMilestoneBonusRules.RareFishChance => new Gift(row.level, "gift-fish", $"+{percent}% chance of a rare fish"),
                SkillMilestoneBonusRules.FishingTimeReduction => new Gift(row.level, "gift-time", $"fish bite after {percent}% less time"),
                SkillMilestoneBonusRules.SpecialFishChance => new Gift(row.level, "gift-legend", $"+{percent}% chance of a legendary fish"),
                "exp_multiplier" => new Gift(row.level, "gift-exp", $"{Mathf.RoundToInt((row.value - 1f) * 100f)}% more {skill} EXP"),
                _ => default,
            };
        }

        private static IReadOnlyList<Gift> Buildings()
        {
            BuildingDataCatalog.EnsureLoaded();
            return (BuildingDataCatalog.Database?.buildings ?? new BuildingEntryJson[0]).Where(b => b != null && b.unlockLevel > 1).GroupBy(b => b.unlockLevel).OrderBy(g => g.Key)
                .Select(g => new Gift(g.Key, g.Select(b => Sights.TryGetValue(b.id ?? string.Empty, out string own) ? own : null).FirstOrDefault(p => p != null) ?? "gift-house", Names(g))).ToArray();
        }

        // Rides also ask for a hero level, so those are named together at the end.
        private static string Names(IEnumerable<BuildingEntryJson> opened) => string.Join(", ", opened.GroupBy(b => Mathf.Max(0, b.heroUnlockLevel) > 1 ? b.heroUnlockLevel : 0).OrderBy(g => g.Key)
            .Select(g => string.Join(", ", g.Select(BuildingDataCatalog.GetBuildingDisplayName)) + (g.Key > 0 ? $" (with Hero Lv.{g.Key})" : string.Empty)));
    }
}
