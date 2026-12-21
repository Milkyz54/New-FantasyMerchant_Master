using System.Collections.Generic;
using FantasyMerchant.Economy;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// V9 §5.1, §5.2 and §6.2 base sell prices, and the §6.1 TRADE rule they exist to satisfy.
    ///
    /// The plan set these targets and none of them had reached the data. The slow crops earned
    /// roughly a tenth of what the fast ones did per day, so there was no reason to plant them, and
    /// Tomato Sauce sold for 100 while consuming 250 of tomatoes - a 60% loss on every craft.
    ///
    /// The sauce prices and the crop prices have to move together: raising Chili to 35 without
    /// raising Chili Sauce would put it at 175 of inputs against a 100 sale, turning the one
    /// profitable sauce into a loss.
    /// </summary>
    public sealed class CropAnimalSauceBalanceV9Tests
    {
        private static int SellPrice(string itemId)
        {
            ItemDatabase.EnsureLoaded();
            Assert.IsTrue(ItemDatabase.TryGetItem(itemId, out ItemDbEntry entry), itemId);
            return entry.sellPrice;
        }

        [TestCase("Chili", 35)]
        [TestCase("BellPepper", 60)]
        [TestCase("Lettuce", 75)]
        [TestCase("Apple", 100)]
        public void SlowCrops_UseThePlannedPrice(string itemId, int expected)
        {
            Assert.AreEqual(expected, SellPrice(itemId), itemId + " §5.1");
        }

        [TestCase("Milk", 80)]
        [TestCase("Pork", 85)]
        public void AnimalProduce_UsesThePlannedPrice(string itemId, int expected)
        {
            Assert.AreEqual(expected, SellPrice(itemId), itemId + " §5.2");
        }

        [TestCase("TomatoSauce", 300)]
        [TestCase("ChiliSauce", 210)]
        [TestCase("AppleVinegar", 480)]
        public void Sauces_UseThePlannedPrice(string itemId, int expected)
        {
            Assert.AreEqual(expected, SellPrice(itemId), itemId + " §6.2");
        }

        [Test]
        public void EverySauceClearsTheTradeRule()
        {
            // §6.1: a TRADE craft sells for 1.15-1.50 times what its inputs are worth. Below 1.15 the
            // player is better off selling the raw crop; above 1.50 crafting outruns everything else.
            //
            // The amounts used to be written here, 5 / 5 / 4, while the crafting screen asked for 2 or 3 and sold a
            // sauce for three times its tomatoes. They come from the recipes now, every one of them.
            int checkedRecipes = 0;
            foreach (FoodCraftRecipeJson recipe in RecipesOnTheCraftingScreen())
            {
                if (recipe.outputItemId != "TomatoSauce" && recipe.outputItemId != "ChiliSauce" && recipe.outputItemId != "AppleVinegar")
                {
                    continue;
                }

                int raw = 0;
                foreach (FoodCraftInputJson input in recipe.inputs)
                {
                    raw += SellPrice(input.itemId) * input.qty;
                }

                float ratio = SellPrice(recipe.outputItemId) / (float)raw;
                Assert.GreaterOrEqual(ratio, 1.15f, $"{recipe.id}: {raw} of ingredients into a {recipe.outputItemId} is not worth the click.");
                Assert.LessOrEqual(ratio, 1.50f, $"{recipe.id}: {ratio:0.00}x would make crafting beat every other use of the crop.");
                checkedRecipes++;
            }

            Assert.AreEqual(6, checkedRecipes, "Each sauce is on the screen twice, once from each recipe file.");
        }

        private static IEnumerable<FoodCraftRecipeJson> RecipesOnTheCraftingScreen()
        {
            foreach (string file in new[] { "Data/FoodCraftRecipes", "Data/FoodCraftRecipesBuff_v1" })
            {
                var list = UnityEngine.JsonUtility.FromJson<FoodCraftRecipeListJson>(
                    UnityEngine.Resources.Load<UnityEngine.TextAsset>(file).text);
                foreach (FoodCraftRecipeJson recipe in list.recipes)
                {
                    yield return recipe;
                }
            }
        }

        /// <summary>
        /// Owner decision 2026-12-20, after §16.3 was measured: gear sells for three times what goes into it. A helmet
        /// made of one log went for 80, and most of an adventurer's income was hats.
        /// </summary>
        [Test]
        public void GearSellsForThreeTimesItsIngredients()
        {
            int checkedRecipes = 0;
            foreach (string id in FantasyMerchant.Equipment.WeaponCraftByHeroCatalog.GetRecipeIds())
            {
                FantasyMerchant.Equipment.WeaponCraftByHeroCatalog.TryGetRecipe(id, out FantasyMerchant.Equipment.WeaponCraftByHeroRecipeJson recipe);
                int raw = 0;
                foreach (FantasyMerchant.Equipment.WeaponCraftByHeroInputJson input in recipe.inputs)
                {
                    raw += SellPrice(input.itemId) * input.qty;
                }

                checkedRecipes += IsThreeTimes(recipe.outputItemId, raw) ? 1 : 0;
            }

            foreach (FoodCraftRecipeJson recipe in RecipesOnTheCraftingScreen())
            {
                if (recipe.outputItemId == "SteelSword" || recipe.outputItemId == "MagicShield")
                {
                    int raw = 0;
                    foreach (FoodCraftInputJson input in recipe.inputs)
                    {
                        raw += SellPrice(input.itemId) * input.qty;
                    }

                    checkedRecipes += IsThreeTimes(recipe.outputItemId, raw) ? 1 : 0;
                }
            }

            Assert.AreEqual(75, checkedRecipes, "all 73 pieces of the hero gear table and the Steel Sword and Magic Shield");
        }

        private static bool IsThreeTimes(string gear, int raw)
        {
            int price = SellPrice(gear);
            // Until 2026-12-21 the 31 strongest pieces had no price and could not be sold at all (owner: the same 3x).
            Assert.Greater(price, 0, gear + " cannot be sold");

            Assert.AreEqual(raw * 3, price, gear);
            return true;
        }

        [Test]
        public void SlowCropsStayBehindTheFastOnes()
        {
            // §5.1 keeps the fast crops as the early-game answer. The slow ones are worth planting
            // now, not better than planting Red Bean every morning.
            int redBeanPerDay = (4 * SellPrice("RedBean") - 6) / 1;     // 1 day, yield 4, seed 6
            int chiliPerDay = (3 * SellPrice("Chili") - 5) / 3;         // 3 days, yield 3, seed 5

            Assert.Less(chiliPerDay, redBeanPerDay, "Chili must not overtake a one-day crop.");
            Assert.Greater(chiliPerDay, 14, "The point of §5.1 was that slow crops are worth planting.");
        }

        [Test]
        public void AppleStaysTheLongHaulCrop()
        {
            // §5.1 asked for Apple to yield two and earn 23.8 a day. One apple per tree is the
            // intended design (owner, 2026-11-30), so that figure was never reachable: a single
            // 100-gold apple over eight days is 11.2 a day, and the owner accepted that.
            //
            // It is still the least profitable crop in the game and meant to be - eight days of
            // waiting for one fruit. What changed is that it is no longer absurd: it was 3.1.
            int applePerDay = (1 * SellPrice("Apple") - 10) / 8;        // 8 days, yield 1, seed 10
            int lettucePerDay = (2 * SellPrice("Lettuce") - 8) / 6;     // 6 days, yield 2, seed 8

            Assert.Greater(applePerDay, 10, "Apple was 3 gold a day; raising the price is the whole point.");
            Assert.Less(applePerDay, lettucePerDay, "Apple is the long haul, below every other crop.");
        }
    }
}
