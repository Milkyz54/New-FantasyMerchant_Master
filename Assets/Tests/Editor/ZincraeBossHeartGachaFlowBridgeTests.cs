using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using FantasyMerchant.NPC;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class ZincraeBossHeartGachaFlowBridgeTests
    {
        private GameObject _unlockHost;
        private GameObject _friendshipHost;
        private GameObject _invHost;

        [SetUp]
        public void SetUp()
        {
            HeroProgressionDataCatalog.EnsureLoaded();
            ItemDatabase.EnsureLoaded();
            HeroUnlockStateSystem.ClearInstanceForTests();
            ZincraeFriendshipSystem.ClearInstanceForTests();
            ZincraeBossHeartVisitRollBridge.ResetForTests();

            _unlockHost = new GameObject("UnlockTest");
            _unlockHost.AddComponent<HeroUnlockStateSystem>().ResetRuntimeForTests();

            _friendshipHost = new GameObject("FriendshipTest");
            ZincraeFriendshipSystem friendship = _friendshipHost.AddComponent<ZincraeFriendshipSystem>();
            friendship.RegisterInstanceForEditModeTests();
            friendship.ApplySavedState(10, true, true);

            _invHost = new GameObject("InvTest");
            InventorySystem inv = _invHost.AddComponent<InventorySystem>();
            inv.Initialize();
            inv.AddItem(ZincraeBossHeartUseBridge.BossHeartItemId, 5);

            ZincraeBossHeartVisitRollBridge.BeginZincraeVisit();
        }

        [TearDown]
        public void TearDown()
        {
            ZincraeBossHeartVisitRollBridge.ResetForTests();
            HeroUnlockStateSystem.ClearInstanceForTests();
            ZincraeFriendshipSystem.ClearInstanceForTests();
            if (_unlockHost != null)
            {
                Object.DestroyImmediate(_unlockHost);
            }

            if (_friendshipHost != null)
            {
                Object.DestroyImmediate(_friendshipHost);
            }

            if (_invHost != null)
            {
                Object.DestroyImmediate(_invHost);
            }
        }

        [Test]
        public void TryRoll_ConsumesBossHeart_OnFailedThirtyPercentRoll()
        {
            InventorySystem inv = _invHost.GetComponent<InventorySystem>();
            HeroUnlockStateSystem unlock = HeroUnlockStateSystem.Instance;
            int unlockedBefore = unlock.UnlockedHeroIds.Count;
            int heartsBefore = inv.GetCount(ZincraeBossHeartUseBridge.BossHeartItemId);

            bool ok = ZincraeBossHeartGachaFlowBridge.TryRollBossHeartGacha(
                out _,
                out bool consumed,
                0.99f);

            Assert.IsFalse(ok);
            Assert.IsTrue(consumed);
            Assert.AreEqual(unlockedBefore, unlock.UnlockedHeroIds.Count);
            Assert.AreEqual(heartsBefore - 1, inv.GetCount(ZincraeBossHeartUseBridge.BossHeartItemId));
            Assert.AreEqual(1, ZincraeBossHeartVisitRollBridge.RollsUsedThisVisit);
        }

        [Test]
        public void TryRoll_UnlocksHero_OnSuccessfulThirtyPercentRoll()
        {
            HeroUnlockStateSystem unlock = HeroUnlockStateSystem.Instance;
            int unlockedBefore = unlock.UnlockedHeroIds.Count;

            bool ok = ZincraeBossHeartGachaFlowBridge.TryRollBossHeartGacha(
                out string told,
                out bool consumed,
                0.01f);

            Assert.IsTrue(ok);
            Assert.IsTrue(consumed);
            Assert.That(told, Does.Not.Match(@"HR\d"), "names, not codes (owner, 2026-12-26)");
            Assert.Greater(unlock.UnlockedHeroIds.Count, unlockedBefore);
        }

        [Test]
        public void TryRoll_BlocksFourthAttempt()
        {
            for (int i = 0; i < 3; i++)
            {
                ZincraeBossHeartGachaFlowBridge.TryRollBossHeartGacha(out _, out _, 0.99f);
            }

            bool ok = ZincraeBossHeartGachaFlowBridge.TryRollBossHeartGacha(
                out string msg,
                out bool consumed,
                0.01f);

            Assert.IsFalse(ok);
            Assert.IsFalse(consumed);
            Assert.IsTrue(msg.Contains("3"));
        }
    }
}
