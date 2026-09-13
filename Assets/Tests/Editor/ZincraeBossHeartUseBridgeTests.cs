using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.NPC;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class ZincraeBossHeartUseBridgeTests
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
        public void TryUseBossHeart_UnlocksHeroAndConsumesItem()
        {
            InventorySystem inv = _invHost.GetComponent<InventorySystem>();
            Assert.IsNotNull(inv);
            inv.AddItem(ZincraeBossHeartUseBridge.BossHeartItemId, 1);

            HeroUnlockStateSystem unlock = HeroUnlockStateSystem.Instance;
            Assert.IsNotNull(unlock);
            int unlockedBefore = unlock.UnlockedHeroIds.Count;
            Assert.IsTrue(ZincraeBossHeartUseBridge.TryUseBossHeart(out string msg, successRoll01: 0.01f));
            Assert.Greater(unlock.UnlockedHeroIds.Count, unlockedBefore);
            Assert.AreEqual(0, inv.GetCount(ZincraeBossHeartUseBridge.BossHeartItemId));
            Assert.IsFalse(string.IsNullOrEmpty(msg));
        }

        [Test]
        public void TryUseBossHeart_RejectedWhenFriendshipNotFull()
        {
            _friendshipHost.GetComponent<ZincraeFriendshipSystem>().ApplySavedState(5, false, false);
            InventorySystem inv = _invHost.GetComponent<InventorySystem>();
            inv.AddItem(ZincraeBossHeartUseBridge.BossHeartItemId, 1);
            Assert.IsFalse(ZincraeBossHeartUseBridge.TryUseBossHeart(out _));
            Assert.AreEqual(1, inv.GetCount(ZincraeBossHeartUseBridge.BossHeartItemId));
        }
    }
}
