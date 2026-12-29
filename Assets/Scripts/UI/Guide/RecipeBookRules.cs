using System;
using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using FantasyMerchant.Farm;
using FantasyMerchant.Hero;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// What stands in the recipe book (owner 2026-12-25: "a guide for crafting and food recipes, a tome will do"). The recipes are the ones
    /// the bench offers in its Food and Gear lists, asked for by the same rules, so a recipe that is added or taken away there follows here.
    /// </summary>
    public static class RecipeBookRules
    {
        public enum Chapter { Food, Gear, Farm }

        public readonly struct Part
        {
            public readonly string ItemId;
            public readonly int Amount;
            public Part(string itemId, int amount) { ItemId = itemId.Trim(); Amount = Math.Max(1, amount); }
        }

        /// <summary>One way to make a thing. Some dishes can be made in two.</summary>
        public sealed class Way
        {
            public string RecipeId;
            public List<Part> Parts;
        }

        public sealed class Page
        {
            public Chapter Chapter;
            public string ItemId, Name, Section, Effect;
            public string HeroId;                 // the one hero who can wear and craft it; null when anybody can
            public int Amount;
            public readonly List<Way> Ways = new();
        }

        private static readonly (string mark, string title)[] FoodSections =
        {
            ("FC-HP", "Healing meals"), ("FC-ST", "Stamina meals"), ("FC-GN", "Light meals"), ("FC-ATK", "Stronger attack"), ("FC-DEF", "Stronger defense"),
            ("FC-SPD", "Quicker feet"), ("FC-CR", "Critical hits"), ("FC-CB", "Feasts"), ("FD-SEA", "From the sea"), ("FD", "From the wild"),
        };

        private const string Everyone = "For every hero", Rings = "Rings", Tools = "Better tools", Decorations = "Farm decorations";
        private static List<Page> pages;

        /// <summary>Every page of a chapter, in the order of its sections. The gear of the hero who is played now comes first.</summary>
        public static List<Page> Pages(Chapter chapter, string heroId = null)
        {
            IEnumerable<Page> of = All().Where(p => p.Chapter == chapter);
            if (chapter == Chapter.Gear) of = of.OrderBy(p => p.HeroId != null ? string.Equals(p.HeroId, heroId, StringComparison.OrdinalIgnoreCase) ? 0 : 3 : p.Section == Everyone ? 1 : 2);
            return of.ToList();
        }

        public static Page Find(string itemId) => All().FirstOrDefault(p => string.Equals(p.ItemId, itemId?.Trim(), StringComparison.OrdinalIgnoreCase));

        public static IReadOnlyList<Page> All()
        {
            if (pages != null) return pages;
            var made = new List<Page>();
            ItemDatabase.EnsureLoaded();
            WeaponCraftByHeroCatalog.EnsureLoaded();
            FarmEquipmentCraftRecipeCatalog.EnsureLoaded();
            List<string> shared = FoodCraftRecipeLookupBridge.GetAllRecipeIds().OrderBy(s => s, StringComparer.OrdinalIgnoreCase).ToList();
            foreach (string id in shared.Where(NpcCraftUnifiedPanelRecipeRules.IsFoodRecipeId))
                if (FoodCraftRecipeLookupBridge.TryGetRecipe(id, out FoodCraftRecipeJson food)) Put(made, Chapter.Food, id, food.outputItemId, food.outputQty, Parts(food.inputs));
            foreach (string id in shared.Where(i => !NpcCraftUnifiedPanelRecipeRules.IsFoodRecipeId(i) && NpcCraftUnifiedPanelRecipeRules.IsWeaponEquipmentRecipeId(i)))
                if (FoodCraftRecipeLookupBridge.TryGetRecipe(id, out FoodCraftRecipeJson gear)) Put(made, Chapter.Gear, id, gear.outputItemId, gear.outputQty, Parts(gear.inputs));
            foreach (string id in WeaponCraftByHeroCatalog.GetRecipeIds())
                if (WeaponCraftByHeroCatalog.TryGetRecipe(id, out WeaponCraftByHeroRecipeJson hero))
                    Put(made, Chapter.Gear, id, hero.outputItemId, hero.outputQty, (hero.inputs ?? Array.Empty<WeaponCraftByHeroInputJson>()).Where(i => !string.IsNullOrWhiteSpace(i?.itemId)).Select(i => new Part(i.itemId, i.qty)));
            foreach (string id in shared.Where(NpcCraftUnifiedPanelRecipeRules.IsToolRecipeId))
                if (FoodCraftRecipeLookupBridge.TryGetRecipe(id, out FoodCraftRecipeJson tool)) Put(made, Chapter.Farm, id, tool.outputItemId, tool.outputQty, Parts(tool.inputs));
            foreach (string id in FarmEquipmentCraftRecipeCatalog.GetRecipeIds())
                if (FarmEquipmentCraftRecipeCatalog.TryGetRecipe(id, out FoodCraftRecipeJson farm)) Put(made, Chapter.Farm, id, farm.outputItemId, farm.outputQty, Parts(farm.inputs));
            foreach (Page page in made) Describe(page);
            made = made.OrderBy(p => p.Chapter).ThenBy(Rank).ToList();             // keeps the recipes' own order within a section
            if (FoodCraftRecipeSystem.Instance == null) return made;               // too early: the bench has not read its recipes yet
            return pages = made;
        }

        public static void ForgetForTests() => pages = null;

        public static bool CanMake(Page page) => page.Ways.Any(CanMake);

        /// <summary>Counted the way the bench counts: the hero's bag and the merchant's stash together.</summary>
        public static bool CanMake(Way way) => way.Parts.All(p => Have(p.ItemId) >= p.Amount);

        public static int Have(string itemId) => NpcCraftUnifiedPanelCraftBridge.CountItemForExternalCraft(itemId);

        private static IEnumerable<Part> Parts(FoodCraftInputJson[] inputs) =>
            (inputs ?? Array.Empty<FoodCraftInputJson>()).Where(i => !string.IsNullOrWhiteSpace(i?.itemId)).Select(i => new Part(i.itemId, i.qty));

        private static void Put(List<Page> to, Chapter chapter, string recipeId, string outputId, int amount, IEnumerable<Part> parts)
        {
            if (string.IsNullOrWhiteSpace(outputId)) return;
            string item = outputId.Trim();
            var way = new Way { RecipeId = recipeId, Parts = parts.ToList() };
            if (way.Parts.Count == 0) return;
            Page page = to.Find(p => p.Chapter == chapter && string.Equals(p.ItemId, item, StringComparison.OrdinalIgnoreCase));
            if (page == null) to.Add(page = new Page { Chapter = chapter, ItemId = item, Name = ItemDatabase.GetItemDisplayName(item), Amount = Math.Max(1, amount) });
            // The old and the new food table both hold the simple dishes; the same ingredients are one way, not two.
            if (!page.Ways.Any(w => Same(w.Parts, way.Parts))) page.Ways.Add(way);
            else if (recipeId.StartsWith("FC", StringComparison.OrdinalIgnoreCase)) page.Ways.Find(w => Same(w.Parts, way.Parts)).RecipeId = recipeId;
        }

        private static bool Same(List<Part> a, List<Part> b) =>
            a.Count == b.Count && a.All(x => b.Any(y => x.Amount == y.Amount && string.Equals(x.ItemId, y.ItemId, StringComparison.OrdinalIgnoreCase)));

        private static void Describe(Page page)
        {
            switch (page.Chapter)
            {
                case Chapter.Food:
                    string recipe = page.Ways.Select(w => w.RecipeId).OrderBy(i => i.StartsWith("FC", StringComparison.OrdinalIgnoreCase) ? 0 : 1).First();
                    page.Section = FoodSections.First(s => recipe.StartsWith(s.mark, StringComparison.OrdinalIgnoreCase) || s.mark == "FD").title;
                    page.Effect = FoodEffect(NpcCraftFoodCraftEffectUxBridge.BuildEffectSummaryEnglish(recipe, page.ItemId));
                    break;
                case Chapter.Gear:
                    WeaponCraftByHeroCatalog.TryGetItem(page.ItemId, out WeaponCraftByHeroItemJson gear);
                    page.HeroId = OnlyHero(page.ItemId);
                    page.Section = page.HeroId != null ? "For the " + NpcCraftWorkstationGearHeroFilterBridge.HeroName(page.HeroId) : gear?.category == "ring" ? Rings : Everyone;
                    page.Effect = GearEffect(page.ItemId, gear);
                    break;
                default:
                    bool tool = ItemDatabase.TryGetItem(page.ItemId, out ItemDbEntry item) && item?.category == "tool";
                    page.Section = tool ? Tools : Decorations;
                    page.Effect = tool ? ToolEffect(page.ItemId) : "Place it on your land (Tab)";
                    break;
            }
        }

        private static int Rank(Page page)
        {
            if (page.Chapter == Chapter.Food) return Array.FindIndex(FoodSections, s => s.title == page.Section);
            if (page.Chapter == Chapter.Farm) return page.Section == Tools ? 0 : 1;
            return page.HeroId != null ? int.Parse(page.HeroId.Substring(2)) : 100;
        }

        private static string OnlyHero(string itemId)
        {
            if (!WeaponCraftByHeroRules.TryResolveFiveSlotKind(itemId, out _)) return null;
            string[] able = Enumerable.Range(0, 7).Select(i => "HR00" + i).Where(h => WeaponCraftByHeroRules.CanHeroEquip(itemId, h)).ToArray();
            return able.Length == 1 ? able[0] : null;
        }

        /// <summary>"Buff Attack +8% · 5 min" reads "Attack +8% for 5 min" here, one effect to a line.</summary>
        public static string FoodEffect(string summary) => string.Join("\n", (summary ?? string.Empty).Split('\n').SelectMany(line =>
            line.StartsWith("Buff ", StringComparison.Ordinal) ? new[] { line.Substring(5).Replace(" · ", " for ").Replace("ATK", "Attack").Replace("DEF", "Defense").Replace("Crit ", "Critical hits ") } : line.Split(new[] { " · " }, StringSplitOptions.RemoveEmptyEntries)));

        private static string GearEffect(string itemId, WeaponCraftByHeroItemJson gear)
        {
            var lines = new List<string>();
            int attack = gear?.attackBonus ?? 0, defense = gear?.defenseBonus ?? 0;
            if (gear == null) EquipmentDefenseDamageBridge.TryGetBonuses(itemId, out attack, out defense);
            if (attack > 0) lines.Add($"Attack +{attack}");
            if (defense > 0) lines.Add($"Defense +{defense}");
            string ring = HeroStatsAndRingsRules.DescribeRing(itemId)?.Replace("ATK", "attack");
            if (ring != null) lines.AddRange(ring.Split(new[] { ", " }, StringSplitOptions.None).Select(l => char.ToUpperInvariant(l[0]) + l.Substring(1)));
            return string.Join("\n", lines);
        }

        private static string ToolEffect(string itemId)
        {
            string does = itemId switch
            {
                "GoldenScissors" => "Needed to harvest Magic Fruit",
                FarmToolItemDbRules.WateringCanRareId => $"Waters {WateringCanAreaRules.RareLineLength} plots at once",
                FarmToolItemDbRules.HoeRareId => $"Digs {HoeAreaRules.CellsPerSwing(itemId).Count} plots at once, twice the clay",
                FarmToolItemDbRules.ShovelRareId => "Twice the stone, and sometimes Iron Ore",
                FarmToolItemDbRules.AxeRareId => "2 to 4 Wood Logs, and sometimes Rare Wood",
                FarmToolItemDbRules.SickleRareId => "2 to 4 Grass, and sometimes Special Fiber",
                FarmFishingRodItemDbRules.RareRodId => "Rare fish bite more often",
                _ => string.Empty,
            };
            return does;
        }
    }
}
