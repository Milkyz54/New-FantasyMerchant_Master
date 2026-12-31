#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using FantasyMerchant.Core;
using FantasyMerchant.Map;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>The great gates stand in every zone, move, let the hero up to them and are seen whole.</summary>
    public sealed class GreatGatePlayModeTests
    {
        [UnityTearDown]
        public IEnumerator Leave()
        {
            // Other tests open their zone beside whatever is there, and look it up by name.
            Scene last = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterTheGates"));
            yield return SceneManager.UnloadSceneAsync(last);
        }

        [UnityTest]
        public IEnumerator EveryGate_IsRaised_CanBeWalkedUpTo_AndIsSeenWhole()
        {
            LogAssert.ignoreFailingMessages = true;
            foreach (var (scene, names) in new[]
            {
                ("Main", new[] { "ForestZoneGate", "CommerceHubGate" }), ("ForestZone", new[] { "DungeonGate", "LakeZoneGate", "ForestExitPortal" }),
                ("LakeZone", new[] { "LakeForestExitGate" }), ("CityIndoor", new[] { "CityExitDoor" }),
            })
            {
                yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/" + scene + ".unity", new LoadSceneParameters(LoadSceneMode.Single));
                yield return new WaitForSecondsRealtime(.7f);
                // The world is dark until somebody has chosen a game, and one that finds a saved game asks again each time it is loaded.
                OnboardingSaveBridge.ResetForTests();
                OnboardingSaveBridge.MarkEntryTitleSeen();
                OnboardingSaveBridge.MarkEntryHeroCreated();
                OnboardingSaveBridge.MarkEntryCharacterCreated();
                OnboardingSaveBridge.MarkEntryStoryTold();
                OnboardingSaveBridge.CompleteTitleSelectionForSession();
                OnboardingTitleScreenModal.Hide();
                // It also holds the hero at the place of the save for 90 pictures; taken to a gate before that, the hero would be fetched back.
                for (int i = 0; i < 3 || i < 120 && PlayerPositionMainLateApplyBridge.HasPendingRestore; i++) yield return null;
                Assert.IsFalse(PlayerPositionMainLateApplyBridge.HasPendingRestore, scene + " still holds the hero");
                Assert.IsFalse(OnboardingEntryWorldBackdropRules.ShouldHideWorld, scene + " stays dark");
                Rigidbody2D hero = GameObject.FindGameObjectsWithTag("Player").Select(o => o.GetComponent<Rigidbody2D>()).First(b => b);
                Camera view = Object.FindFirstObjectByType<CameraFollow2D>()?.GetComponent<Camera>();
                Assert.IsNotNull(view, scene + " has no camera on the hero");
                float usual = view.GetComponent<CameraFollow2D>().Usual;
                foreach (string name in names)
                {
                    GameObject host = GameObject.Find(name);
                    Assert.IsNotNull(host, scene + " " + name);
                    Assert.IsTrue(host.GetComponent<ZoneGate>(), name + " has no building");
                    SpriteRenderer building = host.transform.Find(WorldArt.ChildName).GetComponent<SpriteRenderer>();
                    string art = building.sprite.name;
                    Assert.IsFalse(building.flipX, name);
                    Assert.IsTrue(host.GetComponents<Collider2D>().Any(c => c.isTrigger && c.enabled), name + " can no longer be used");
                    Vector2 use = host.transform.position;
                    Assert.IsFalse(WorldMovementTagBlockingRules.OverlapsSolid(use + Vector2.down * .3f, .4f, hero.GetComponent<Collider2D>()), name + " cannot be stood at: " + string.Join(", ", Physics2D.OverlapCircleAll(use + Vector2.down * .3f, .4f).Select(c => c.name + " " + c.bounds)));
                    if (ZoneGate.Solid(art) == Vector2.zero) continue;
                    Assert.IsTrue(WorldMovementTagBlockingRules.OverlapsSolid(use + Vector2.up * 3f, .3f, hero.GetComponent<Collider2D>()), name + " is walked through");

                    // Its water, flames or flags are drawn over it and change with time.
                    SpriteRenderer part = building.transform.Find(ZoneGate.PartName + "0").GetComponent<SpriteRenderer>();
                    Assert.Less(part.transform.position.y, building.transform.position.y);
                    var seen = new System.Collections.Generic.HashSet<string>();

                    hero.position = use + Vector2.down * .4f;
                    hero.transform.position = hero.position;
                    float before = Time.time;
                    while (Time.time < before + 3f) { seen.Add(part.sprite.name); yield return null; }
                    Assert.Greater(seen.Count, 3, name + " stands still");
                    float top = view.transform.position.y + view.orthographicSize, foot = view.transform.position.y - view.orthographicSize;
                    Assert.Greater(top, building.bounds.max.y - 1.3f, name + " is cut off");
                    Assert.Less(foot, hero.position.y - .8f, name + ": the hero is lost at the lower edge");

                    // The view closes in again when the hero walks away.
                    hero.position = use + new Vector2(use.x > 0f ? -11f : 11f, -.4f);
                    hero.transform.position = hero.position;
                    before = Time.time;
                    while (Time.time < before + 4f) yield return null;
                    Assert.AreEqual(usual, view.orthographicSize, .02f, name);
                }
            }
        }
    }
}
#endif
