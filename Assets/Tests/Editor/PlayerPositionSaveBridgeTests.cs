using FantasyMerchant.Core;
using FantasyMerchant.Map;
using FantasyMerchant.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class PlayerPositionSaveBridgeTests
    {
        [TearDown]
        public void TearDown()
        {
            PlayerPrefs.DeleteKey(PlayerPositionSaveBridge.PlayerPrefsKey);
        }

        [Test]
        public void CaptureAndSave_WithPlayer_WritesSceneAndPosition()
        {
            GameObject player = new GameObject("Player");
            player.transform.position = new Vector3(12.5f, -3.25f, 0f);
            PlayerStats stats = player.AddComponent<PlayerStats>();
            PlayerStats.SetRuntimeInstance(stats);

            PlayerPositionSaveBridge.CaptureAndSave();

            Assert.IsTrue(PlayerPositionSaveBridge.TryLoad(
                out string sceneName,
                out Vector3 pos,
                out bool insideHouse,
                out Vector3 mainReturn));

            Assert.AreEqual(SceneManager.GetActiveScene().name, sceneName);
            Assert.AreEqual(12.5f, pos.x, 0.001f);
            Assert.AreEqual(-3.25f, pos.y, 0.001f);
            Assert.IsFalse(insideHouse);
            Assert.AreEqual(Vector3.zero, mainReturn);

            Object.DestroyImmediate(player);
        }

        [Test]
        public void IsSceneInBuildSettings_Main_IsTrue()
        {
            Assert.IsTrue(PlayerPositionSaveBridge.IsSceneInBuildSettings(CityNavContext.MainSceneName));
        }

        [Test]
        public void TryLoad_WhenMissing_ReturnsFalse()
        {
            Assert.IsFalse(PlayerPositionSaveBridge.TryLoad(
                out _,
                out _,
                out _,
                out _));
        }
    }
}
