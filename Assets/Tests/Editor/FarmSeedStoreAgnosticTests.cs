using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using FantasyMerchant.Inventory;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// §11.3 — the farm used to ask one store whether the player had something, and then tell them
    /// they had none. A seed bought at a shop goes to the hero bag; FarmPanel read the main store;
    /// FarmPlotHeroBagBridge read the bag. Either path could be looking at the wrong one, and the
    /// player was told "no seed" with the seed in the game.
    ///
    /// FarmPlotHeroBagBridge.CountItem is the farm's single question about stock — around twenty call
    /// sites ask it before refusing to plant, equip, feed or harvest — so these cover the main-store
    /// half, which is the half that used to read as zero. The hero-bag half needs an active hero and
    /// is exercised in play.
    /// </summary>
    public class FarmSeedStoreAgnosticTests
    {
        private const string SeedId = "TomatoSeed";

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
        public void CountItem_SeesSeedsHeldInTheMainStore()
        {
            InventorySystem.Instance.AddItem(SeedId, 3);

            Assert.AreEqual(
                3,
                FarmPlotHeroBagBridge.CountItem(SeedId),
                "The farm asked the bag only, so a main-store seed read as zero.");
        }

        [Test]
        public void TryRemoveSeed_TakesASeedFromWhicheverStoreHasIt()
        {
            InventorySystem.Instance.AddItem(SeedId, 2);

            Assert.IsTrue(FarmPlotHeroBagBridge.TryRemoveSeed(SeedId));
            Assert.AreEqual(1, FarmPlotHeroBagBridge.CountItem(SeedId));
        }

        [Test]
        public void TryRemoveSeed_TakesNothingWhenThereIsNone()
        {
            Assert.IsFalse(FarmPlotHeroBagBridge.TryRemoveSeed(SeedId));
            Assert.AreEqual(0, FarmPlotHeroBagBridge.CountItem(SeedId));
        }

        [Test]
        public void CountItem_AgreesWithTheGateway()
        {
            // One answer, not two: the farm must not disagree with the gateway about what is held.
            InventorySystem.Instance.AddItem(SeedId, 5);

            Assert.AreEqual(
                InventoryGateway.CountTotal(SeedId),
                FarmPlotHeroBagBridge.CountItem(SeedId));
        }

        [Test]
        public void CountingAndRemovingMustAgree_OrBaitIsFree()
        {
            // FishingBaitUseBridge counts bait, removes it, and ignores whether the removal worked.
            // If counting saw both stores while removing saw only the bag, bait bought into the main
            // store would be counted, survive the removal and still grant the cast - every cast.
            InventorySystem.Instance.AddItem("NolandBaitBasic", 1);

            Assert.AreEqual(1, FarmPlotHeroBagBridge.CountItem("NolandBaitBasic"));
            Assert.IsTrue(
                FarmPlotHeroBagBridge.TryRemoveItem("NolandBaitBasic", 1),
                "Anything CountItem can see, TryRemoveItem must be able to take.");
            Assert.AreEqual(0, FarmPlotHeroBagBridge.CountItem("NolandBaitBasic"));
        }

        [Test]
        public void BlanksAreStillRejected()
        {
            Assert.AreEqual(0, FarmPlotHeroBagBridge.CountItem(null));
            Assert.AreEqual(0, FarmPlotHeroBagBridge.CountItem("   "));
            Assert.IsFalse(FarmPlotHeroBagBridge.TryRemoveSeed(null));
        }
    }
}
