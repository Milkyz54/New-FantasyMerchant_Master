using FantasyMerchant.Economy;
using FantasyMerchant.Inventory;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// The same item reaches the player through two paths into two different stores — seeds via
    /// FarmPanel and FarmPlotHeroBagBridge, fish via FishingSystem and FishingCatchHeroBagBridge —
    /// and nothing in the codebase added the two stores together. So "do you have this?" really meant
    /// "do you have this in the store I happened to check", and a consumer could tell the player they
    /// had no seeds while the seeds were on screen.
    ///
    /// CountTotal and TryRemoveAnywhere are what make that split harmless without rewriting the 136
    /// direct call sites. These cover the main-store side and the all-or-nothing contract; the
    /// hero-bag half needs an active hero, so it is exercised in play.
    /// </summary>
    public class InventoryGatewayAnywhereTests
    {
        private GameObject mainStoreGo;

        [SetUp]
        public void SetUp()
        {
            mainStoreGo = new GameObject(nameof(InventorySystem));
            InventorySystem main = mainStoreGo.AddComponent<InventorySystem>();
            main.Initialize();
        }

        [TearDown]
        public void TearDown()
        {
            if (mainStoreGo != null)
            {
                Object.DestroyImmediate(mainStoreGo);
            }
        }

        [Test]
        public void CountTotal_SeesWhatIsInTheMainStore()
        {
            // Honey is animal_product, traced to the main store (AnimalFarmSystem).
            InventorySystem.Instance.AddItem("Honey", 3);

            Assert.AreEqual(3, InventoryGateway.CountTotal("Honey"));
        }

        [Test]
        public void CountTotal_IsZeroForNothingAndForBlanks()
        {
            Assert.AreEqual(0, InventoryGateway.CountTotal("Honey"));
            Assert.AreEqual(0, InventoryGateway.CountTotal(null));
            Assert.AreEqual(0, InventoryGateway.CountTotal("   "));
        }

        [Test]
        public void RemoveAnywhere_TakesFromWhereverTheItemIs()
        {
            InventorySystem.Instance.AddItem("Honey", 5);

            Assert.IsTrue(InventoryGateway.TryRemoveAnywhere("Honey", 2));
            Assert.AreEqual(3, InventoryGateway.CountTotal("Honey"));
        }

        [Test]
        public void RemoveAnywhere_TakesNothingWhenTheTotalIsShort()
        {
            InventorySystem.Instance.AddItem("Honey", 2);

            Assert.IsFalse(
                InventoryGateway.TryRemoveAnywhere("Honey", 5),
                "All-or-nothing: a short total must not leave the player part-charged.");
            Assert.AreEqual(2, InventoryGateway.CountTotal("Honey"), "Nothing may be taken on failure.");
        }

        [Test]
        public void RemoveAnywhere_RejectsBlanksAndNonPositiveAmounts()
        {
            InventorySystem.Instance.AddItem("Honey", 5);

            Assert.IsFalse(InventoryGateway.TryRemoveAnywhere(null, 1));
            Assert.IsFalse(InventoryGateway.TryRemoveAnywhere("Honey", 0));
            Assert.IsFalse(InventoryGateway.TryRemoveAnywhere("Honey", -4));
            Assert.AreEqual(5, InventoryGateway.CountTotal("Honey"));
        }

        [Test]
        public void TwoPathItems_AreTakenThroughAnywhere_NotThroughTheirCategoryRow()
        {
            // FlowerFeed is animal_feed, whose category row says main store - and that row is right
            // about the barn's own stock. But feed bought at a shop is in the hero bag
            // (NpcShopSystem:58), which is where the owner found it in play. A consumer that trusted
            // the row alone would tell the player they have no feed while the feed is on screen.
            InventorySystem.Instance.AddItem("FlowerFeed", 2);

            Assert.AreEqual(
                InventoryOwner.Main,
                InventoryGateway.ResolveOwner("FlowerFeed"),
                "The category row still owns feed in bulk...");

            Assert.AreEqual(
                InventoryOwner.HeroBag,
                InventoryOwnershipRules.ResolveOwnerForShopPurchase(),
                "...while a bought one is in the bag, so neither store alone is the answer.");

            Assert.IsTrue(InventoryGateway.TryRemoveAnywhere("FlowerFeed", 2));
            Assert.AreEqual(0, InventoryGateway.CountTotal("FlowerFeed"));
        }

        [Test]
        public void Furniture_IsNotTakenFromTheOtherStores()
        {
            // farm_decoration belongs to HouseDecorationSystem, which keeps its own inventory and its
            // own save. Reaching into the other stores for it would be the wrong answer, not a fallback.
            Assert.AreEqual(
                InventoryOwner.HouseDecoration,
                InventoryGateway.ResolveOwner("FarmDecoSp01"));
            Assert.IsFalse(InventoryGateway.TryRemoveAnywhere("FarmDecoSp01", 1));
        }
    }
}
