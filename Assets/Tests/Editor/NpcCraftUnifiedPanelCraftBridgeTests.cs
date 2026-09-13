using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using FantasyMerchant.Tests.Editor;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class NpcCraftUnifiedPanelCraftBridgeTests
    {
        private GameObject _host;

        [SetUp]
        public void SetUp()
        {
            HeroProgressionDataCatalog.ResetForTests();
            HeroInventorySystem.ClearInstanceForTests();
            WardrobeSystem.ClearInstanceForTests();
            FoodCraftRecipeSystem.ClearInstanceForTests();
            EquipmentIntegrationTestHost.ResetEquipmentAndInventorySingletons();

            _host = new GameObject("CraftBridgeHost");
            _host.AddComponent<FoodCraftRecipeSystem>().RegisterInstanceForEditModeTests();
            _host.AddComponent<HeroInventorySystem>().RegisterInstanceForEditModeTests();
            _host.AddComponent<WardrobeSystem>().RegisterInstanceForEditModeTests();
            InventorySystem inv = _host.AddComponent<InventorySystem>();
            inv.Initialize();
        }

        [TearDown]
        public void TearDown()
        {
            HeroInventorySystem.ClearInstanceForTests();
            WardrobeSystem.ClearInstanceForTests();
            FoodCraftRecipeSystem.ClearInstanceForTests();
            EquipmentIntegrationTestHost.ResetEquipmentAndInventorySingletons();
            Object.DestroyImmediate(_host);
        }

        [Test]
        public void TryCraftRecipe_SteelSword_FromHeroBagMaterials_DepositsHeroBag()
        {
            string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            HeroInventorySystem hero = HeroInventorySystem.Instance;
            Assert.IsTrue(hero.TryAddItem(heroId, "SteelBar", 2));
            Assert.IsTrue(hero.TryAddItem(heroId, "WoodLog", 1));

            Assert.IsTrue(
                NpcCraftUnifiedPanelCraftBridge.TryCraftRecipe("W01_SteelSword", out string message),
                message);
            Assert.IsTrue(message.Contains("hero bag", System.StringComparison.OrdinalIgnoreCase));
            Assert.AreEqual(1, hero.CountItem(heroId, "SteelSword"));
        }
    }
}
