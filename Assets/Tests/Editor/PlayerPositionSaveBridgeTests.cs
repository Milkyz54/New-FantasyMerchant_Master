using FantasyMerchant.Core;
using FantasyMerchant.Map;
using FantasyMerchant.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace FantasyMerchant.Tests.Editor
{
    public sealed class PlayerPositionSaveBridgeTests
    {
        [TearDown]
        public void TearDown()
        {
            PlayerPrefs.DeleteKey(PlayerPositionSaveBridge.PlayerPrefsKey);
            PlayerPositionSaveLoadCoordinatorBridge.ResetForTests();
            PlayerPositionPendingRestoreBridge.ClearPending();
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

        [Test]
        public void GameSaveWireBridge_PopulateCaptureFields_WritesHeroPosition()
        {
            GameObject player = new GameObject("Player");
            player.transform.position = new Vector3(7.5f, -4.25f, 0f);
            PlayerStats stats = player.AddComponent<PlayerStats>();
            PlayerStats.SetRuntimeInstance(stats);

            var file = new GameSaveFile();
            PlayerPositionGameSaveWireBridge.PopulateCaptureFields(file);

            Assert.AreEqual(SceneManager.GetActiveScene().name, file.playerSceneName);
            Assert.AreEqual(7.5f, file.playerWorldX, 0.001f);
            Assert.AreEqual(-4.25f, file.playerWorldY, 0.001f);
            Assert.IsFalse(file.playerInsideProceduralHouse);

            Object.DestroyImmediate(player);
        }

        [Test]
        public void GameSaveWireBridge_ApplyFromSaveFile_WithEmbeddedFields_DoesNotThrow()
        {
            var file = new GameSaveFile
            {
                playerSceneName = "Main",
                playerWorldX = 3f,
                playerWorldY = 2f
            };

            Assert.DoesNotThrow(() => PlayerPositionGameSaveWireBridge.ApplyFromSaveFile(file));
            if (Application.isPlaying)
            {
                Assert.IsTrue(PlayerPositionSaveLoadCoordinatorBridge.WasPostSaveLoadScheduled);
                Assert.IsTrue(PlayerPositionPendingRestoreBridge.HasPending);
            }
        }

        [Test]
        public void PendingRestoreBridge_TryApplyNow_OnMain_WithPlayer_MovesHero()
        {
#if UNITY_EDITOR
            EditorSceneManager.OpenScene("Assets/Scenes/Main.unity", OpenSceneMode.Single);
#endif
            GameObject player = new GameObject("Player");
            player.transform.position = Vector3.zero;
            PlayerStats stats = player.AddComponent<PlayerStats>();
            PlayerStats.SetRuntimeInstance(stats);

            PlayerPositionPendingRestoreBridge.SetPending(
                CityNavContext.MainSceneName,
                new Vector3(9f, -6f, 0f),
                false,
                Vector3.zero);

            Assert.IsTrue(PlayerPositionPendingRestoreBridge.TryApplyNowIfSceneReady());
            Assert.AreEqual(9f, player.transform.position.x, 0.001f);
            Assert.AreEqual(-6f, player.transform.position.y, 0.001f);

            Object.DestroyImmediate(player);
        }
    }
}
