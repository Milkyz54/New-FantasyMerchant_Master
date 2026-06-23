using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>[5a] §FE-6: farm equipment craft recipes load + input/output validation.</summary>
    public sealed class FarmEquipmentCraftRecipeCatalogTests
    {
        [SetUp]
        public void SetUp()
        {
            FarmEquipmentCraftRecipeCatalog.ResetForTests();
            ItemDatabase.EnsureLoaded();
        }

        [Test]
        public void Fe6_Catalog_LoadsTwentyRecipes()
        {
            FarmEquipmentCraftRecipeCatalog.EnsureLoaded();
            Assert.AreEqual(20, FarmEquipmentCraftRecipeCatalog.GetRecipeIds().Count);
        }

        [Test]
        public void Fe6_RareToolRecipes_MatchSpecOutputs()
        {
            FarmEquipmentCraftRecipeCatalog.EnsureLoaded();
            AssertRecipe("FE-TL-WC02", FarmToolItemDbRules.WateringCanRareId);
            AssertRecipe("FE-TL-FR02", FarmFishingRodItemDbRules.RareRodId);
            AssertRecipe("FE-TL-HO02", FarmToolItemDbRules.HoeRareId);
        }

        [Test]
        public void Fe6_AllRecipes_InputsAndOutputsExistInItemDb()
        {
            FarmEquipmentCraftRecipeCatalog.EnsureLoaded();
            foreach (string id in FarmEquipmentCraftRecipeCatalog.GetRecipeIds())
            {
                Assert.IsTrue(FarmEquipmentCraftRecipeCatalog.TryGetRecipe(id, out FoodCraftRecipeJson recipe), id);
                Assert.IsTrue(ItemDatabase.TryGetItem(recipe.outputItemId, out _), recipe.outputItemId);
                for (int i = 0; i < recipe.inputs.Length; i++)
                {
                    FoodCraftInputJson input = recipe.inputs[i];
                    Assert.IsTrue(ItemDatabase.TryGetItem(input.itemId, out _), id + " input " + input.itemId);
                }
            }
        }

        [Test]
        public void Fe6_GoldenScissors_StillInFoodCraftRecipes()
        {
            FoodCraftRecipeSystem.ClearInstanceForTests();
            var host = new UnityEngine.GameObject("FoodCraftRecipeSystem_test");
            host.AddComponent<FoodCraftRecipeSystem>().RegisterInstanceForEditModeTests();
            Assert.IsTrue(FoodCraftRecipeLookupBridge.TryGetRecipe("CRAFT_GoldenScissors", out FoodCraftRecipeJson recipe));
            Assert.AreEqual("GoldenScissors", recipe.outputItemId);
            FoodCraftRecipeSystem.ClearInstanceForTests();
            UnityEngine.Object.DestroyImmediate(host);
        }

        [Test]
        public void Fe6_FarmRecipeIds_UseFePrefix()
        {
            FarmEquipmentCraftRecipeCatalog.EnsureLoaded();
            foreach (string id in FarmEquipmentCraftRecipeCatalog.GetRecipeIds())
            {
                Assert.IsTrue(NpcCraftFarmEquipmentRecipeRules.IsFarmEquipmentRecipeId(id), id);
            }
        }

        private static void AssertRecipe(string recipeId, string outputItemId)
        {
            Assert.IsTrue(FarmEquipmentCraftRecipeCatalog.TryGetRecipe(recipeId, out FoodCraftRecipeJson recipe));
            Assert.AreEqual(outputItemId, recipe.outputItemId);
        }
    }
}
