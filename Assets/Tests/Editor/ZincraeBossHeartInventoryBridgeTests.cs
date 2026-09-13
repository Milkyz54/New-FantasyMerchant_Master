using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using FantasyMerchant.NPC;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class ZincraeBossHeartInventoryBridgeTests
    {
        private GameObject _heroInvHost;
        private GameObject _unlockHost;

        [SetUp]
        public void SetUp()
        {
            HeroProgressionDataCatalog.EnsureLoaded();
            HeroUnlockStateSystem.ClearInstanceForTests();

            _unlockHost = new GameObject("UnlockTest");
            _unlockHost.AddComponent<HeroUnlockStateSystem>().ResetRuntimeForTests();

            _heroInvHost = new GameObject("HeroInvTest");
            HeroInventorySystem heroInv = _heroInvHost.AddComponent<HeroInventorySystem>();
            heroInv.RegisterInstanceForEditModeTests();
        }

        [TearDown]
        public void TearDown()
        {
            HeroUnlockStateSystem.ClearInstanceForTests();
            HeroInventorySystem.ClearInstanceForTests();
            if (_unlockHost != null)
            {
                Object.DestroyImmediate(_unlockHost);
            }

            if (_heroInvHost != null)
            {
                Object.DestroyImmediate(_heroInvHost);
            }
        }

        [Test]
        public void TryConsumeOne_RemovesFromActiveHeroBag()
        {
            HeroInventorySystem heroInv = _heroInvHost.GetComponent<HeroInventorySystem>();
            Assert.IsTrue(heroInv.TryAddItem(HeroProgressionRules.MerchantHeroId, ZincraeBossHeartUseBridge.BossHeartItemId, 2));
            Assert.AreEqual(2, ZincraeBossHeartInventoryBridge.GetAvailableCount());
            Assert.IsTrue(ZincraeBossHeartInventoryBridge.TryConsumeOne());
            Assert.AreEqual(1, ZincraeBossHeartInventoryBridge.GetAvailableCount());
        }
    }
}
