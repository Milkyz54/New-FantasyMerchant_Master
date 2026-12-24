#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.House;
using FantasyMerchant.Map;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>Nothing jerks at a warp, a change of zone or a door: the long frames lie behind a shut curtain (owner, 2026-12-25).</summary>
    public sealed class SceneCurtainPlayModeTests
    {
        [DefaultExecutionOrder(32001)]
        private sealed class Watcher : MonoBehaviour
        {
            public readonly List<(string scene, float shut, bool still, float seconds, Vector2 hero)> frames = new();

            private void LateUpdate()
            {
                PlayerStats hero = PlayerStats.Instance;
                frames.Add((SceneManager.GetActiveScene().name, SceneCurtain.Shut, Time.timeScale == 0f, Time.unscaledDeltaTime, hero ? (Vector2)hero.transform.position : Vector2.positiveInfinity));
            }
        }

        private Watcher watcher;

        [UnitySetUp]
        public IEnumerator Open()
        {
            LogAssert.ignoreFailingMessages = true;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity", new LoadSceneParameters(LoadSceneMode.Single));
            OnboardingSaveBridge.ResetForTests();
            OnboardingSaveBridge.MarkEntryTitleSeen();
            OnboardingSaveBridge.MarkEntryHeroCreated();
            OnboardingSaveBridge.MarkEntryCharacterCreated();
            OnboardingSaveBridge.MarkEntryStoryTold();
            OnboardingSaveBridge.CompleteTitleSelectionForSession();
            OnboardingSaveBridge.MarkCoachMarkComplete();
            OnboardingTitleScreenModal.Hide();
            for (int i = 0; i < 60; i++) yield return null;
            watcher = new GameObject("__Watcher").AddComponent<Watcher>();
            Object.DontDestroyOnLoad(watcher.gameObject);
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            if (watcher) Object.Destroy(watcher.gameObject);
            Time.timeScale = 1f;
            PlayerVitalsScenePersistBridge.ClearSnapshotForTests();
            OnboardingSaveBridge.ResetForTests();
            Scene last = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterTheCurtain"));
            yield return SceneManager.UnloadSceneAsync(last);
        }

        private static IEnumerator Opened()
        {
            float since = Time.unscaledTime;
            yield return null;
            while (SceneCurtain.Shut > 0f && Time.unscaledTime - since < 15f) yield return null;
            Assert.Less(Time.unscaledTime - since, 15f, "The curtain stayed shut");
        }

        [UnityTest]
        [Timeout(150000)]
        public IEnumerator EveryZone_IsChangedBehindTheCurtain()
        {
            string from = "Main";
            foreach (string to in new[] { "CityIndoor", "ShopInterior_Seed", "CityIndoor", "Main", "ForestZone", "LakeZone", "ForestZone", "Dungeon", "Main" })
            {
                watcher.frames.Clear();
                float before = Time.unscaledTime;
                ZoneSceneTeleport.LoadSceneWithSpawn(to, Vector3.zero);
                Assert.IsTrue(OnboardingWelcomeUiBlockRules.ShouldBlockWorldHotkeys, "The keys still work while the curtain closes");
                Assert.AreEqual(from, SceneManager.GetActiveScene().name);
                yield return Opened();
                var frames = watcher.frames;
                int first = frames.FindIndex(f => f.scene == to);
                Assert.Greater(first, 0, $"{from} to {to}: never arrived");
                Assert.IsTrue(frames.Take(first).All(f => f.shut >= 1f || f.still), $"{from} to {to}: the old place went on under the closing curtain");
                Assert.IsTrue(frames.Skip(Mathf.Max(0, first - 1)).Take(SceneCurtain.LeastFrames - 1).All(f => f.shut >= 1f), $"{from} to {to}: the change was seen: " + string.Join(" ", frames.Select(f => f.shut.ToString("0.0"))));
                Assert.AreEqual(1f, Time.timeScale, $"{from} to {to}: the game stands still");
                Assert.IsFalse(OnboardingWelcomeUiBlockRules.ShouldBlockWorldHotkeys);
                float longest = frames.Where(f => f.shut < 1f).Max(f => f.seconds);
                Debug.Log($"[Curtain] {from} to {to}: {(Time.unscaledTime - before) * 1000f:0} ms in all, shut for {frames.Where(f => f.shut >= 1f).Sum(f => f.seconds) * 1000f:0} ms, longest frame seen {longest * 1000f:0} ms, longest hidden {frames.Where(f => f.shut >= 1f).Max(f => f.seconds) * 1000f:0} ms");
                from = to;
            }
        }

        [UnityTest]
        [Timeout(90000)]
        public IEnumerator TheHouse_IsEnteredAndLeftBehindTheCurtain()
        {
            HouseInteriorManager house = HouseInteriorManager.Instance;
            Assert.IsNotNull(house);
            Vector2 outside = PlayerStats.Instance.transform.position;
            watcher.frames.Clear();
            SceneCurtain.Drop(() => house.TryEnterHouseFromDoor(outside));
            Assert.IsFalse(house.IsInsideHouse);
            yield return Opened();
            Assert.IsTrue(house.IsInsideHouse);
            AssertJumpHidden("on the way in");
            watcher.frames.Clear();
            SceneCurtain.Drop(() => house.ExitHouse());
            yield return Opened();
            Assert.IsFalse(house.IsInsideHouse);
            AssertJumpHidden("on the way out");
        }

        private void AssertJumpHidden(string way)
        {
            var frames = watcher.frames;
            int jumps = 0;
            for (int i = 1; i < frames.Count; i++)
            {
                if (Vector2.Distance(frames[i].hero, frames[i - 1].hero) < 5f) continue;
                jumps++;
                Assert.AreEqual(1f, frames[i].shut, $"The hero was seen jumping {way}");
            }
            Assert.AreEqual(1, jumps, way);
        }

        [UnityTest]
        [Timeout(60000)]
        public IEnumerator TwoWarpsAtOnce_LeadToTheLaterOne_AndThePausedGameStaysPaused()
        {
            int first = 0, second = 0;
            SceneCurtain.Drop(() => first++);
            yield return null;
            SceneCurtain.Drop(() => second++);
            yield return Opened();
            Assert.AreEqual(0, first);
            Assert.AreEqual(1, second);
            Assert.AreEqual(1f, Time.timeScale);
            Time.timeScale = 0f; // a pause menu
            SceneCurtain.Drop(() => first++);
            yield return Opened();
            Assert.AreEqual(1, first);
            Assert.AreEqual(0f, Time.timeScale);
        }

        /// <summary>Something that goes wrong behind the curtain must not leave the player in the dark.</summary>
        [UnityTest]
        [Timeout(60000)]
        public IEnumerator AMistakeBehindTheCurtain_StillOpensIt()
        {
            LogAssert.Expect(LogType.Exception, new System.Text.RegularExpressions.Regex("a test's own mistake"));
            SceneCurtain.Drop(() => throw new System.InvalidOperationException("a test's own mistake"));
            yield return Opened();
            Assert.AreEqual(0f, SceneCurtain.Shut);
            Assert.IsFalse(SceneCurtain.Covers);
            Assert.AreEqual(1f, Time.timeScale);
        }
    }
}
#endif
