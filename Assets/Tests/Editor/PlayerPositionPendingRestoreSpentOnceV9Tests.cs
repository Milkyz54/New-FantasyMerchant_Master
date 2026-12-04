using FantasyMerchant.Core;
using FantasyMerchant.Map;
using FantasyMerchant.Player;
using NUnit.Framework;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// V9 §9.2 playtest round 5 — warping to the commerce hub and coming back teleported the hero into
    /// the bedroom, no matter how long ago they had walked out of the house.
    ///
    /// <para>The restore itself was right; its lifetime was not. Sleeping is done in bed, so the save
    /// records <c>playerInsideProceduralHouse = true</c>, and at load the hero is correctly put back
    /// there. But <see cref="PlayerPositionPendingRestoreBridge.TryApplyNowIfSceneReady"/> never cleared
    /// the pending flag once it had applied it, and
    /// <see cref="FantasyMerchant.Farm.WorldFarmTileSaveBridge"/> calls straight back into it every time
    /// Main is reloaded - which is exactly the commerce-hub and forest warp path, since that is where
    /// the farm tiles are stashed and restored. So a restore captured hours earlier fired again, with
    /// its stale "asleep in bed" flag, and dragged the hero back indoors.</para>
    ///
    /// <para>These tests are about the lifetime, not the teleport: a pending restore must be spent by
    /// the apply that consumes it, and a call that could not apply it must leave it armed.</para>
    /// </summary>
    public sealed class PlayerPositionPendingRestoreSpentOnceV9Tests
    {
        private GameObject player;

        [SetUp]
        public void SetUp()
        {
            PlayerPositionPendingRestoreBridge.ClearPending();
        }

        [TearDown]
        public void TearDown()
        {
            PlayerPositionPendingRestoreBridge.ClearPending();
            if (player != null)
            {
                Object.DestroyImmediate(player);
                player = null;
            }
        }

        /// <summary>
        /// The bug as the owner hit it: load a save taken in bed, leave the house, warp out, come back.
        /// The second call is the one WorldFarmTileSaveBridge makes on the way back into Main, and it
        /// has to find nothing left to do.
        /// </summary>
        [Test]
        public void ReturningToMain_CannotReapplyTheBedroomRestore()
        {
            OpenMain();
            PlayerPositionPendingRestoreBridge.SetPending(
                CityNavContext.MainSceneName,
                new Vector3(4f, 3f, 0f),
                true,
                new Vector3(1f, 1f, 0f));

            Assert.IsTrue(
                PlayerPositionPendingRestoreBridge.TryApplyNowIfSceneReady(),
                "The restore from the save file should be applied once, at load.");
            Assert.IsFalse(
                PlayerPositionPendingRestoreBridge.HasPending,
                "An applied restore is spent. Left armed, it re-fires on every return to Main.");
            Assert.IsFalse(
                PlayerPositionPendingRestoreBridge.TryApplyNowIfSceneReady(),
                "Coming back from the commerce hub must not replay the save-time house restore.");
        }

        /// <summary>The ordinary outdoor restore has the same lifetime; nothing special about the house.</summary>
        [Test]
        public void AnOutdoorMainRestore_IsAlsoSpentByItsApply()
        {
            OpenMain();
            player = new GameObject("Player");
            PlayerStats stats = player.AddComponent<PlayerStats>();
            PlayerStats.SetRuntimeInstance(stats);

            PlayerPositionPendingRestoreBridge.SetPending(
                CityNavContext.MainSceneName,
                new Vector3(9f, -6f, 0f),
                false,
                Vector3.zero);

            Assert.IsTrue(PlayerPositionPendingRestoreBridge.TryApplyNowIfSceneReady());
            Assert.AreEqual(9f, player.transform.position.x, 0.001f, "The restore still has to move the hero.");
            Assert.IsFalse(PlayerPositionPendingRestoreBridge.HasPending);
            Assert.IsFalse(PlayerPositionPendingRestoreBridge.TryApplyNowIfSceneReady());
        }

        /// <summary>
        /// The other half of the contract. Clearing on apply must not become clearing on every call:
        /// a restore for a scene that has not loaded yet is why the bridge exists at all, and it has
        /// to survive until that scene arrives.
        /// </summary>
        [Test]
        public void ARestoreForASceneThatIsNotLoadedYet_StaysArmed()
        {
            OpenMain();
            PlayerPositionPendingRestoreBridge.SetPending(
                "CityIndoor",
                new Vector3(2f, 2f, 0f),
                false,
                Vector3.zero);

            Assert.IsFalse(
                PlayerPositionPendingRestoreBridge.TryApplyNowIfSceneReady(),
                "Main is the active scene, so a CityIndoor restore cannot be applied yet.");
            Assert.IsTrue(
                PlayerPositionPendingRestoreBridge.HasPending,
                "It must wait for its own scene instead of being thrown away.");
        }

        /// <summary>A cleared restore is gone for good, so a later warp home cannot resurrect it.</summary>
        [Test]
        public void ClearedPending_StaysCleared()
        {
            OpenMain();
            PlayerPositionPendingRestoreBridge.SetPending(
                CityNavContext.MainSceneName,
                new Vector3(5f, 5f, 0f),
                true,
                Vector3.zero);
            PlayerPositionPendingRestoreBridge.ClearPending();

            Assert.IsFalse(PlayerPositionPendingRestoreBridge.HasPending);
            Assert.IsFalse(PlayerPositionPendingRestoreBridge.TryApplyNowIfSceneReady());
        }

        private static void OpenMain()
        {
#if UNITY_EDITOR
            EditorSceneManager.OpenScene("Assets/Scenes/Main.unity", OpenSceneMode.Single);
#endif
        }
    }
}
