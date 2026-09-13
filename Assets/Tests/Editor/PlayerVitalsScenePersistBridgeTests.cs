using FantasyMerchant.Player;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class PlayerVitalsScenePersistBridgeTests
    {
        [TearDown]
        public void TearDown()
        {
            PlayerVitalsScenePersistBridge.ClearSnapshotForTests();
            Object.DestroyImmediate(_playerGo);
        }

        private GameObject _playerGo;

        [Test]
        public void CaptureBeforeLoad_PreservesLowVitalsInSnapshot()
        {
            _playerGo = new GameObject("Player");
            _playerGo.tag = "Player";
            PlayerStats stats = _playerGo.AddComponent<PlayerStats>();
            PlayerStats.SetRuntimeInstance(stats);
            stats.ApplyRuntimeVitals(72f, 18f, 100f, 100f);

            PlayerVitalsScenePersistBridge.CaptureActivePlayerBeforeSceneLoad();
            PlayerVitalsPersistSnapshot snap = PlayerVitalsScenePersistBridge.PeekSnapshotForTests();

            Assert.IsTrue(snap.valid);
            Assert.AreEqual(72f, snap.currentHp);
            Assert.AreEqual(18f, snap.currentStamina);
        }
    }
}
