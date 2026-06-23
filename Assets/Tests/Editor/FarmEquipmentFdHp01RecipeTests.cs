using FantasyMerchant.Economy;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>[5a] §FE-7: FD-HP01 grilled fish uses farm catch fish (FI-CM01).</summary>
    public sealed class FarmEquipmentFdHp01RecipeTests
    {
        [SetUp]
        public void SetUp()
        {
            FoodCraftRecipeSystem.ClearInstanceForTests();
            FoodCraftBuffRecipeCatalog.ClearForTests();
            ItemDatabase.EnsureLoaded();
        }

        [TearDown]
        public void TearDown()
        {
            FoodCraftRecipeSystem.ClearInstanceForTests();
            FoodCraftBuffRecipeCatalog.ClearForTests();
        }

        [Test]
        public void Fe7_FdHp01_UsesCatchFishCommon()
        {
            var host = new UnityEngine.GameObject("FoodCraftHost");
            host.AddComponent<FoodCraftRecipeSystem>().RegisterInstanceForEditModeTests();

            Assert.IsTrue(FoodCraftRecipeLookupBridge.TryGetRecipe("FD-HP01", out FoodCraftRecipeJson recipe));
            Assert.AreEqual("GrilledFish", recipe.outputItemId);
            Assert.AreEqual(2, recipe.inputs.Length);
            Assert.AreEqual("CatchFishCommon", recipe.inputs[0].itemId);
            Assert.AreEqual(1, recipe.inputs[0].qty);
            Assert.AreEqual("Salt", recipe.inputs[1].itemId);

            UnityEngine.Object.DestroyImmediate(host);
        }

        [Test]
        public void Fe7_FcHp01_BuffMirror_UsesCatchFishCommon()
        {
            FoodCraftBuffRecipeCatalog.EnsureLoaded();
            Assert.IsTrue(FoodCraftBuffRecipeCatalog.TryGetRecipe("FC-HP01", out FoodCraftRecipeJson recipe));
            Assert.AreEqual("CatchFishCommon", recipe.inputs[0].itemId);
        }

        [Test]
        public void Fe7_CatchFishCommon_ExistsInItemDb()
        {
            Assert.IsTrue(ItemDatabase.TryGetItem("CatchFishCommon", out ItemDbEntry entry));
            Assert.AreEqual("FI-CM01", entry.docId);
        }
    }
}
