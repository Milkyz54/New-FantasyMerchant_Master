using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>The recipe book tells what the bench really offers, and where every ingredient is really found.</summary>
    public sealed class RecipeBookTests
    {
        private GameObject host;

        [SetUp]
        public void Open()
        {
            FoodCraftRecipeSystem.ClearInstanceForTests();
            host = new GameObject("Recipes");
            host.AddComponent<FoodCraftRecipeSystem>().RegisterInstanceForEditModeTests();
            Forget();
        }

        [TearDown]
        public void Shut()
        {
            Object.DestroyImmediate(host);
            FoodCraftRecipeSystem.ClearInstanceForTests();
            Forget();
        }

        private static void Forget()
        {
            RecipeBookRules.ForgetForTests();
            RecipeBookSources.ForgetForTests();
        }

        [Test]
        public void EveryRecipeOfTheBench_StandsInTheBook()
        {
            var made = new HashSet<string>(RecipeBookRules.All().Select(p => p.ItemId));
            var missing = new List<string>();
            foreach (string id in FoodCraftRecipeLookupBridge.GetAllRecipeIds())
                if (FoodCraftRecipeLookupBridge.TryGetRecipe(id, out FoodCraftRecipeJson r) && !made.Contains(r.outputItemId)) missing.Add(id);
            foreach (string id in WeaponCraftByHeroCatalog.GetRecipeIds())
                if (WeaponCraftByHeroCatalog.TryGetRecipe(id, out WeaponCraftByHeroRecipeJson r) && !made.Contains(r.outputItemId)) missing.Add(id);
            foreach (string id in FarmEquipmentCraftRecipeCatalog.GetRecipeIds())
                if (FarmEquipmentCraftRecipeCatalog.TryGetRecipe(id, out FoodCraftRecipeJson r) && !made.Contains(r.outputItemId)) missing.Add(id);
            Assert.IsEmpty(missing);
            Assert.Greater(RecipeBookRules.Pages(RecipeBookRules.Chapter.Food).Count, 40);
            Assert.Greater(RecipeBookRules.Pages(RecipeBookRules.Chapter.Gear).Count, 70);
            Assert.AreEqual(21, RecipeBookRules.Pages(RecipeBookRules.Chapter.Farm).Count);
        }

        /// <summary>The Golden Scissors once stood in the recipe file and in no list of the bench, so nobody could make them.</summary>
        [Test]
        public void EveryRecipeInTheFile_IsOfferedByTheBenchOnce()
        {
            var farm = new List<string>();
            NpcCraftWorkstationFarmEquipmentListBridge.AppendGearRecipeRows((id, _) => farm.Add(id));
            foreach (string id in FoodCraftRecipeLookupBridge.GetAllRecipeIds())
            {
                int lists = (NpcCraftUnifiedPanelRecipeRules.IsFoodRecipeId(id) ? 1 : 0) + (NpcCraftUnifiedPanelRecipeRules.IsWeaponEquipmentRecipeId(id) ? 1 : 0) + farm.Count(f => f == id);
                Assert.AreEqual(1, lists, id);
            }
        }

        [Test]
        public void GoldenScissors_StandAmongTheTools_AndMagicFruitAsksForThem()
        {
            RecipeBookRules.Page page = RecipeBookRules.Find("GoldenScissors");
            Assert.AreEqual(RecipeBookRules.Chapter.Farm, page.Chapter);
            Assert.AreEqual("Better tools", page.Section);
            Assert.AreEqual("Needed to harvest Magic Fruit", page.Effect);
            CollectionAssert.AreEquivalent(new[] { "BossHeart", "IronOre", "SilverOre", "Crystal" }, page.Ways.Single().Parts.Select(p => p.ItemId));
            StringAssert.Contains("Golden Scissors", RecipeBookSources.Of("MagicFruit")[0]);
        }

        [Test]
        public void EveryIngredient_HasAPlaceItComesFrom()
        {
            var lost = RecipeBookRules.All().SelectMany(p => p.Ways).SelectMany(w => w.Parts).Select(p => p.ItemId).Distinct().Where(i => RecipeBookSources.Of(i).Count == 0).ToArray();
            Assert.IsEmpty(lost, "the book cannot say where these are found");
        }

        [Test]
        public void EveryPage_HasAName_ASection_AndSaysWhatTheThingDoes()
        {
            foreach (RecipeBookRules.Page page in RecipeBookRules.All())
            {
                Assert.IsNotEmpty(page.Name, page.ItemId);
                Assert.IsNotEmpty(page.Section, page.ItemId);
                if (page.ItemId is "SteelSword" or "MagicShield") continue;                  // their numbers come from the hero's gear, which only runs in the game
                Assert.IsNotEmpty(page.Effect, page.ItemId);
                StringAssert.DoesNotContain("·", page.Effect, page.ItemId);
            }
        }

        [Test]
        public void ADishThatStandsInBothFoodTables_IsOnePageWithOneWay()
        {
            RecipeBookRules.Page egg = RecipeBookRules.Pages(RecipeBookRules.Chapter.Food).Single(p => p.Name == "Fried Egg");
            Assert.AreEqual(1, egg.Ways.Count);
            Assert.AreEqual("Stronger defense", egg.Section);
            CollectionAssert.AreEquivalent(new[] { "ChickenEgg", "Milk" }, egg.Ways[0].Parts.Select(p => p.ItemId));
        }

        [Test]
        public void Gear_OfTheHeroWhoIsPlayed_ComesFirst()
        {
            List<RecipeBookRules.Page> pages = RecipeBookRules.Pages(RecipeBookRules.Chapter.Gear, "HR002");
            Assert.AreEqual("For the Archer", pages[0].Section);
            Assert.AreEqual("For every hero", pages.First(p => p.HeroId == null).Section);
            int sections = pages.Select(p => p.Section).Distinct().Count(), turns = 1 + Enumerable.Range(1, pages.Count - 1).Count(i => pages[i].Section != pages[i - 1].Section);
            Assert.AreEqual(sections, turns, "a section is torn apart");
        }

        [TestCase("Salt", "Buy it at the Materials Shop, 5 G")]
        [TestCase("Tomato", "Plant Tomato Seed, 3 days, Summer or Rainy only")]
        [TestCase("Honey", "Raise a Bee and collect from its pen")]
        [TestCase("WoodLog", "Chop trees with an Axe")]
        [TestCase("SalmonMeat", "Fish at the lake, a rare catch")]
        [TestCase("WinterMushroom", "Lies in the forest in Winter")]
        [TestCase("BossHeart", "Rare: for clearing a dungeon floor, or from a raid boss")]
        [TestCase("GrilledPork", "Make it at the bench, see its own page")]
        [TestCase("SilverOre", "Dungeon floors 6-10: Elemental, Orc, Slime, Goblin")]
        public void Source_IsTheEasiestOne(string item, string words) => Assert.AreEqual(words, RecipeBookSources.Of(item)[0]);

        [Test]
        public void Runs_AreShort()
        {
            Assert.AreEqual("1-3, 6", RecipeBookSources.Runs(new[] { 1, 2, 3, 6 }));
            Assert.AreEqual("4", RecipeBookSources.Runs(new[] { 4 }));
            Assert.AreEqual("", RecipeBookSources.Runs(new int[0]));
        }

        [TestCase("Buff ATK +8% · 5 min", "Attack +8% for 5 min")]
        [TestCase("Buff Crit +5% · 5 min\nBuff Speed +8% · 3 min", "Critical hits +5% for 5 min\nSpeed +8% for 3 min")]
        [TestCase("Restore HP +20 instantly · Restore Stamina +10 instantly", "Restore HP +20 instantly\nRestore Stamina +10 instantly")]
        public void Effect_ReadsAsWords(string bench, string book) => Assert.AreEqual(book, RecipeBookRules.FoodEffect(bench));
    }
}
