using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using FantasyMerchant.Inventory;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// Where an ingredient is found, in the words of the recipe book. Read from the tables and rules the game itself goes by (shops, crops,
    /// animals, gathering, fishing, wild finds, the bench, dungeon drops), so the book cannot promise what the game does not give.
    /// The easiest way comes first.
    /// </summary>
    public static class RecipeBookSources
    {
        private static readonly Dictionary<string, List<string>> known = new(StringComparer.OrdinalIgnoreCase);
        private static Dictionary<string, SortedSet<int>> floors;
        private static Dictionary<string, List<string>> monsters;

        public static IReadOnlyList<string> Of(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId)) return Array.Empty<string>();
            string id = itemId.Trim();
            if (known.TryGetValue(id, out List<string> list)) return list;
            list = new List<string>();
            Shop(id, list);
            Crop(id, list);
            Animal(id, list);
            Gather(id, list);
            Fish(id, list);
            Wild(id, list);
            if (RecipeBookRules.Find(id) != null) list.Add("Make it at the bench, see its own page");
            Dungeon(id, list);
            if (string.Equals(id, BossHeartItemRules.LegacyBossHeart, StringComparison.OrdinalIgnoreCase)) list.Add("Rare: for clearing a dungeon floor, or from a raid boss");
            if (FoodCraftRecipeSystem.Instance) known[id] = list;                      // before that the bench has no recipes to point at
            return list;
        }

        public static void ForgetForTests()
        {
            known.Clear();
            floors = null;
            monsters = null;
        }

        private static void Shop(string id, List<string> to)
        {
            if (!ItemDatabase.TryGetItem(id, out ItemDbEntry item) || item == null || item.npcBuyPrice <= 0 || string.IsNullOrWhiteSpace(item.npcShopId)) return;
            foreach (NpcMerchantShopKind kind in Enum.GetValues(typeof(NpcMerchantShopKind)))
                if (ItemDatabase.TryResolveNpcMerchantShopTag(kind, out string tag) && Same(tag, item.npcShopId)) to.Add($"Buy it at the {NpcShopPanel.MerchantTitleTh(kind)}, {item.npcBuyPrice} G");
        }

        private static void Crop(string id, List<string> to)
        {
            foreach (CropDefinition crop in CropCatalog.All)
            {
                if (!Same(crop.HarvestItemId, id)) continue;
                string when = crop.SeasonSpec == "Any" ? "any season" : string.Join(" or ", crop.SeasonSpec.Split('|')) + " only";
                to.Add($"Plant {ItemDatabase.GetItemDisplayName(crop.SeedItemId)}, {crop.GrowDays} {(crop.GrowDays == 1 ? "day" : "days")}, {when}{(Same(crop.CropId, "MagicFruit") ? ", needs Golden Scissors" : "")}");
            }
        }

        private static void Animal(string id, List<string> to)
        {
            foreach (AnimalFarmDefJson animal in ItemDatabase.GetAnimalDefinitions())
                if (Same(animal.productItemId, id) || Same(animal.byproductItemId, id)) to.Add($"Raise a {ItemDatabase.GetAnimalDisplayName(animal)} and collect from its pen");
        }

        private static void Gather(string id, List<string> to)
        {
            foreach (FarmGatherKind kind in Enum.GetValues(typeof(FarmGatherKind)))
            {
                FarmGatherSpec spec = FarmGatherRules.GetSpec(kind);
                if (!spec.IsValid || !Same(spec.OutputItemId, id)) continue;
                string what = kind switch
                {
                    FarmGatherKind.Tree => "trees",
                    FarmGatherKind.Rock => "rocks",
                    FarmGatherKind.GrassBush => "tall grass",
                    FarmGatherKind.IronDeposit => "iron deposits in the forest",
                    _ => "clay",
                };
                to.Add($"{spec.ActionVerb} {what} with {Article(ItemDatabase.GetItemDisplayName(spec.RequiredToolId))}");
            }
            Bonus(FarmToolItemDbRules.ShovelRareId, "rocks");
            Bonus(FarmToolItemDbRules.AxeRareId, "trees");
            Bonus(FarmToolItemDbRules.SickleRareId, "tall grass");

            void Bonus(string tool, string from)
            {
                if (to.Count == 0 && FarmGatherRareDropRules.TryRollBonus(tool, 0f, out string bonus) && Same(bonus, id))
                    to.Add($"Sometimes in {from}, with {Article(ItemDatabase.GetItemDisplayName(tool))}");
            }
        }

        private static void Fish(string id, List<string> to)
        {
            if (Same(id, FantasyMerchant.Fishing.FishingLakeCatchIdRules.MapLakeRollToFarmCatchId("fish_red"))) to.Add("Fish at the lake");
            else if (Same(id, FantasyMerchant.Fishing.FishingLakeCatchIdRules.MapLakeRollToFarmCatchId("fish_marlin"))) to.Add("Fish at the lake, a rare catch");
            else if (FantasyMerchant.Sea.SeaFish.Of(id) != null) to.Add("Fish from the boat, far out at sea");
        }

        private static void Wild(string id, List<string> to)
        {
            foreach (string spawn in new[] { WildMushroomSpawnRules.BrownMushroomId, WildMushroomSpawnRules.RedMushroomId, WildMushroomSpawnRules.GoldenMushroomId })
                if (Same(WildMushroomSpawnRules.ResolveBagItemId(spawn), id)) to.Add(spawn == WildMushroomSpawnRules.GoldenMushroomId ? "Grows wild in the Rainy season, very rare" : "Grows wild in the Rainy season");
            if (Same(id, WinterForestSpawnRules.WinterMushroomId) || Same(id, WinterForestSpawnRules.DeerMeatId)) to.Add("Lies in the forest in Winter");
        }

        private static void Dungeon(string id, List<string> to)
        {
            if (floors == null) ReadDrops();
            if (floors.TryGetValue(id, out SortedSet<int> on)) to.Add($"Dungeon {(on.Count > 1 ? "floors" : "floor")} {Runs(on)}: {string.Join(", ", monsters[id])}");
            foreach (DungeonFloorBoss boss in DungeonFloorBosses.All)
                if (boss.Drops.Any(d => d.Chance >= 1f && Same(d.ItemId, id))) to.Add($"{boss.Name}, the boss of floor {boss.Floor}");
        }

        private static void ReadDrops()
        {
            floors = new Dictionary<string, SortedSet<int>>(StringComparer.OrdinalIgnoreCase);
            monsters = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
            var csv = Resources.Load<TextAsset>("Data/DungeonItemDropTable");
            var types = Resources.Load<TextAsset>("Data/Fixed_Monster_Types");
            if (!csv) return;
            Dictionary<string, string> names = MonsterNameplateRules.ParseMonsterNames(types ? types.text : null);
            foreach (string line in csv.text.Split('\n').Skip(1))
            {
                string[] c = line.Trim().Split(',');
                if (c.Length < 6 || !int.TryParse(c[0], out int floor) || !float.TryParse(c[4], NumberStyles.Float, CultureInfo.InvariantCulture, out float chance) || chance <= 0f) continue;
                string id = c[1].Trim(), who = MonsterNameplateRules.ResolveDisplayName(c[5], names);
                if (!floors.TryGetValue(id, out SortedSet<int> on))
                {
                    floors[id] = on = new SortedSet<int>();
                    monsters[id] = new List<string>();
                }
                on.Add(floor);
                if (!monsters[id].Contains(who)) monsters[id].Add(who);
            }
        }

        /// <summary>1, 2, 3, 6 reads "1-3, 6".</summary>
        public static string Runs(IEnumerable<int> numbers)
        {
            var parts = new List<string>();
            int from = 0, last = 0;
            foreach (int n in numbers.Append(int.MaxValue))
            {
                if (from > 0 && n == last + 1) { last = n; continue; }
                if (from > 0) parts.Add(from == last ? from.ToString() : $"{from}-{last}");
                from = last = n;
            }
            return string.Join(", ", parts);
        }

        private static string Article(string name) => ("AEIOU".IndexOf(char.ToUpperInvariant(name[0])) >= 0 ? "an " : "a ") + name;
        private static bool Same(string a, string b) => string.Equals(a?.Trim(), b?.Trim(), StringComparison.OrdinalIgnoreCase);
    }
}
