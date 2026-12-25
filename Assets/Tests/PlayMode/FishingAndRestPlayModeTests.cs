#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using FantasyMerchant.Farm;
using FantasyMerchant.Fishing;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using FantasyMerchant.Map;
using FantasyMerchant.Player;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>
    /// Owner 2026-12-26: the fishing game and its pose are looked over (the hero stays at the line, a lost fish is told, the catch comes ashore),
    /// and a hero who rests (Z) is seen sitting.
    /// </summary>
    public sealed class FishingAndRestPlayModeTests
    {
        private const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        private static readonly string[] Heroes = { "HR000", "HR001", "HR002", "HR003", "HR004", "HR005", "HR006" };
        private static readonly Vector3 Far = new(-900f, 900f);

        private readonly List<GameObject> made = new(), others = new();
        private PlayerStats heroBefore;
        private System.Action putBack;
        private Scene before, lake;
        private float normal;

        [SetUp]
        public void SetUp()
        {
            heroBefore = PlayerStats.Instance;
            before = SceneManager.GetActiveScene();
            normal = Time.captureDeltaTime;
            // The hero of a zone that an earlier test left open is not the one who fishes.
            others.Clear();
            foreach (GameObject other in GameObject.FindGameObjectsWithTag("Player"))
            {
                other.SetActive(false);
                others.Add(other);
            }
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            Time.captureDeltaTime = normal;
            WorldAngling.Stop();
            putBack?.Invoke();
            putBack = null;
            if (Game) Object.Destroy(Game.gameObject);
            foreach (GameObject go in made) if (go) Object.Destroy(go);
            made.Clear();
            if (before.IsValid() && before.isLoaded) SceneManager.SetActiveScene(before);
            if (lake.isLoaded) yield return SceneManager.UnloadSceneAsync(lake);
            foreach (GameObject other in others) if (other) other.SetActive(true);
            if (heroBefore) PlayerStats.SetRuntimeInstance(heroBefore);
            yield return null;
        }

        private GameObject Make(string name)
        {
            var go = new GameObject("__FishingTest_" + name);
            made.Add(go);
            return go;
        }

        // The game under the bar, as it is.
        private static MonoBehaviour Game => (MonoBehaviour)typeof(FishingLakePlaySession).GetField("s_host", Any).GetValue(null);
        private static T Of<T>(string field) => (T)Game.GetType().GetField(field, Any).GetValue(Game);
        private static bool Bites => Of<bool>("roundActive");

        /// <summary>Space with the float in the green, or beside it.</summary>
        private static void Pull(bool inTheGreen)
        {
            float from = Of<float>("greenStart"), wide = Of<float>("greenWidth");
            Game.GetType().GetField("indicatorPos", Any).SetValue(Game, inTheGreen ? from + wide * .5f : from > .5f ? .01f : .99f);
            Game.GetType().GetMethod("Pull", Any).Invoke(Game, null);
        }

        private static IEnumerator Until(System.Func<bool> done, float seconds, string what)
        {
            for (float end = Time.time + seconds; !done();)
            {
                Assert.Less(Time.time, end, what);
                yield return null;
            }
        }

        private static int Held(string who) => HeroInventorySystem.Instance.GetBagReadOnly(who)
            .Where(slot => !slot.IsEmpty && slot.itemId != "FishingRod" && slot.itemId != FishingBaitUseBridge.BasicBaitId).Sum(slot => slot.quantity);

        [UnityTest]
        public IEnumerator Fishing_HoldsTheHero_TellsWhatGotAway_AndBringsTheCatchAshore()
        {
            LogAssert.ignoreFailingMessages = true;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(LakeNavContext.LakeScenePath, new LoadSceneParameters(LoadSceneMode.Additive));
            lake = SceneManager.GetSceneByName(LakeNavContext.LakeSceneName);
            SceneManager.SetActiveScene(lake);
            for (int i = 0; i < 8; i++) yield return null;
            GameObject hero = GameObject.Find("Player");
            var walk = hero.GetComponent<PlayerController>();
            PlayerStats.SetRuntimeInstance(hero.GetComponent<PlayerStats>());
            if (!HeroInventorySystem.Instance) Make("Bag").AddComponent<HeroInventorySystem>();
            ItemDatabase.EnsureLoaded();
            HeroInventorySystem.Instance.ClearAllBags();
            string who = FarmPlotHeroBagBridge.ResolveActiveHeroId();
            HeroInventorySystem.Instance.TryAddItem(who, "FishingRod", 1);
            HeroInventorySystem.Instance.TryAddItem(who, FishingBaitUseBridge.BasicBaitId, 5);
            ActiveFarmToolStore.SetEquipped("FishingRod");
            putBack = () =>
            {
                ActiveFarmToolStore.ResetForTests();
                EquipmentDurabilityStore.ClearForTests();
                if (HeroInventorySystem.Instance) HeroInventorySystem.Instance.ClearAllBags();
            };

            Time.captureDeltaTime = 1f / 30f;
            Vector2 stands = new(9f, -5f);
            PlayerPositionMovementClampSafeSyncBridge.Sync(hero, stands);
            hero.transform.position = stands;
            Physics2D.SyncTransforms();
            yield return Until(() => FishingSpot.Offered, 2f, "F is not for the line at the pier");
            FishingSpot spot = Object.FindObjectsByType<FishingSpot>(FindObjectsSortMode.None).Single(one => one.ShouldShowFishingPrompt);
            Assert.IsTrue(HeroSitRestRules.CanStartSitRest());
            WorldArtSkin figure = WorldArtSkin.Of(hero);

            Assert.IsTrue(FishingAction.TryStartLakeCast(spot, out string said), said);
            yield return null;
            yield return null;
            Assert.IsTrue(FishingLakePlaySession.IsActive && WorldAngling.Out, "no line is out");
            Assert.IsFalse(walk.CanMove, "the hero walks off with the line in the water");
            Assert.IsFalse(HeroSitRestRules.CanStartSitRest(), "nobody sits down at the line");
            Assert.IsFalse(Bites, "it bites before the float is in the water");
            Assert.IsTrue(FishingBoard.IsShown, "nothing tells how it goes");
            var arms = figure.GetComponent<WorldArms>();
            var rod = figure.transform.Find(WorldArms.ToolName).GetComponent<SpriteRenderer>();
            float threw = Time.time;
            yield return Until(() => Bites, 4f, "nothing ever bites");
            Assert.Greater(Time.time - threw, WorldAngling.InWater - .1f, "it bites before the float is in the water");
            yield return null;
            Assert.IsTrue(arms.Busy && rod.enabled, "the hero stands there with empty hands");
            StringAssert.StartsWith("rod_FishingRod", rod.sprite.name);

            // Beside the green: that one is gone, it is told, and the next one takes its time.
            Pull(false);
            yield return null;
            StringAssert.Contains("got away", Of<string>("statusMessage"));
            float lost = Time.time;
            yield return Until(() => Bites, 3f, "no other fish comes");
            Assert.Greater(Time.time - lost, WorldAngling.Gone - .15f, "the next one bites before the last one is gone");
            Assert.IsTrue(FishingLakePlaySession.IsActive && WorldAngling.Out && !walk.CanMove, "one lost fish ends it all");

            // In the green: it is in the bag, is held up, and the hero is free again.
            int had = Held(who);
            Pull(true);
            Assert.AreEqual(had + 1, Held(who), "the catch is not in the bag");
            yield return Until(() => !FishingLakePlaySession.IsActive, 2f, "the fishing never ends");
            Assert.IsTrue(walk.CanMove, "the hero is still held");
            yield return Until(() => !arms.Busy && !WorldAngling.Out, 4f, "the catch is held up for ever");
            yield return null;
            Assert.IsFalse(rod.enabled, "something stays in the air");
            StringAssert.DoesNotContain(WorldArms.Suffix, figure.Picture.sprite.name);
            Assert.IsTrue(HeroSitRestRules.CanStartSitRest());
        }

        [UnityTest]
        public IEnumerator EveryHero_SitsDownToRest_AndStandsUpAgain()
        {
            MerchantLook.Wear(MerchantLook.Current);
            HeroUnlockStateSystem roster = HeroUnlockStateSystem.Instance ? HeroUnlockStateSystem.Instance : Make("Roster").AddComponent<HeroUnlockStateSystem>();
            HeroSitRestSystem rest = HeroSitRestSystem.Instance ? HeroSitRestSystem.Instance : Make("Rest").AddComponent<HeroSitRestSystem>();
            string[] had = roster.CaptureUnlockedHeroIds();
            string active = roster.ActiveHeroId;
            putBack = () =>
            {
                if (rest) rest.ForceInterruptForTests();
                if (roster) roster.ApplyUnlockedHeroIds(had, active);
            };
            Time.captureDeltaTime = 1f / 30f;
            foreach (string who in Heroes)
            {
                roster.ApplyUnlockedHeroIds(Heroes, who);
                string id = WorldArtCatalog.Hero(who);
                GameObject body = Make(who);
                body.tag = "Player";
                body.transform.position = Far;
                var physics = body.AddComponent<Rigidbody2D>();
                physics.bodyType = RigidbodyType2D.Kinematic;
                physics.gravityScale = 0f;
                body.AddComponent<SpriteRenderer>();
                PlayerStats.SetRuntimeInstance(body.AddComponent<PlayerStats>());
                var walk = body.AddComponent<PlayerController>();
                WorldArtSkin figure = WorldArt.Stand(body, id);
                // Every hero has a health of its own, and it is told a moment later; less of it would look like a blow, which ends the rest.
                yield return new WaitForSecondsRealtime(.7f);
                StringAssert.DoesNotContain(WorldArtSkin.SitSuffix, figure.Picture.sprite.name);

                rest.ForceStartSitForTests(PlayerStats.Instance);
                yield return null;
                yield return null;
                Assert.IsTrue(figure.Seated, who + " does not sit");
                var seen = new HashSet<string>();
                for (float end = Time.time + 3.6f; Time.time < end;)
                {
                    seen.Add(figure.Picture.sprite.name);
                    yield return null;
                }
                CollectionAssert.AreEquivalent(new[] { 0, 1, 2 }.Select(i => $"{id}{WorldArtSkin.SitSuffix}-{i}"), seen, who + " breathes and blinks, sitting");
                Assert.IsFalse(walk.CanMove, who + " walks off sitting");

                // The light of a staff goes where the staff goes.
                if (who == "HR003" && SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null)
                {
                    Transform light = figure.GetComponentsInChildren<SpriteRenderer>().First(one => one.name == "Light").transform;
                    float side = light.localPosition.x;
                    Assert.Greater(Mathf.Abs(side), .1f);
                    figure.Picture.flipX = !figure.Picture.flipX;
                    yield return null;
                    Assert.AreEqual(-side, light.localPosition.x, .001f, "the light stays on the wrong side of the hero");
                }

                rest.ForceInterruptForTests();
                yield return null;
                yield return null;
                StringAssert.DoesNotContain(WorldArtSkin.SitSuffix, figure.Picture.sprite.name);
                Assert.IsTrue(walk.CanMove, who + " cannot get up");
                Object.DestroyImmediate(body);
            }
        }
    }
}
#endif
