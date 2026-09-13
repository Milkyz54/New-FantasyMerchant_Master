using FantasyMerchant.Hero;
using FantasyMerchant.House;
using FantasyMerchant.Inventory;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class HouseWardrobePanelListBridgeTests
    {
        private GameObject _host;

        [SetUp]
        public void SetUp()
        {
            HeroInventorySystem.ClearInstanceForTests();
            WardrobeSystem.ClearInstanceForTests();
            _host = new GameObject("WardrobeListHost");
            _host.AddComponent<HeroInventorySystem>().RegisterInstanceForEditModeTests();
            _host.AddComponent<WardrobeSystem>().RegisterInstanceForEditModeTests();
        }

        [TearDown]
        public void TearDown()
        {
            HeroInventorySystem.ClearInstanceForTests();
            WardrobeSystem.ClearInstanceForTests();
            Object.DestroyImmediate(_host);
        }

        [Test]
        public void CollectRows_ShowsBagAndStoredAfterDeposit()
        {
            string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            HeroInventorySystem hero = HeroInventorySystem.Instance;
            WardrobeSystem wardrobe = WardrobeSystem.Instance;
            Assert.IsTrue(hero.TryAddItem(heroId, "SteelSword", 1));
            Assert.IsTrue(hero.TryAddItem(heroId, "FriedEgg", 2));
            Assert.AreEqual(2, HouseWardrobePanelListBridge.CollectHeroBagRows().Count);

            Assert.IsTrue(HouseWardrobeTransferBridge.TryDepositFromHeroBag("SteelSword", 0, out _));
            Assert.AreEqual(1, HouseWardrobePanelListBridge.CollectHeroBagRows().Count);
            Assert.AreEqual(1, HouseWardrobePanelListBridge.CollectWardrobeRows().Count);
            Assert.AreEqual("SteelSword", HouseWardrobePanelListBridge.CollectWardrobeRows()[0].itemId);
        }
    }
}
