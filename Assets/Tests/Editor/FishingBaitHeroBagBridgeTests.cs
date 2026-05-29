using FantasyMerchant.Farm;
using FantasyMerchant.Fishing;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class FishingBaitHeroBagBridgeTests
    {
        private GameObject _host;

        [SetUp]
        public void SetUp()
        {
            HeroInventorySystem.ClearInstanceForTests();
            _host = new GameObject("HeroInvHost");
            _host.AddComponent<HeroInventorySystem>().RegisterInstanceForEditModeTests();
        }

        [TearDown]
        public void TearDown()
        {
            HeroInventorySystem.ClearInstanceForTests();
            Object.DestroyImmediate(_host);
        }

        [Test]
        public void TryConsumeBait_ReadsFromHeroBag()
        {
            HeroInventorySystem.Instance.TryAddItem(
                HeroProgressionRules.MerchantHeroId,
                FishingBaitUseBridge.BasicBaitId,
                1);
            Assert.IsTrue(FishingBaitUseBridge.TryConsumeBaitForCast(out string used, out _));
            Assert.AreEqual(FishingBaitUseBridge.BasicBaitId, used);
            Assert.AreEqual(0, FishingBaitHeroBagBridge.CountBait(FishingBaitUseBridge.BasicBaitId));
        }
    }
}
