using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using FantasyMerchant.Tests.Editor;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class NpcCraftFoodCraftRulesTests
    {
        private GameObject _host;

        [SetUp]
        public void SetUp()
        {
            HeroProgressionDataCatalog.EnsureLoaded();
            ItemDatabase.EnsureLoaded();
            FoodCraftRecipeSystem.ClearInstanceForTests();
            HeroInventorySystem.ClearInstanceForTests();
            EquipmentIntegrationTestHost.ResetEquipmentAndInventorySingletons();

            _host = new GameObject("FoodCraftRulesHost");
            _host.AddComponent<FoodCraftRecipeSystem>().RegisterInstanceForEditModeTests();
            _host.AddComponent<HeroInventorySystem>().RegisterInstanceForEditModeTests();
        }

        [TearDown]
        public void TearDown()
        {
            FoodCraftRecipeSystem.ClearInstanceForTests();
            HeroInventorySystem.ClearInstanceForTests();
            EquipmentIntegrationTestHost.ResetEquipmentAndInventorySingletons();
            Object.DestroyImmediate(_host);
        }

        [Test]
        public void IsFoodRecipeId_MatchesFdAndFcPrefixes()
        {
            Assert.IsTrue(NpcCraftFoodCraftRecipeRules.IsFoodRecipeId("FD001"));
            Assert.IsTrue(NpcCraftFoodCraftRecipeRules.IsFoodRecipeId("FC-HP02"));
            Assert.IsFalse(NpcCraftFoodCraftRecipeRules.IsFoodRecipeId("W01_SteelSword"));
        }

        [Test]
        public void TryDeliverFoodOutput_GrantsToHeroBagOnly()
        {
            string heroId = HeroProgressionRules.MerchantHeroId;
            HeroInventorySystem.Instance.TryAddItem(heroId, "Salt", 1);
            var recipe = new FoodCraftRecipeJson
            {
                id = "FD-HP02",
                outputItemId = "GrilledChicken",
                outputQty = 1,
                inputs = new[] { new FoodCraftInputJson { itemId = "Salt", qty = 1 } }
            };

            Assert.IsTrue(NpcCraftFoodCraftHeroBagDeliverBridge.TryDeliverFoodOutput(recipe, out string message));
            Assert.IsTrue(message.Contains("hero bag"));
            Assert.GreaterOrEqual(HeroInventorySystem.Instance.CountItem(heroId, "GrilledChicken"), 1);
        }

        [Test]
        public void TryCraftRecipe_Food_DoesNotDeliverToMerchantWhenBagFull()
        {
            string heroId = HeroProgressionRules.MerchantHeroId;
            HeroInventorySystem hero = HeroInventorySystem.Instance;
            EquipmentIntegrationTestHost.AddMerchantInventory(_host);
            InventorySystem merchant = InventorySystem.Instance;

            string[] fillers = { "Salt", "Tomato", "Cucumber", "RedBean", "Grape", "Lettuce", "Apple", "Chili",
                "BellPepper", "Milk", "ChickenMeat", "Pork", "FishMeat", "Honey", "WoodLog", "IronOre",
                "SteelBar", "Crystal", "BrassGear", "SilverOre" };
            for (int i = 0; i < fillers.Length; i++)
            {
                hero.TryAddItem(heroId, fillers[i], 1);
            }

            hero.TryAddItem(heroId, "ChickenMeat", 1);
            hero.TryAddItem(heroId, "Salt", 1);
            merchant.AddItem("ChickenMeat", 5);
            merchant.AddItem("Salt", 5);

            Assert.IsFalse(NpcCraftUnifiedPanelCraftBridge.TryCraftRecipe("FD-HP02", out string message));
            Assert.IsTrue(message.Contains("full") || message.Contains("Could not"));
            Assert.AreEqual(0, merchant.GetCount("GrilledChicken"));
        }
    }
}
