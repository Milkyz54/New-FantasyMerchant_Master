#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using FantasyMerchant.Map;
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
    /// <summary>The hill behind the market can be walked by hero and townsfolk, and the shops keep their hours.</summary>
    public sealed class MarketHillPlayModeTests
    {
        private readonly List<GameObject> made = new();
        private Scene before;
        private float normal;
        private GameClock clock;

        private IEnumerator Town(int hour)
        {
            LogAssert.ignoreFailingMessages = true;
            normal = Time.captureDeltaTime;
            before = SceneManager.GetActiveScene();
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/CityIndoor.unity", new LoadSceneParameters(LoadSceneMode.Additive));
            SceneManager.SetActiveScene(SceneManager.GetSceneByName("CityIndoor"));
            clock = Object.FindFirstObjectByType<GameClock>(FindObjectsInactive.Include);
            if (!clock)
            {
                made.Add(new GameObject("TestClock"));
                clock = made[0].AddComponent<GameClock>();
            }
            SetClock(hour, 0);
            for (int i = 0; i < 8; i++) yield return null;
        }

        // The clock follows TimeSystem's hour (GameClockTimeSystemFollowHost). Setting only the clock let the next
        // hour tick pull it back to a TimeSystem left behind by an earlier test, so set both, as IntroStoryModal does.
        private void SetClock(int hour, int minute)
        {
            clock.SetTime(hour, minute);
            foreach (TimeSystem hours in Object.FindObjectsByType<TimeSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                hours.SetHourSilently(hour);
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            Time.captureDeltaTime = normal;
            HeroSpeechBubbleSingleActiveGuardRules.ClearActive();
            foreach (GameObject host in made) if (host) Object.Destroy(host);
            made.Clear();
            if (before.IsValid() && before.isLoaded) SceneManager.SetActiveScene(before);
            Scene town = SceneManager.GetSceneByName("CityIndoor");
            if (town.isLoaded) yield return SceneManager.UnloadSceneAsync(town);
        }

        [UnityTest]
        public IEnumerator Hero_ClimbsOnlyByTheSteps_AndReachesEveryFrontDoor()
        {
            yield return Town(12);
            Physics2D.SyncTransforms();
            const float Cell = .5f, Body = .3f;
            Vector2 centre = CityIndoorCommercialZoneLayoutRules.ZoneCenter, half = CityIndoorCommercialZoneLayoutRules.ZoneScale * .5f;
            var player = GameObject.Find("Player").GetComponent<Collider2D>();
            var open = new Queue<Vector2Int>();
            var seen = new HashSet<Vector2Int>();
            open.Enqueue(Vector2Int.RoundToInt((Vector2)CityIndoorCommercialZoneLayoutRules.CitySpawnInFrontOfMainExit / Cell));
            seen.Add(open.Peek());
            while (open.Count > 0)
            {
                Vector2Int at = open.Dequeue();
                foreach (Vector2Int step in new[] { Vector2Int.left, Vector2Int.right, Vector2Int.up, Vector2Int.down })
                {
                    Vector2 spot = (Vector2)(at + step) * Cell;
                    if (Mathf.Abs(spot.x - centre.x) > half.x || Mathf.Abs(spot.y - centre.y) > half.y || !seen.Add(at + step)) continue;
                    if (WorldMovementTagBlockingRules.OverlapsSolid(spot, Body, player)) seen.Remove(at + step);
                    else open.Enqueue(at + step);
                }
            }
            bool Reached(Vector2 spot, float reach) => seen.Any(cell => ((Vector2)cell * Cell - spot).sqrMagnitude < reach * reach);
            foreach (Vector2Int cell in seen) Assert.IsFalse(MarketHillLayoutRules.OnWall((Vector2)cell * Cell, -.3f), $"the wall can be climbed at {(Vector2)cell * Cell}");
            for (int i = 0; i < MarketHillLayoutRules.Homes.Length; i++)
                Assert.IsTrue(Reached(MarketHillLayoutRules.Homes[i].Door, .8f), $"front door {i} cannot be reached");
            foreach (Vector3 flight in MarketHillLayoutRules.Flights)
                Assert.IsTrue(Reached(new Vector2(flight.x, MarketHillLayoutRules.RimAt((int)flight.y, flight.x) - 1.2f), .5f), $"steps at {flight.x} are blocked");
            foreach (Vector2 bench in MarketHill.Benches) Assert.IsTrue(Reached(bench + Vector2.down * .4f, .7f), $"bench {bench} cannot be reached");
            for (float x = 3f; x < 46f; x += 2f) Assert.IsTrue(Reached(new Vector2(x, 11f), .6f), "the building lots stay open");
        }

        [UnityTest]
        public IEnumerator Residents_WalkTheLanesAndSteps_ThenGoHomeInTheEvening()
        {
            yield return Town(12);
            var folk = Object.FindFirstObjectByType<MarketHillFolk>();
            Assert.Greater(folk.Outdoors.Count(), MarketHillFolk.Residents / 2, "the town is not empty when the hero arrives");
            var start = folk.Outdoors.ToArray();
            Time.captureDeltaTime = .1f;
            var steps = new HashSet<int>();
            Physics2D.SyncTransforms();
            for (int frame = 0; frame < 900; frame++)
            {
                yield return null;
                clock.SetTime(12, 0);
                foreach (Vector2 feet in folk.Outdoors)
                {
                    Assert.IsFalse(MarketHillLayoutRules.OnWall(feet, -.1f), $"someone walks up the wall at {feet}");
                    if (frame % 5 == 0)
                    {
                        Collider2D hit = Physics2D.OverlapPointAll(feet).FirstOrDefault(c => !c.isTrigger && c.CompareTag("Solid"));
                        Assert.IsNull(hit, $"someone walks through {(hit ? hit.name : "")} at {feet}");
                    }
                    for (int i = 0; i < MarketHillLayoutRules.Flights.Length; i++)
                    {
                        Vector3 flight = MarketHillLayoutRules.Flights[i];
                        if (Mathf.Abs(feet.x - flight.x) < flight.z && MarketHillLayoutRules.OnFlight(feet)) steps.Add(i);
                    }
                }
            }
            Assert.GreaterOrEqual(steps.Count, 3, "people use the steps");
            Assert.IsTrue(folk.Outdoors.Any(now => start.All(then => (then - now).magnitude > 3f)), "people get about");
            for (int frame = 0; frame < 1500 && folk.Outdoors.Any(); frame++)
            {
                clock.SetTime(20, 30);
                yield return null;
            }
            Assert.AreEqual(0, folk.Outdoors.Count(), "everyone is home at night");
        }

        [UnityTest]
        public IEnumerator ShopDoors_AreLockedAtNight_AndOpenAgainAtNine()
        {
            yield return Town(18);
            // A pending hour tick can close the shops during Town's eight setup frames.
            // Sample the open doors at 18:00, just as we set the closing and reopening times below.
            SetClock(18, 0);
            Assert.AreEqual(18, clock.Hour);
            var doors = Object.FindObjectsByType<ShopInteriorDoor>(FindObjectsSortMode.None);
            Assert.GreaterOrEqual(doors.Length, 14);
            foreach (ShopInteriorDoor door in doors)
            {
                Assert.IsTrue(ShopHoursBoard.Admits(door.gameObject), door.name);
                Assert.IsNotNull(door.transform.Find(ShopHoursBoard.BoardName), door.name + " has no board");
            }
            Assert.IsFalse(HeroSpeechBubbleSingleActiveGuardRules.HasActiveBubble);

            SetClock(19, 0);
            yield return new WaitForSecondsRealtime(.7f);
            foreach (ShopInteriorDoor door in doors)
            {
                Assert.IsFalse(ShopHoursBoard.Admits(door.gameObject), door.name + " can be entered at night");
                Assert.AreSame(WorldArt.Get("hours_closed"), door.transform.Find(ShopHoursBoard.BoardName).GetComponent<SpriteRenderer>().sprite);
            }
            var loan = Object.FindFirstObjectByType<LoanSharkShopEntrance>();
            if (loan) Assert.IsFalse(ShopHoursBoard.Admits(loan.gameObject));
            yield return null;
            Text words = GameObject.Find("HeroSpeechBubble").GetComponentInChildren<Text>();
            Assert.AreEqual(ShopHoursRules.Notice(19), words.text);

            SetClock(9, 0);
            yield return new WaitForSecondsRealtime(.7f);
            foreach (ShopInteriorDoor door in doors)
            {
                Assert.IsTrue(ShopHoursBoard.Admits(door.gameObject), door.name);
                Assert.AreSame(WorldArt.Get("hours_open"), door.transform.Find(ShopHoursBoard.BoardName).GetComponent<SpriteRenderer>().sprite);
            }
        }

        [UnityTest]
        public IEnumerator AnimalWithSomethingReady_ShowsItOverThePen()
        {
            LogAssert.ignoreFailingMessages = true;
            before = SceneManager.GetActiveScene();
            normal = Time.captureDeltaTime;
            var farm = Object.FindFirstObjectByType<AnimalFarmSystem>();
            if (!farm)
            {
                made.Add(new GameObject("TestFarm"));
                farm = made[^1].AddComponent<AnimalFarmSystem>();
            }
            const string Pen = "ready-bubble-test";
            farm.TryRegisterPen(Pen, AnimalFarmSystem.LivestockPenBuildingId);
            Assert.IsTrue(farm.TryGetPen(Pen, out AnimalPenState pen));
            pen.slots[0].animalDefId = "AN002";
            pen.slots[0].phase = AnimalFarmSlotPhase.Producing;
            var yard = new GameObject("TestPen", typeof(SpriteRenderer));
            made.Add(yard);
            yard.GetComponent<SpriteRenderer>().sprite = UnitWhiteSpriteRules.CreateUnitSprite(Texture2D.whiteTexture);
            yard.transform.localScale = new Vector3(4f, 3f, 1f);
            yard.AddComponent<LivestockPenWorldSlotsController>().Configure(Pen);
            try
            {
                yield return new WaitForSecondsRealtime(.8f);
                Transform hen = yard.transform.Find("PenWorldAnimal_0");
                Assert.IsNotNull(hen);
                Assert.IsNull(hen.Find("ReadyBubble"));
                pen.slots[0].phase = AnimalFarmSlotPhase.ReadyToCollect;
                yield return new WaitForSecondsRealtime(.8f);
                Transform bubble = hen.Find("ReadyBubble");
                Assert.IsNotNull(bubble, "the player sees that the egg is ready");
                Assert.AreSame(WorldArt.Get("i_ChickenEgg"), bubble.Find("Product").GetComponent<SpriteRenderer>().sprite);
                pen.slots[0].phase = AnimalFarmSlotPhase.IdleNeedsFeed;
                yield return new WaitForSecondsRealtime(.8f);
                Assert.IsNull(hen.Find("ReadyBubble"));
            }
            finally { farm.ApplySaveSnapshots(System.Array.Empty<AnimalFarmPenSnapshot>()); }
        }
    }
}
#endif
