using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// Guards HeroInventoryNpcShopGrantBridge: a grant must route into the active hero bag
    /// (HeroInventorySystem), and only valid item ids may be accepted. Written for the old F8
    /// TestItemGranter, which has since been deleted — the bridge it covers is shop code that
    /// is still live, so these cases stay.
    /// </summary>
    public sealed class TestItemGranterHeroBagGrantTests
    {
        [TearDown]
        public void TearDown()
        {
            HeroInventorySystem.ClearInstanceForTests();
            Object.DestroyImmediate(GameObject.Find("HeroInvHost"));
        }

        [Test]
        public void GrantToActiveHero_RoutesCorrectedIdsIntoHeroBag()
        {
            HeroInventorySystem heroInv = CreateHeroInventory();
            string heroId = HeroProgressionRules.MerchantHeroId;

            Assert.IsTrue(HeroInventoryNpcShopGrantBridge.TryGrantToActiveHero("FishMeat", 3));
            Assert.IsTrue(HeroInventoryNpcShopGrantBridge.TryGrantToActiveHero("Chili", 5));
            Assert.IsTrue(HeroInventoryNpcShopGrantBridge.TryGrantToActiveHero("ChickenMeat", 5));

            Assert.AreEqual(3, heroInv.CountItem(heroId, "FishMeat"));
            Assert.AreEqual(5, heroInv.CountItem(heroId, "Chili"));
            Assert.AreEqual(5, heroInv.CountItem(heroId, "ChickenMeat"));
        }

        [Test]
        public void LegacyInvalidIds_AreRejectedByHeroBag()
        {
            CreateHeroInventory();

            Assert.IsFalse(HeroInventoryNpcShopGrantBridge.TryGrantToActiveHero("Bread", 5));
            Assert.IsFalse(HeroInventoryNpcShopGrantBridge.TryGrantToActiveHero("Fish", 3));
            Assert.IsFalse(HeroInventoryNpcShopGrantBridge.TryGrantToActiveHero("ChiliPepper", 5));
        }

        private static HeroInventorySystem CreateHeroInventory()
        {
            GameObject go = new GameObject("HeroInvHost");
            HeroInventorySystem heroInv = go.AddComponent<HeroInventorySystem>();
            heroInv.RegisterInstanceForEditModeTests();
            return heroInv;
        }
    }
}
