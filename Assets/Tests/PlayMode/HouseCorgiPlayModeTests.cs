#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using FantasyMerchant.House;
using FantasyMerchant.Player;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>The corgi lives in the hero's house: it walks about, is stroked, eats, sleeps in its basket and wakes in the morning.</summary>
    public sealed class HouseCorgiPlayModeTests
    {
        private float pace = 1f;
        private GameBootstrapper[] games = System.Array.Empty<GameBootstrapper>();

        [UnitySetUp]
        public IEnumerator Open()
        {
            LogAssert.ignoreFailingMessages = true;
            pace = Time.timeScale;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity", new LoadSceneParameters(LoadSceneMode.Single));
            for (int i = 0; i < 60; i++) yield return null;
            Time.timeScale = 1f;
            PlayerPrefs.DeleteKey(HouseCorgiRules.PlayerPrefsKey);
            // Today's meals are still to come, whoever fed it before.
            typeof(HouseCorgi).GetField("mealEaten", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static).SetValue(null, -1);
            // This test sets the clock by hand. The game's own hour, which the clock follows, would now and then turn it back to day.
            games = Object.FindObjectsByType<GameBootstrapper>(FindObjectsSortMode.None).Where(g => g.enabled).ToArray();
            foreach (GameBootstrapper game in games) game.enabled = false;
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            foreach (GameBootstrapper game in games) if (game) game.enabled = true;
            Time.timeScale = pace;
            PlayerPrefs.DeleteKey(HouseCorgiRules.PlayerPrefsKey);
            Scene last = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterTheCorgi"));
            yield return SceneManager.UnloadSceneAsync(last);
        }

        private static void Set(int hour) => Object.FindFirstObjectByType<GameClock>().SetTime(hour, 0);

        private static IEnumerator Enter()
        {
            if (HouseInteriorManager.Instance.IsInsideHouse) HouseInteriorManager.Instance.ExitHouse();
            Assert.IsTrue(HouseInteriorManager.Instance.TryEnterHouseFromDoor(new Vector3(0f, 4.4f, 0f)));
            yield return new WaitForSecondsRealtime(.6f);
        }

        private static IEnumerator Until(System.Func<bool> done, float seconds, string what)
        {
            for (float end = Time.realtimeSinceStartup + seconds; !done() && Time.realtimeSinceStartup < end;) yield return null;
            if (!done()) Assert.Fail($"{what} (now: {(Object.FindFirstObjectByType<HouseCorgi>() is { } dog ? dog.Pose : "no dog")})");
        }

        // A hero set down inside a table is pushed out of it, metres away. In the game nobody gets in there; the test must not either.
        // Nor into a wall: those are not among the solid things asked for here, and whoever touches one is back at the door at once.
        private static bool RoomBeside(Vector2 dog, Rect ground, Collider2D own, out Vector2 spot)
        {
            var free = new Rect(ground.min + Vector2.one * .4f, ground.size - Vector2.one * .8f);
            foreach (float up in new[] { 0f, .3f, -.3f, .6f, -.6f })
                foreach (float side in dog.x > ground.center.x ? new[] { -1f, 1f } : new[] { 1f, -1f })
                {
                    spot = dog + new Vector2(side * Mathf.Sqrt(1f - up * up), up);
                    if (free.Contains(spot) && !WorldMovementTagBlockingRules.OverlapsSolid(spot, .52f, own)) return true;
                }
            spot = default;
            return false;
        }

        /// <summary>The spot it is going to may be the very one the hero stands on. It comes up to them, stops there and goes on with its day.</summary>
        [UnityTest]
        public IEnumerator WhereTheHeroStands_ItStopsBesideThem()
        {
            Set(9);
            yield return Enter();
            var corgi = Object.FindFirstObjectByType<HouseCorgi>();
            Assert.IsNotNull(corgi, "nobody is home");
            corgi.StopAllCoroutines();
            Vector2 feet = (Vector2)PlayerStats.Instance.transform.position + WorldBodies.HeroFeet;
            bool there = false;
            corgi.StartCoroutine(Come());
            yield return Until(() => there, 20f, "it treads beside the hero and never stops");
            Assert.Less(Vector2.Distance(corgi.transform.position, feet), 1.1f, "it stopped somewhere else");

            IEnumerator Come()
            {
                yield return (IEnumerator)typeof(HouseCorgi).GetMethod("Go", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(corgi, new object[] { feet, 3.1f });
                there = true;
            }
        }

        [UnityTest]
        [Timeout(170000)]
        public IEnumerator Corgi_LivesItsDay_AndLovesAStroke()
        {
            Set(9);
            yield return Enter();
            var corgi = Object.FindFirstObjectByType<HouseCorgi>();
            Assert.IsNotNull(corgi, "nobody is home");
            Assert.AreEqual(1, Object.FindObjectsByType<HouseCorgi>(FindObjectsSortMode.None).Length);
            Transform room = HouseInteriorManager.Instance.GetInteriorRoot(), floor = room.Find("Floor");
            var ground = new Rect(floor.position - floor.lossyScale * .5f, floor.lossyScale);

            // By day it is up and about, inside its four walls.
            Time.timeScale = 3f;
            var poses = new System.Collections.Generic.HashSet<string>();
            float walked = 0f;
            Vector3 last = corgi.transform.position;
            for (float end = Time.time + 75f; Time.time < end;)
            {
                poses.Add(corgi.Pose);
                walked += (corgi.transform.position - last).magnitude;
                last = corgi.transform.position;
                Assert.IsTrue(ground.Contains(last), $"it left the room: {last}");
                yield return null;
            }
            Assert.Greater(poses.Count, 5, string.Join(" ", poses));
            Assert.Greater(walked, 4f);
            Time.timeScale = 1f;

            // The hero walks up to it, kneels and strokes its head: nothing but the bond grows.
            var hero = PlayerStats.Instance;
            var body = hero.GetComponent<Rigidbody2D>();
            Vector2 door = body.position;
            Assert.IsFalse(WorldMovementTagBlockingRules.OverlapsSolid(corgi.transform.position, .1f, hero.GetComponent<Collider2D>()) && ground.Contains(corgi.transform.position), "it stands in the way");
            Vector2 beside = default;
            yield return Until(() => RoomBeside(corgi.transform.position, ground, hero.GetComponent<Collider2D>(), out beside), 25f, "nobody can stand beside it");
            body.position = beside;
            hero.transform.position = beside;
            yield return null;
            int coins = FantasyMerchant.Economy.LedgerSystem.Instance ? FantasyMerchant.Economy.LedgerSystem.Instance.Gold : 0;
            corgi.Stroke();
            Assert.IsTrue(corgi.Loved);
            yield return Until(() => corgi.Pose == "love", 3f, "no love");
            Assert.AreEqual(1, HouseCorgiRules.Bond);
            corgi.Stroke();
            Assert.AreEqual(1, HouseCorgiRules.Bond, "stroked twice at once");
            var figure = WorldArtSkin.Of(hero.gameObject);
            yield return Until(() => figure.Picture.sprite.name.EndsWith("_work-10") || figure.Picture.sprite.name.EndsWith("_work-11"), 2f, "the hero's hand does not move: " + figure.Picture.sprite.name);
            Vector2 between = corgi.transform.position - figure.transform.position;
            Assert.AreEqual(23f / 24f, Mathf.Abs(between.x), .06f, "the hand misses the head");
            Assert.AreEqual(between.x < 0f, !corgi.GetComponent<SpriteRenderer>().flipX, "it looks the other way");
            Assert.IsTrue(GameObject.Find(FantasyMerchant.Farm.AnimalPetHeartPopupRunner.HeartName));
            yield return Until(() => !corgi.Loved, 5f, "it never stops");
            Assert.AreEqual(coins, FantasyMerchant.Economy.LedgerSystem.Instance ? FantasyMerchant.Economy.LedgerSystem.Instance.Gold : 0);

            // The hero goes back to the door. It may have been stroked right at its bowl, and it does not eat between somebody's feet.
            body.position = door;
            hero.transform.position = door;

            // Its bowl is full at noon and empty afterwards.
            Time.timeScale = 3f;
            Set(12);
            yield return Until(() => corgi.Pose == "eat", 25f, "it does not eat, it does " + corgi.Pose);
            Assert.Less(Vector2.Distance(corgi.transform.position, corgi.Bowl), 1.1f);
            yield return Until(() => corgi.Pose != "eat", 10f, "it eats for ever");

            // In the evening it goes to its basket and stays there; in the morning it stretches and gets up.
            Set(22);
            yield return Until(() => corgi.Pose == "sleep", 25f, "it is still up, it does " + corgi.Pose);
            Assert.Less(Vector2.Distance(corgi.transform.position, corgi.Basket), .5f);
            Set(3);
            yield return new WaitForSeconds(4f);
            Assert.AreEqual("sleep", corgi.Pose);
            Set(6);
            yield return Until(() => corgi.Pose == "stretch", 6f, "it oversleeps");
            yield return Until(() => Vector2.Distance(corgi.transform.position, corgi.Basket) > .8f, 25f, "it stays in bed");

            // Whoever comes home late finds it asleep.
            Set(23);
            yield return Enter();
            corgi = Object.FindFirstObjectByType<HouseCorgi>();
            Assert.AreEqual("sleep", corgi.Pose);
        }
    }
}
#endif
