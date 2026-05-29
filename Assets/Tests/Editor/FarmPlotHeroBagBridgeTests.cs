using FantasyMerchant.Farm;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class FarmPlotHeroBagBridgeTests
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
        public void CountItem_ReadsActiveHeroBag()
        {
            HeroInventorySystem inv = HeroInventorySystem.Instance;
            Assert.IsTrue(inv.TryAddItem(HeroProgressionRules.MerchantHeroId, "WateringCan", 1));
            Assert.AreEqual(1, FarmPlotHeroBagBridge.CountItem("WateringCan"));
        }
    }
}
