using FantasyMerchant.Hero;
using FantasyMerchant.House;
using FantasyMerchant.Inventory;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class HouseWardrobeTransferBridgeTests
    {
        private GameObject _host;

        [SetUp]
        public void SetUp()
        {
            HeroInventorySystem.ClearInstanceForTests();
            WardrobeSystem.ClearInstanceForTests();
            _host = new GameObject("WardrobeTransferHost");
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
        public void DepositThenWithdraw_RoundTripsSteelSword()
        {
            string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            HeroInventorySystem hero = HeroInventorySystem.Instance;
            Assert.IsTrue(hero.TryAddItem(heroId, "SteelSword", 1));
            Assert.IsTrue(HouseWardrobeTransferBridge.TryDepositFromHeroBag("SteelSword", 0, out _));
            Assert.AreEqual(0, hero.CountItem(heroId, "SteelSword"));
            Assert.IsTrue(HouseWardrobeTransferBridge.TryWithdrawToHeroBag("SteelSword", 0, out _));
            Assert.AreEqual(1, hero.CountItem(heroId, "SteelSword"));
        }
    }
}
