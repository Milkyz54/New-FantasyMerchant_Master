using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class FoodCraftBuffRecipeCatalogTests
    {
        [SetUp]
        public void SetUp()
        {
            FoodCraftBuffRecipeCatalog.ClearForTests();
        }

        [Test]
        public void EnsureLoaded_LoadsFortyBuffRecipes()
        {
            FoodCraftBuffRecipeCatalog.EnsureLoaded();
            Assert.GreaterOrEqual(FoodCraftBuffRecipeCatalog.Count, 40);
        }

        [Test]
        public void TryGetRecipe_FcHp02_MapsToGrilledChicken()
        {
            FoodCraftBuffRecipeCatalog.EnsureLoaded();
            Assert.IsTrue(FoodCraftBuffRecipeCatalog.TryGetRecipe("FC-HP02", out FoodCraftRecipeJson recipe));
            Assert.AreEqual("GrilledChicken", recipe.outputItemId);
        }

        [Test]
        public void LookupBridge_IncludesBuffAndLegacyFoodIds()
        {
            FoodCraftRecipeSystem.ClearInstanceForTests();
            var host = new UnityEngine.GameObject("FoodCraftHost");
            host.AddComponent<FoodCraftRecipeSystem>().RegisterInstanceForEditModeTests();
            FoodCraftBuffRecipeCatalog.ClearForTests();
            FoodCraftBuffRecipeCatalog.EnsureLoaded();

            Assert.IsTrue(FoodCraftRecipeLookupBridge.TryGetRecipe("FC-ATK01", out _));
            Assert.IsTrue(FoodCraftRecipeLookupBridge.TryGetRecipe("FD-HP01", out _));
            Assert.IsTrue(NpcCraftFoodCraftRecipeRules.IsFoodRecipeId("FC-CB05"));

            UnityEngine.Object.DestroyImmediate(host);
            FoodCraftRecipeSystem.ClearInstanceForTests();
        }
    }
}
