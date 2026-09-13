using FantasyMerchant.Farm;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class DailySummaryHeroBagSnapshotBridgeTests
    {
        private GameObject _host;

        [SetUp]
        public void SetUp()
        {
            HeroInventorySystem.ClearInstanceForTests();
            _host = new GameObject("HeroInvHost");
            _host.AddComponent<HeroInventorySystem>().RegisterInstanceForEditModeTests();
            DailySummaryHeroBagSnapshotBridge.CaptureDayStart();
        }

        [TearDown]
        public void TearDown()
        {
            HeroInventorySystem.ClearInstanceForTests();
            Object.DestroyImmediate(_host);
        }

        [Test]
        public void GetDeltaSinceCapture_CountsHeroBagGrowth()
        {
            HeroInventorySystem.Instance.TryAddItem(HeroProgressionRules.MerchantHeroId, "Cucumber", 3);
            Assert.AreEqual(3, DailySummaryHeroBagSnapshotBridge.GetDeltaSinceCapture());
        }
    }
}
