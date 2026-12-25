#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>The bars for HP and stamina stay as they are on the way through a warp, and the hero walks smoothly (owner, 2026-12-25).</summary>
    public sealed class WarpHudPlayModeTests
    {
        private static readonly FieldInfo Input = typeof(PlayerController).GetField("moveInput", BindingFlags.Instance | BindingFlags.NonPublic);

        /// <summary>Sees every frame as it is drawn, the first one of a new scene too.</summary>
        [DefaultExecutionOrder(32000)]
        private sealed class Watcher : MonoBehaviour
        {
            public readonly List<string> bars = new();
            public readonly List<float> life = new();
            public readonly List<string> steps = new();
            public readonly List<Vector2> places = new();
            public readonly List<bool> late = new();
            public PlayerController hero;

            private void LateUpdate()
            {
                bars.Add(Bars(out float hp));
                life.Add(hp);
                if (!hero) return;
                WorldArtSkin skin = WorldArtSkin.Of(hero.gameObject);
                steps.Add(skin.Picture.sprite.name);
                places.Add(skin.Picture.transform.position - Camera.main.transform.position);
                late.Add(Time.unscaledDeltaTime > Time.deltaTime);
            }
        }

        [DefaultExecutionOrder(1)]
        private sealed class Pusher : MonoBehaviour
        {
            public PlayerController hero;
            public Vector2 way;
            private void Update()
            {
                if (hero) Input.SetValue(hero, way);
            }
        }

        // Which bars are seen and where; what is left of the HP comes apart, because in the dungeon somebody may strike.
        private static string Bars(out float hp)
        {
            hp = -1f;
            var seen = new List<string>();
            foreach (Image fill in Object.FindObjectsByType<Image>(FindObjectsSortMode.None))
            {
                string bar = fill.transform.parent ? fill.transform.parent.name : string.Empty;
                if (fill.type != Image.Type.Filled || !fill.canvas || !fill.canvas.isActiveAndEnabled || !(bar.Contains("Hp") || bar.Contains("Stamina"))) continue;
                var corners = new Vector3[4];
                fill.rectTransform.GetWorldCorners(corners);
                bool life = bar.Contains("Hp");
                if (life) hp = fill.fillAmount;
                seen.Add($"{bar} {(life ? "" : fill.fillAmount.ToString("0.0"))} at {corners[0]:0} to {corners[2]:0}");
            }
            seen.Sort();
            return string.Join(" | ", seen);
        }

        private static float Free(PlayerController hero, Vector2 way)
        {
            float free = 20f;
            foreach (RaycastHit2D hit in Physics2D.CircleCastAll(hero.transform.position, .5f, way, free))
                if (!hit.collider.isTrigger && !hit.collider.transform.IsChildOf(hero.transform)) free = Mathf.Min(free, hit.distance);
            return free;
        }

        private const int CatchUp = 5;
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
            Time.captureFramerate = 60;
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            Time.captureFramerate = 0;
            if (watcher) Object.Destroy(watcher.gameObject);
            PlayerVitalsScenePersistBridge.ClearSnapshotForTests();
            OnboardingSaveBridge.ResetForTests();
            Scene last = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterTheWarps"));
            yield return SceneManager.UnloadSceneAsync(last);
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator TheBars_DoNotChangeThroughAnyWarp()
        {
            PlayerStats stats = PlayerStats.Instance;
            stats.ApplyRuntimeVitals(stats.MaxHp * .75f, stats.MaxStamina * .5f, stats.MaxHp, stats.MaxStamina);
            for (int i = 0; i < 5; i++) yield return null;
            string before = Bars(out float hp);
            Assert.AreEqual(2, before.Split('|').Length, before);
            Assert.AreEqual(.75f, hp, .001f);
            watcher = new GameObject("__Watcher").AddComponent<Watcher>();
            Object.DontDestroyOnLoad(watcher.gameObject);
            foreach (string scene in new[] { "CityIndoor", "Main", "ForestZone", "Main", "Dungeon", "Main" })
            {
                watcher.bars.Clear();
                watcher.life.Clear();
                PlayerVitalsScenePersistBridge.CaptureActivePlayerBeforeSceneLoad();
                SceneManager.LoadScene(scene);
                for (int i = 0; i < 20; i++) yield return null;
                Assert.AreEqual(scene, SceneManager.GetActiveScene().name);
                Assert.Greater(watcher.bars.Count, 15);
                string other = watcher.bars.FirstOrDefault(b => b != before);
                Assert.IsNull(other, $"On the way to {scene}, before: {before}, then: {other}");
                for (int i = 1; i < watcher.life.Count; i++)
                    Assert.LessOrEqual(watcher.life[i], watcher.life[i - 1] + .001f, $"On the way to {scene} the HP bar jumped up in frame {i}.");
                Assert.Greater(watcher.life[^1], .4f);
            }
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator TheHero_TakesEveryStepInTurn_AndDoesNotTremble()
        {
            foreach (string scene in new[] { "Main", "Dungeon" })
            {
                if (scene != "Main")
                {
                    SceneManager.LoadScene(scene);
                    for (int i = 0; i < 60; i++) yield return null;
                }

                watcher = new GameObject("__Watcher").AddComponent<Watcher>();
                var pusher = watcher.gameObject.AddComponent<Pusher>();
                PlayerController hero = pusher.hero = PlayerStats.Instance.GetComponent<PlayerController>();
                Vector2 from = hero.transform.position;
                pusher.way = new[] { Vector2.right, Vector2.left, Vector2.up, Vector2.down }.OrderByDescending(w => Free(hero, w)).First();
                for (int i = 0; i < 15; i++) yield return null;
                watcher.hero = hero;
                for (int i = 0; i < 32; i++) yield return null;
                Assert.Greater(Vector2.Distance(from, hero.transform.position), 2f, scene + ": the hero did not walk");
                List<string> steps = watcher.steps;
                Assert.IsTrue(steps.All(s => s.Contains(WorldArtSkin.WalkSuffix)), scene + ": " + string.Join(" ", steps));
                Assert.AreEqual(8, steps.Distinct().Count(), scene + ": " + string.Join(" ", steps));
                for (int i = 1; i < steps.Count; i++)
                {
                    int ahead = (steps[i][^1] - steps[i - 1][^1] + 8) % 8;
                    Assert.LessOrEqual(ahead, 1, scene + " skipped a picture: " + string.Join(" ", steps));
                }

                // The game's seconds are fixed here, but the camera makes up for real ones too (CameraFollow2D takes the longer of both):
                // where the machine itself was late, the view catches up for a few frames and says nothing about the walk.
                float largest = 0f;
                int judged = 0;
                for (int i = 2; i < watcher.places.Count; i++)
                {
                    if (watcher.late.Skip(i - CatchUp).Take(CatchUp + 1).Any(l => l)) continue;
                    judged++;
                    Vector2 one = watcher.places[i] - watcher.places[i - 1], two = watcher.places[i - 1] - watcher.places[i - 2];
                    largest = Mathf.Max(largest, (one - two).magnitude * WorldArt.PixelsPerUnit);
                }
                Assert.Greater(judged, 5, scene + ": the machine was late too often to judge the view");
                Assert.Less(largest, .5f, scene + ": the hero trembles in the view");

                pusher.way = Vector2.zero;
                for (int i = 0; i < 15; i++) yield return null;
                Assert.IsFalse(watcher.steps[^1].Contains(WorldArtSkin.WalkSuffix), "The hero stands on one leg.");
                Object.Destroy(watcher.gameObject);
                yield return null;
            }
        }
    }
}
#endif
