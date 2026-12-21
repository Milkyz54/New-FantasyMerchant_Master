using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// 2026-12-21 weather audit. The season checklist ticks FD-NEW01..04 and the fungicide TL002 as done, but
    /// none of them was ever in ItemDB or a recipe file: the season work came to main without its data rows. The
    /// rainy and winter pickups could only be sold, and a fungus could not be treated.
    /// </summary>
    public sealed class SeasonalDishesAndFungicideV9Tests
    {
        [SetUp]
        public void SetUp()
        {
            ItemDatabase.EnsureLoaded();
        }

        [TestCase("FD-NEW03", "MushroomSoup", "ForestMushroom", 20, 10)]
        [TestCase("FD-NEW04", "GoldenMushroomSoup", "GoldenMushroom", 50, 30)]
        [TestCase("FD-NEW01", "WinterMushroomStew", "WinterMushroom", 0, 35)]
        [TestCase("FD-NEW02", "DeerMeatSoup", "DeerMeat", 45, 0)]
        public void EachSeasonalDish_IsCookedFromWhatTheSeasonGives_AndHealsAsDesigned(
            string recipeId, string dishId, string seasonalPart, int hp, int stamina)
        {
            FoodCraftRecipeJson recipe = FoodRecipes().SingleOrDefault(r => r.id == recipeId);
            Assert.IsNotNull(recipe, recipeId + " is not in Data/FoodCraftRecipes");
            Assert.AreEqual(dishId, recipe.outputItemId);
            Assert.IsTrue(recipe.inputs.Any(i => i.itemId == seasonalPart), recipeId + " should use " + seasonalPart);
            Assert.IsTrue(NpcCraftFoodCraftRecipeRules.IsFoodRecipeId(recipeId), "shows on the Food tab");

            Assert.IsTrue(ItemDatabase.TryGetItem(dishId, out ItemDbEntry dish), dishId + " is not in ItemDB");
            Assert.AreEqual(hp, dish.hpBonus);
            Assert.AreEqual(stamina, dish.staminaBonus);
            Assert.IsTrue(HeroFoodHeroBagEatBridge.IsEdibleFood(dishId), dishId + " can be eaten");
        }

        [Test]
        public void TheMushroomsInTheRecipes_AreTheOnesTheRainySeasonDrops()
        {
            var picked = new HashSet<string>();
            for (int roll = 0; roll < 100; roll++)
            {
                string spawn = WildMushroomSpawnRules.RollMushroomItemId(roll);
                if (WildMushroomSpawnRules.IsValidPickup(spawn))
                {
                    picked.Add(WildMushroomSpawnRules.ResolveBagItemId(spawn));
                }
            }

            CollectionAssert.IsSubsetOf(new[] { "ForestMushroom", "GoldenMushroom" }, picked);
            Assert.AreEqual("WinterMushroom", WinterForestSpawnRules.ResolveItemId(WinterForestSpawnKind.WinterMushroom));
            Assert.AreEqual("DeerMeat", WinterForestSpawnRules.DeerMeatId);
        }

        [Test]
        public void Fungicide_IsSoldAtTheSeedShop_ForTwenty_InTheRainySeasonOnly()
        {
            // Owner 2026-12-21 at the home/Mac integration: the Mac's 20 G at the Seed Shop (the Mac's
            // ForestSeasonSpawnIntegrationTests checks the shop price day by day through a real DailyCycleSystem).
            Assert.IsTrue(ItemDatabase.TryGetItem(SeasonalFungusRules.FungicideItemId, out ItemDbEntry fungicide), "TL002 is not in ItemDB");
            Assert.AreEqual(SeasonalFungusRules.FungicideItemId, SeasonalNpcShopItemGate.FungicideItemId);
            Assert.AreEqual(20, fungicide.npcBuyPrice);
            Assert.AreEqual("SeedShop", fungicide.npcShopId);
            Assert.AreEqual("Seed Shop, 20 G", WorldFarmTileFungusRules.FungicideShopText(), "the hints read the same row");

            Assert.IsTrue(SeasonalNpcShopItemGate.IsAvailableForPurchase("TL002", SeasonType.Rainy));
            Assert.IsFalse(SeasonalNpcShopItemGate.IsAvailableForPurchase("TL002", SeasonType.Summer));
            Assert.IsFalse(SeasonalNpcShopItemGate.IsAvailableForPurchase("TL002", SeasonType.Winter));
        }

        [Test]
        public void Fungicide_GoesToTheHeroBag_WhereThePlotLooksForIt_AndDoesNotPayToSellBack()
        {
            Assert.IsTrue(ItemDatabase.TryGetItem("TL002", out ItemDbEntry fungicide));
            Assert.AreEqual(InventoryOwner.HeroBag, InventoryOwnershipRules.ResolveOwnerForItem("TL002"));
            Assert.AreNotEqual("tool", fungicide.category, "a tool would show a durability bar it does not have");
            Assert.Less(fungicide.sellPrice * 0.95f * 1.30f, fungicide.npcBuyPrice);
        }

        private static IEnumerable<FoodCraftRecipeJson> FoodRecipes()
        {
            return JsonUtility.FromJson<FoodCraftRecipeListJson>(Resources.Load<TextAsset>("Data/FoodCraftRecipes").text).recipes;
        }
    }
}
