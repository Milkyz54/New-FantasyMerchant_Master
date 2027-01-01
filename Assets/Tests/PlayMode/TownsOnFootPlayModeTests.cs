#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using FantasyMerchant.Map;
using FantasyMerchant.Pawprint;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.Player;
using FantasyMerchant.Plumhollow;
using FantasyMerchant.Sea;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>
    /// The towns beyond the lake for a hero who walks there: half a unit round, in four directions, stopped by the walls of the game itself. Nobody is set down anywhere:
    /// from where they arrive they get to everybody and to everything that answers to E, and over every bridge of the cats, to and fro.
    /// </summary>
    public sealed class TownsOnFootPlayModeTests
    {
        private const float Spare = .1f, Stride = .08f;
        private const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        private SaveSystem save;
        private GameSaveFile original;

        private static void Quiet()
        {
            OnboardingSaveBridge.CompleteTitleSelectionForSession();
            OnboardingSaveBridge.MarkWelcomeSeen();
            OnboardingSaveBridge.MarkCoachMarkComplete();
            WelcomeModal.Hide();
            OnboardingTitleScreenModal.Hide();
        }

        private static void Noon()
        {
            foreach (var hours in Object.FindObjectsByType<TimeSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None)) hours.SetHourSilently(12);
            foreach (var clock in Object.FindObjectsByType<GameClock>(FindObjectsInactive.Include, FindObjectsSortMode.None)) clock.SetTime(12, 0, clock.Day, clock.Month, clock.Year);
        }

        private IEnumerator Arrive(string scene)
        {
            OnboardingSaveBridge.ResetForTests();
            OnboardingSaveBridge.MarkEntryTitleSeen();
            OnboardingSaveBridge.MarkEntryHeroCreated();
            OnboardingSaveBridge.MarkEntryCharacterCreated();
            OnboardingSaveBridge.MarkEntryStoryTold();
            Quiet();
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity", new LoadSceneParameters(LoadSceneMode.Single));
            OnboardingTitleScreenModal.Hide();
            for (int i = 0; i < 40; i++) yield return null;
            save = Object.FindFirstObjectByType<SaveSystem>();
            original = save.CaptureCurrentState();
            save.ApplySaveFile(new GameSaveFile { currentDay = 14, totalGameDaysElapsed = 13, gold = 1000 });
            Quiet();
            DailyCycleSystem.Instance.ApplyLoadedTotalDaysElapsed(13);
            Noon();
            WeatherSystem.DebugForceWeatherGlobally(WeatherType.Sunny);
            var log = SeaSaveBridge.Now;
            (log.sunsetDay, log.metWake) = (SeaSaveBridge.Day, true);
            (log.Pearl.trips, log.Pearl.inside) = (1, true);
            var paw = log.Paw;
            (paw.unlocked, paw.chapter, paw.crossingsDone, paw.firstRideUsed, paw.inside, paw.crossing, paw.day) = (true, 1, 1, true, true, CrossingState.AtHarbor, SeaSaveBridge.Day);
            paw.Set(PawSeen.Arrived);
            Time.captureDeltaTime = 1f / 30f;
            ZoneSceneTeleport.LoadSceneWithSpawn(scene, scene switch
            {
                "Plumhollow" => PlumMap.Landing - WorldBodies.HeroFeet,
                "Pearlmere" => PearlMap.Landing,
                "PawprintHarbor" => PawMap.Arrival - WorldBodies.HeroFeet,
                "ForestZone" => (Vector2)ZoneWarpSpawnPositionResolver.Resolve(ZoneWarpSpawnKind.ForestFromMain),
                _ => (Vector2)ZoneWarpSpawnPositionResolver.Resolve(ZoneWarpSpawnKind.LakeFromForest),
            });
            for (int i = 0; i < 1500 && (SceneManager.GetActiveScene().name != scene || SceneCurtain.Covers); i++) yield return null;
            Assert.AreEqual(scene, SceneManager.GetActiveScene().name);
            for (int i = 0; i < 60; i++) yield return null;
            Physics2D.SyncTransforms();
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            Time.captureDeltaTime = 0f;
            Time.timeScale = 1f;
            if (save && original != null) save.ApplySaveFile(original);
            original = null;
            var scene = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterTheWalk" + Time.frameCount));
            yield return SceneManager.UnloadSceneAsync(scene);
        }

        private static (Rigidbody2D Hero, Collider2D Own, float Round) Body()
        {
            var hero = PlayerStats.Instance.GetComponentInChildren<Rigidbody2D>();
            var own = hero.GetComponentInChildren<Collider2D>();
            return (hero, own, WorldMovementBlockingRules.ResolveBodyRadius(hero, own));
        }

        /// <summary>Everywhere one gets to on foot from here, with a tenth to spare on every side: who walks in four directions cannot thread a needle.</summary>
        private static List<Vector2> OnFoot(Vector2 from, float step)
        {
            var (_, own, round) = Body();
            Vector2 At(Vector2Int cell) => from + (Vector2)cell * step;
            var been = new HashSet<Vector2Int> { Vector2Int.zero };
            var next = new Queue<Vector2Int>(been);
            var open = new List<Vector2> { from };
            while (next.Count > 0)
            {
                var one = next.Dequeue();
                foreach (var way in new[] { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right })
                {
                    var to = one + way;
                    if (!been.Add(to) || WorldMovementBlockingRules.WouldBlockPosition(At(to), round + Spare, 0, own)) continue;
                    open.Add(At(to));
                    next.Enqueue(to);
                }
            }
            return open;
        }

        [UnityTest, Timeout(170000)]
        public IEnumerator FromWhereTheyArrive_AHeroGetsToEverything([Values("Plumhollow", "Pearlmere", "PawprintHarbor", "LakeZone", "ForestZone")] string scene)
        {
            LogAssert.ignoreFailingMessages = true;
            yield return Arrive(scene);
            var (hero, own, round) = Body();
            Assert.AreEqual(.5f, round, .01f, "the hero has another breadth than the streets were measured for");
            Assert.IsTrue(WorldMovementBlockingScenePolicyRules.ShouldApplyOpenWorldBlocking(), "nothing stops anybody here");
            if (scene == "Pearlmere") PearlCity.Live.OpenGate(true);                    // as it stands once the story has led through it
            Physics2D.SyncTransforms();
            float net = scene is "LakeZone" or "ForestZone" ? .2f : .1f;                 // between the houses there are lanes narrower than two tenths to walk in
            var open = OnFoot(hero.position, net);
            bool Apart(Vector2 at) => scene == "PawprintHarbor" && PawRooms.Of(at) != null || scene == "Pearlmere" && PearlMap.InHall(at);
            var hall = scene == "Pearlmere" ? OnFoot(PearlMap.ThroneDoor + Vector2.up * .6f, net) : null;
            var far = new List<string>();
            int met = 0;
            void Near(string what, Vector2 at, float reach)
            {
                met++;
                float away = Mathf.Sqrt((Apart(at) ? hall : open).Min(one => (one - at).sqrMagnitude));
                if (away > reach - .05f) far.Add($"{what} at {at}: {away:0.00} away, and it answers within {reach:0.00}");
            }
            var asked = new List<(string What, Vector2 At, float Reach, int Rank)>();
            foreach (var spot in Object.FindObjectsByType<SeaSpot>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (spot.name is "Hail" or "Pet") continue;                             // boats that pass and cats that stray
                Vector2 at = spot.transform.position;
                var folk = spot.GetComponentInParent<TownFolk>();
                if (folk) at = folk.Home;                                               // where they are at home, not where they stroll just now
                if (scene == "PawprintHarbor" && Apart(at)) continue;                   // the rooms have a test of their own
                float reach = (float)HeroRoom.ReachOf.GetValue(spot);
                Near(folk ? folk.name : spot.name, at, reach);
                if (spot.isActiveAndEnabled && !(HeroRoom.OpenOf.GetValue(spot) is System.Func<bool> may && !may())) asked.Add((folk ? folk.name : spot.name, at, reach, (int)HeroRoom.RankOf.GetValue(spot)));
            }
            // E is for one only: the weightiest within reach and, among equals, the nearest. Somewhere it has to be for each of them.
            var heard = new bool[asked.Count];
            foreach (var place in hall == null ? open : open.Concat(hall))
            {
                int first = -1;
                float near = 0f;
                for (int i = 0; i < heard.Length; i++)
                {
                    float away = (asked[i].At - place).magnitude;
                    if (away > asked[i].Reach - .05f || first >= 0 && (asked[i].Rank < asked[first].Rank || asked[i].Rank == asked[first].Rank && away >= near)) continue;
                    (first, near) = (i, away);
                }
                if (first >= 0) heard[first] = true;
            }
            for (int i = 0; i < heard.Length; i++) if (!heard[i]) far.Add($"{asked[i].What} at {asked[i].At}: wherever one stands E is for somebody else");
            if (scene == "PawprintHarbor")
            {
                foreach (string who in PawPeople.All) for (int part = 0; part < 3; part++) Near($"{who} in part {part} of the day", PawPeople.Place(who, part).At, 2.1f);
                foreach (string which in new[] { PawWalk.First, PawWalk.Second }) for (int i = 1; i <= PawWalk.Last(which); i++) Near($"print {which}{i}", PawWalk.PlaceOf(which, i) + new Vector2(0f, -.5f), 1.4f);
            }
            if (scene == "Plumhollow")
            {
                int guests = PlumFolk.All.Count(one => one.Goes);
                for (int i = 0; i < guests; i++) Near("guest " + i + " of the dance", PlumTown.Ring(i, guests), 2.1f);
            }
            Debug.Log($"ON FOOT {scene}: {open.Count} places, {met} things, {asked.Count} of them answer now, {far.Count} out of reach");
            Assert.Greater(met, scene switch { "LakeZone" => 5, "ForestZone" => 3, _ => 25 }, "hardly anything was looked for");
            Assert.IsEmpty(far, string.Join("\n", far));
        }

        /// <summary>As somebody who holds a key until it gets them no farther, and then the other one. How often they changed it, or -1 when neither helps any more.</summary>
        private static int Cross(Rigidbody2D hero, Vector2 to)
        {
            bool across = Mathf.Abs(to.x - hero.position.x) > Mathf.Abs(to.y - hero.position.y);
            int turns = 0;
            for (int still = 0; (to - hero.position).magnitude > .6f; turns++)
            {
                bool moved = false;
                while (true)
                {
                    Vector2 left = to - hero.position;
                    float far = across ? left.x : left.y;
                    if (Mathf.Abs(far) < Stride) break;
                    Vector2 next = PlayerMovementBlockingBridge.ResolvePosition(hero, (across ? Vector2.right : Vector2.up) * (Mathf.Sign(far) * Stride));
                    if ((next - hero.position).magnitude < Stride * .5f) break;
                    hero.position = next;
                    hero.transform.position = next;
                    moved = true;
                }
                still = moved ? 0 : still + 1;
                if (still == 2 || turns > 60) return -1;
                across = !across;
            }
            return turns;
        }

        [UnityTest, Timeout(170000)]
        public IEnumerator EveryBridgeOfTheCats_IsCrossed_ToAndFro()
        {
            LogAssert.ignoreFailingMessages = true;
            yield return Arrive("PawprintHarbor");
            var (hero, _, _) = Body();
            Vector2 home = hero.position, up = -WorldBodies.HeroFeet;
            var stuck = new List<string>();
            int over = 0, most = 0;
            for (int i = PawMap.Piers + 1; i < PawMap.Decks.Length; i++)                // the one before is a pier to sit on
            {
                var one = PawMap.Decks[i];
                Vector2 a = new Vector2(one[0], one[1]) + up, b = new Vector2(one[2], one[3]) + up;
                foreach (var (from, to) in new[] { (a, b), (b, a) })
                {
                    hero.position = from;
                    hero.transform.position = from;
                    Physics2D.SyncTransforms();
                    int turns = Cross(hero, to);
                    if (turns < 0) stuck.Add($"bridge {i} from {from - up} to {to - up}: no farther than {hero.position - up}");
                    else (over, most) = (over + 1, Mathf.Max(most, turns));
                }
            }
            hero.position = home;
            hero.transform.position = home;
            Debug.Log($"ON FOOT over the bridges: {over} times, the longest with {most} changes of the key");
            Assert.IsEmpty(stuck, string.Join("\n", stuck));
            Assert.AreEqual(2 * (PawMap.Decks.Length - PawMap.Piers - 1), over);
            Assert.LessOrEqual(most, 14, "a bridge like a flight of stairs");
        }
    }
}
#endif
