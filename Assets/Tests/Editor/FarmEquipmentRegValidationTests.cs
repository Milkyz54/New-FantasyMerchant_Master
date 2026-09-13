using FantasyMerchant.City;
using FantasyMerchant.Economy;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>[5a] §REG: cross-gate validation before OFFICIAL CLOSE.</summary>
    public sealed class FarmEquipmentRegValidationTests
    {
        [SetUp]
        public void SetUp()
        {
            FarmEquipmentCraftRecipeCatalog.ResetForTests();
            FoodCraftRecipeSystem.ClearInstanceForTests();
            ItemDatabase.EnsureLoaded();
            BuildingDataCatalog.EnsureLoaded();
        }

        [TearDown]
        public void TearDown()
        {
            FoodCraftRecipeSystem.ClearInstanceForTests();
        }

        [Test]
        public void Reg_FarmEquipmentJsonCatalogs_LoadWithoutError()
        {
            FarmEquipmentCraftRecipeCatalog.EnsureLoaded();
            Assert.AreEqual(20, FarmEquipmentCraftRecipeCatalog.GetRecipeIds().Count);

            var host = new GameObject("FoodCraftHost");
            host.AddComponent<FoodCraftRecipeSystem>().RegisterInstanceForEditModeTests();
            Assert.IsTrue(FoodCraftRecipeLookupBridge.TryGetRecipe("FD-HP01", out _));
            Object.DestroyImmediate(host);
        }

        [Test]
        public void Reg_AllFarmEquipmentRecipes_HaveValidItemRefs()
        {
            FarmEquipmentCraftRecipeCatalog.EnsureLoaded();
            foreach (string id in FarmEquipmentCraftRecipeCatalog.GetRecipeIds())
            {
                Assert.IsTrue(FarmEquipmentCraftRecipeCatalog.TryGetRecipe(id, out FoodCraftRecipeJson recipe), id);
                Assert.IsTrue(ItemDatabase.TryGetItem(recipe.outputItemId, out _), id + " output");
                for (int i = 0; i < recipe.inputs.Length; i++)
                {
                    Assert.IsTrue(ItemDatabase.TryGetItem(recipe.inputs[i].itemId, out _), id + " input");
                }
            }
        }

        [Test]
        public void Reg_LegacyMineralsAndDeprecatedItems_Preserved()
        {
            foreach (string id in new[] { "IronOre", "WoodLog", "WateringCan", "AutoWateringCan" })
            {
                Assert.IsTrue(ItemDatabase.TryGetItem(id, out _), id);
            }

            Assert.IsTrue(ItemDatabase.TryGetItem("AutoWateringCan", out ItemDbEntry deprecated));
            StringAssert.Contains("[Deprecated]", deprecated.nameEn);
            Assert.IsTrue(BuildingDataCatalog.TryGetBuilding("FP001", out BuildingEntryJson fp));
            Assert.AreEqual(0, fp.npcBuyPrice);
        }

        [Test]
        public void Reg_FdHp01_UsesCatchFishCommon_NotFishMeat()
        {
            var host = new GameObject("FoodCraftHost");
            host.AddComponent<FoodCraftRecipeSystem>().RegisterInstanceForEditModeTests();
            Assert.IsTrue(FoodCraftRecipeLookupBridge.TryGetRecipe("FD-HP01", out FoodCraftRecipeJson recipe));
            Assert.AreEqual("CatchFishCommon", recipe.inputs[0].itemId);
            Assert.IsFalse(FoodCraftRecipeLookupBridge.TryGetRecipe("T01_AutoWater", out _));
            Object.DestroyImmediate(host);
        }
    }
}
