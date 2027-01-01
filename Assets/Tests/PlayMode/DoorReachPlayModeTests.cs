#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Farm;
using FantasyMerchant.House;
using FantasyMerchant.Map;
using FantasyMerchant.Player;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>
    /// A door is solid, yet the hero gets close enough to use it (owner 2026-12-24). The hero walks as far as anybody can from where they stand,
    /// goes up to every door, gate, well and keeper there is, and E must then mean that one.
    /// </summary>
    public sealed class DoorReachPlayModeTests
    {
        private const float Step = .25f;

        // Whatever is used with E and stays where it is. What grows, drops or walks about has tests of its own.
        private static readonly HashSet<string> Used = new()
        {
            "BarnExitPortal", "LivestockBarnEntrance", "WellInteract", "FarmInteraction", "NolandLakeMerchantNpc", "MikChangShopInteractable",
            "UtilityBuildingInteractable", "HouseInteraction", "CityExitPortal", "TrashCanInteract", "LoanSharkShopEntrance", "LakeForestExitWarp",
            "LoanSharkApeCityInteractable", "ForestLakeZoneEntryWarp", "LakeNolandShopEntryDoor", "ShopInteriorDoor", "ForestExitPortal", "DungeonGate",
            "CommerceHubWarp", "ForestZoneWarp", "ZincraeNightMarketInteractable", "ZincraeNotePropInteractable", "NpcShopMerchantNpc", "KappaNpc",
            "DungeonFloorEscapeExitInteractable", "DungeonFloorExitPortalInteractable", "DungeonFloorStairsInteractable", "DungeonFloorDescendWarpInteractable",
            "DungeonTreasureChest",
        };

        private static readonly string[] Lots = { "RS001", "EC001", "SV001", "AM001", "PR001", "WT001", "UT001", "AF001", "FP001" };

        private PlacedBuildingSnapshot[] before;

        [UnityTearDown]
        public IEnumerator Leave()
        {
            if (before != null && BuildingSystem.Instance) BuildingSystem.Instance.RestorePlacementsFromSave(before);
            before = null;
            Scene last = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterTheDoors"));
            yield return SceneManager.UnloadSceneAsync(last);
        }

        [UnityTest]
        [Timeout(170000)]
        public IEnumerator EveryDoor_IsReached_AndAnswersToE([Values("Main", "CityIndoor", "ForestZone", "LakeZone", "Dungeon", "Barn")] string scene)
        {
            LogAssert.ignoreFailingMessages = true;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/" + scene + ".unity", new LoadSceneParameters(LoadSceneMode.Single));
            yield return new WaitForSecondsRealtime(1.5f);
            if (Object.FindFirstObjectByType<FantasyMerchant.Environment.GameClock>() is { } clock) clock.SetTime(11, 0);
            // Load restoration runs for 90 rendered frames. A wall-clock delay is insufficient on a busy QA machine.
            if (scene == "Main")
            {
                for (int frame=0; frame<120 && PlayerPositionMainLateApplyBridge.HasPendingRestore; frame++)
                    yield return null;
                Assert.False(PlayerPositionMainLateApplyBridge.HasPendingRestore, "Saved position never settled");
            }
            if (scene == "Main" && BuildingSystem.Instance)
            {
                before = BuildingSystem.Instance.CapturePlacementsForSave();
                BuildingSystem.Instance.RestorePlacementsFromSave(Lots.Select((id, i) => new PlacedBuildingSnapshot
                    { instanceGuid = $"door{i}-aaaa-bbbb", buildingId = id, worldX = -40f + i * 7f, worldY = -20f, placementSceneName = "Main", placedDay = 1 }).ToArray());
            }
            yield return new WaitForSecondsRealtime(1f);

            Rigidbody2D hero = GameObject.FindGameObjectsWithTag("Player").Select(o => o.GetComponent<Rigidbody2D>()).First(b => b && b.gameObject.activeInHierarchy);
            Collider2D own = hero.GetComponentInChildren<Collider2D>();
            Physics2D.SyncTransforms();
            float radius = WorldMovementBlockingRules.ResolveBodyRadius(hero, own);
            HashSet<Vector2Int> open = Walk(hero.position, own, radius);

            var shut = new List<string>();
            var seen = new List<string>();
            foreach (MonoBehaviour door in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
            {
                if (!Used.Contains(door.GetType().Name) || !door.isActiveAndEnabled) continue;
                Collider2D zone = door.GetComponents<Collider2D>().FirstOrDefault(c => c.isTrigger && c.enabled);
                if (!zone) continue;
                string name = $"{door.GetType().Name} {door.name} {(Vector2)door.transform.position}";
                Vector2 at = Vector2.positiveInfinity;
                float best = float.MaxValue;
                int room = 0;
                Bounds round = zone.bounds;
                for (int x = Mathf.FloorToInt((round.min.x - 1f) / Step); x <= Mathf.CeilToInt((round.max.x + 1f) / Step); x++)
                    for (int y = Mathf.FloorToInt((round.min.y - 1f) / Step); y <= Mathf.CeilToInt((round.max.y + 1f) / Step); y++)
                    {
                        if (!open.Contains(new Vector2Int(x, y))) continue;
                        Vector2 spot = new Vector2(x, y) * Step;
                        if ((zone.ClosestPoint(spot + own.offset) - spot - own.offset).magnitude > radius * .6f) continue;
                        room++;
                        float far = (spot - (Vector2)door.transform.position).sqrMagnitude;
                        if (far < best) (best, at) = (far, spot);
                    }
                if (best == float.MaxValue)
                {
                    var things = Physics2D.OverlapAreaAll((Vector2)round.min + Vector2.down, round.max).Where(c => !c.isTrigger).Select(c => $"{(c.transform.parent ? c.transform.parent.name + "/" : "")}{c.name} {c.bounds.min:0.0}..{c.bounds.max:0.0}");
                    shut.Add($"{name} cannot be reached, {round.min:0.0}..{round.max:0.0}: " + string.Join(", ", things));
                    continue;
                }
                if (room < 8) shut.Add($"{name} can only be used from {room} spots");
                foreach (WorldBody passer in WorldBodies.All.Where(b => b && b.transform.parent && b.transform.parent.name.StartsWith("Pedestrian_") && Vector2.Distance(b.Feet, at + WorldBodies.HeroFeet) < 1.5f).ToList())
                    passer.transform.parent.gameObject.SetActive(false); // the hero is set down here, not walked, and must not land on somebody
                foreach (SimpleEnemy monster in Object.FindObjectsByType<SimpleEnemy>(FindObjectsSortMode.None).Where(m => Vector2.Distance(m.transform.position, at) < 3f))
                    monster.gameObject.SetActive(false); // nor beside a monster, whose solid body would press against them
                ZoneSceneTeleport.ApplyToPlayer(hero.gameObject, at);
                PlayerPositionMovementClampSafeSyncBridge.Sync(hero.gameObject, at); // or whoever brushes past sends the hero back to where they last stood
                yield return new WaitForFixedUpdate();
                yield return new WaitForFixedUpdate();
                yield return null;
                Assert.Less(Vector2.Distance(hero.position, at), .3f, $"{scene}: the hero does not stay before {name}, but goes from {at} to {hero.position}; by them "
                    + string.Join(", ", WorldBodies.All.Where(b => Vector2.Distance(b.Feet, at) < 2.5f).Select(b => $"{b.transform.parent?.name}/{b.name} {b.Feet}"))
                    + "; " + string.Join(", ", Physics2D.OverlapCircleAll(at, 1f).Where(c => !c.isTrigger).Select(c => $"{c.name} {c.bounds.min:0.0}..{c.bounds.max:0.0}")));
                MonoBehaviour answers = Answers(hero.position);
                seen.Add($"{name}: {Mathf.Sqrt(best):0.00} away, {room} spots, E means {(answers ? answers.GetType().Name + " " + answers.name : "nothing")}");
                if (answers != door && !(answers && Vector2.Distance(answers.transform.position, door.transform.position) < 2.5f && Used.Contains(answers.GetType().Name))) shut.Add(seen[^1]);
            }
            Debug.Log($"[Doors] {scene}\n" + string.Join("\n", seen));
            Assert.IsNotEmpty(seen, scene);
            Assert.IsEmpty(shut, $"{scene}: " + string.Join("; ", shut));
        }

        /// <summary>The way down lies in the forest only. The old one of the home scene must be gone each time the hero comes home.</summary>
        [UnityTest]
        [Timeout(60000)]
        public IEnumerator Home_HasNoLeftoverDungeonGate_HoweverOftenTheHeroComesHome()
        {
            LogAssert.ignoreFailingMessages = true;
            foreach (string scene in new[] { "Main", "ForestZone", "Main", "CityIndoor", "Main" })
            {
                yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/" + scene + ".unity", new LoadSceneParameters(LoadSceneMode.Single));
                yield return new WaitForSecondsRealtime(.4f);
                int gates = Object.FindObjectsByType<DungeonGate>(FindObjectsSortMode.None).Count(g => g.isActiveAndEnabled);
                Assert.AreEqual(scene == "ForestZone" ? 1 : 0, gates, scene);
            }
        }

        /// <summary>People walk past every door. A hero who comes out of it just then, or goes in where something stands, is there and not in the middle of the map.</summary>
        [UnityTest]
        [Timeout(170000)]
        public IEnumerator SomebodyIsInTheWay_TheHeroStillArrivesWhereTheDoorLeads([Values("shop", "barn", "out of the house", "into the house")] string door)
        {
            LogAssert.ignoreFailingMessages = true;
            bool city = door == "shop";
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/" + (city ? "CityIndoor" : "Main") + ".unity", new LoadSceneParameters(LoadSceneMode.Single));
            for (int i = 0; i < 60 || i < 300 && PlayerPositionMainLateApplyBridge.HasPendingRestore; i++) yield return null;
            if (Object.FindFirstObjectByType<FantasyMerchant.Environment.GameClock>() is { } clock) clock.SetTime(11, 0);
            Vector2 there = city
                ? (Vector2)Object.FindObjectsByType<ShopInteriorDoor>(FindObjectsSortMode.None).First(one => one.TargetSceneName == "ShopInterior_Seed").transform.position + Vector2.down * 1.9f
                : HomeYardLayoutRules.Spots["House"].Use + Vector2.down * .5f;
            void Passer() // as solid as any of them
            {
                var one = new GameObject("Pedestrian_Passer") { tag = "Solid" };
                one.transform.position = there + new Vector2(-.45f, -.35f);
                one.AddComponent<CircleCollider2D>().radius = .3f;
                Physics2D.SyncTransforms();
            }
            void AsTheSceneOpens(Scene scene, LoadSceneMode mode) => Passer();
            if (door is "shop" or "barn") SceneManager.sceneLoaded += AsTheSceneOpens;
            try
            {
                if (door == "shop")
                {
                    ShopNavContext.SetEntering(there);
                    ShopInteriorExitPortal.ExitToCityIndoor();
                }
                else if (door == "barn")
                {
                    BarnNavContext.SetEntering("passer-test", there);
                    BarnExitPortal.ExitBarnToMain();
                }
                else
                {
                    Assert.IsTrue(HouseInteriorManager.Instance.TryEnterHouseFromDoor(there), "the house does not open");
                    for (int i = 0; i < 20; i++) yield return null;
                    if (door == "into the house")
                    {
                        Vector2 yard = there;
                        HouseInteriorManager.Instance.TryGetInteriorSpawnWorldPosition(out Vector3 room);
                        HouseInteriorManager.Instance.ExitHouse();
                        for (int i = 0; i < 20; i++) yield return null;
                        there = room;
                        Passer();
                        Assert.IsTrue(HouseInteriorManager.Instance.TryEnterHouseFromDoor(yard), "the house does not open again");
                    }
                    else
                    {
                        Passer();
                        HouseInteriorManager.Instance.ExitHouse();
                    }
                }
                for (int i = 0; i < 20 || i < 900 && SceneCurtain.Covers; i++) yield return null;
                for (int i = 0; i < 60; i++) yield return null;
            }
            finally
            {
                SceneManager.sceneLoaded -= AsTheSceneOpens;
            }
            Vector2 hero = PlayerStats.Instance.transform.position;
            Debug.Log($"[Doors] {door}: somebody is in the way, the hero stands at {hero}, the door leads to {there}");
            Assert.IsNotNull(GameObject.Find("Pedestrian_Passer"), "nobody was there");
            Assert.Less(Vector2.Distance(hero, there), .8f, door + ": the hero was sent somewhere else");
            if (HouseInteriorManager.Instance && HouseInteriorManager.Instance.IsInsideHouse) HouseInteriorManager.Instance.ExitHouse();
        }

        /// <summary>
        /// Trees give way to what the hero builds, and what they have dug up is gone. Both have to be so before the hero is back: a tree that stands there for one moment more sends them
        /// to the middle of the map. Out of the barn, off the cat wagon, and back to where a rock was.
        /// </summary>
        [UnityTest]
        [Timeout(120000)]
        public IEnumerator WhatIsGone_IsGoneBeforeTheHeroIsBack([Values("barn", "wagon", "where a rock was at home", "where a rock was in the forest")] string way)
        {
            LogAssert.ignoreFailingMessages = true;
            bool rock = way.StartsWith("where a rock was");
            string home = way.EndsWith("forest") ? "ForestZone" : "Main";
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/" + home + ".unity", new LoadSceneParameters(LoadSceneMode.Single));
            for (int i = 0; i < 60 || i < 300 && PlayerPositionMainLateApplyBridge.HasPendingRestore; i++) yield return null;
            var body = PlayerStats.Instance.GetComponent<Rigidbody2D>();
            var own = body.GetComponent<Collider2D>();
            float radius = WorldMovementBlockingRules.ResolveBodyRadius(body, own);
            // In the middle of something solid, where the hero has room as soon as it is gone.
            bool Takes(Collider2D solid)
            {
                if (!solid || !solid.enabled || solid.isTrigger) return false;
                Vector2 middle = solid.bounds.center;
                if (!WorldMovementBlockingRules.WouldBlockPosition(middle, radius, 0, own)) return false;
                solid.enabled = false;
                bool room = !WorldMovementBlockingRules.WouldBlockPosition(middle, radius + .2f, 0, own);
                solid.enabled = true;
                return room;
            }
            var keeper = Object.FindFirstObjectByType<SceneryGather>();
            var thing = keeper.Things.LastOrDefault(one => one.Stands && !one.Across && one.Kind == (rock ? SceneryKind.Rock : SceneryKind.Tree) && one.Foot.magnitude is > 6f and < 30f && Takes(one.Solid));
            Assert.IsNotNull(thing, "nothing stands free in " + home);
            Vector2 there = thing.Solid.bounds.center;
            void Pen(Scene scene, LoadSceneMode mode) // as the building system puts it back
            {
                var pen = new GameObject("Placed_AF001_garden");
                pen.transform.position = there + Vector2.up * 1.5f;
                var box = pen.AddComponent<BoxCollider2D>();
                box.size = Vector2.one * 4f;
                box.isTrigger = true;
            }
            if (!rock) SceneManager.sceneLoaded += Pen;
            else FarmGatherDepletionStore.MarkDepleted(home + "~", thing.Foot * 10f, FantasyMerchant.Environment.DailyCycleSystem.Instance ? FantasyMerchant.Environment.DailyCycleSystem.Instance.TotalDaysElapsed : 0);
            try
            {
                if (way == "barn")
                {
                    BarnNavContext.SetEntering("garden-test", there);
                    BarnExitPortal.ExitBarnToMain();
                }
                else ZoneSceneTeleport.LoadSceneWithSpawn(home, there);
                while (keeper) yield return null;
                for (int i = 0; i < 20 || i < 900 && SceneCurtain.Covers; i++) yield return null;
                for (int i = 0; i < 60; i++) yield return null;
            }
            finally
            {
                SceneManager.sceneLoaded -= Pen;
                FarmGatherDepletionStore.ClearDepleted(home + "~", thing.Foot * 10f);
            }
            Vector2 hero = PlayerStats.Instance.transform.position;
            Debug.Log($"[Doors] {way}: {thing.Id} stood at {thing.Foot}, the hero left from {there} and stands at {hero}");
            Assert.Less(Vector2.Distance(hero, there), .8f, way + ": the hero was sent somewhere else");
        }

        /// <summary>What bars the hero's way at the very first step in a scene, and at the end of its first picture: that is when the guards look.</summary>
        private sealed class FirstLook : MonoBehaviour
        {
            public readonly Dictionary<Collider2D, (string Name, Bounds Room)> Seen = new();
            private bool stepped, drawn;

            public static bool Bars(Collider2D one) => one && one.enabled && one.gameObject.activeInHierarchy && !one.isTrigger && WorldMovementTagBlockingRules.HasSolidTag(one.transform)
                && !WorldMovementActorRootRules.TryResolveActorRoot(one, out _) && !WorldMovementBlockingRules.IsIgnoredCollider(one, null);

            private void FixedUpdate()
            {
                if (!stepped) Look();
                stepped = true;
            }

            private void LateUpdate()
            {
                if (!drawn) Look();
                drawn = true;
            }

            public static Collider2D[] Now() => FindObjectsByType<Collider2D>(FindObjectsSortMode.None).Where(Bars).ToArray();

            private void Look()
            {
                foreach (Collider2D one in Now()) Seen[one] = ($"{(one.transform.parent ? one.transform.parent.name + "/" : "")}{one.name} at {(Vector2)one.bounds.center}, {(Vector2)one.bounds.size}", one.bounds);
            }
        }

        /// <summary>
        /// Whatever bars the way as a scene opens and is put away a moment later sends a hero who comes back to that place to the middle of the map. So nothing may: what is there at the
        /// first step is there later too. Twice over, for the second time a scene opens the game is already running, and what the player built stands in the garden.
        /// </summary>
        [UnityTest]
        [Timeout(120000)]
        public IEnumerator WhatBarsTheWay_AsASceneOpens_BarsItLaterToo([Values("Main", "CityIndoor", "ForestZone", "LakeZone", "Barn", "Pearlmere", "Plumhollow", "PawprintHarbor",
            "ShopInterior_Seed", "ShopInterior_Livestock", "ShopInterior_Material", "ShopInterior_Building", "ShopInterior_Pharmacy", "ShopInterior_Cake", "ShopInterior_Fortune",
            "ShopInterior_Pet", "ShopInterior_Brewery", "ShopInterior_Fishing", "ShopInterior_OrangeFarm", "ShopInterior_FishFarm", "ShopInterior_Wedding", "ShopInterior_Construction",
            "ShopInterior_ApeLoan")] string place)
        {
            LogAssert.ignoreFailingMessages = true;
            var gone = new List<string>();
            for (int time = 1; time <= 2; time++)
            {
                if (time == 2 && place == "Main" && BuildingSystem.Instance)
                {
                    before = BuildingSystem.Instance.CapturePlacementsForSave();
                    BuildingSystem.Instance.RestorePlacementsFromSave(Lots.Select((id, i) => new PlacedBuildingSnapshot
                        { instanceGuid = $"yard{i}-aaaa-bbbb", buildingId = id, worldX = -40f + i * 10f, worldY = i % 2 == 0 ? -14f : 9f, placementSceneName = "Main", placedDay = 1 }).ToArray());
                }
                FirstLook look = null;
                void Watch(Scene scene, LoadSceneMode mode) => look = new GameObject(nameof(FirstLook)).AddComponent<FirstLook>();
                SceneManager.sceneLoaded += Watch;
                yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/" + place + ".unity", new LoadSceneParameters(LoadSceneMode.Single));
                SceneManager.sceneLoaded -= Watch;
                for (int i = 0; i < 60; i++) yield return null;
                if (place != "Barn") Assert.Greater(look.Seen.Count, 0, "nothing bars the way in " + place); // the barn has no walls of its own
                Collider2D[] later = FirstLook.Now();
                foreach (var seen in look.Seen)
                    if (!later.Contains(seen.Key) && !later.Any(one => (one.bounds.center - seen.Value.Room.center).magnitude < .1f && (one.bounds.size - seen.Value.Room.size).magnitude < .1f))
                        gone.Add($"time {time}: {seen.Value.Name}");
                Debug.Log($"[Doors] {place}, time {time}: {look.Seen.Count} things bar the way at once, {gone.Count} are gone a moment later: {string.Join("; ", gone)}");
            }
            Assert.IsEmpty(gone, string.Join("\n", gone));
        }

        /// <summary>
        /// A save from before a house was built there, or from a place that is gone, still does not leave the hero in the wall or in the dark. Nor does it when they leave the city while
        /// the save still holds them in place. Nobody is set down in somebody else: while one of the people walks past on the way back, the hero waits, and is there as soon as they have gone.
        /// </summary>
        [UnityTest]
        [Timeout(150000)]
        public IEnumerator SetDownInAWallOrOffTheMap_TheHeroIsStillBroughtBack([Values("settled", "just opened", "somebody stands there")] string game)
        {
            LogAssert.ignoreFailingMessages = true;
            if (game == "just opened")
            {
                yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity", new LoadSceneParameters(LoadSceneMode.Single));
                for (int i = 0; i < 30; i++) yield return null;
                PlayerPositionMainLateApplyBridge.ScheduleApply(PlayerStats.Instance.transform.position);
                Assert.IsTrue(PlayerPositionMainLateApplyBridge.HasPendingRestore, "the save does not hold the hero");
            }
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/CityIndoor.unity", new LoadSceneParameters(LoadSceneMode.Single));
            for (int i = 0; i < 60; i++) yield return null;
            Transform shop = Object.FindObjectsByType<ShopInteriorDoor>(FindObjectsSortMode.None).First(one => one.TargetSceneName == "ShopInterior_Seed").transform;
            Vector2 street = shop.position + Vector3.down * 1.9f;
            var own = PlayerStats.Instance.GetComponent<Collider2D>();
            float radius = WorldMovementBlockingRules.ResolveBodyRadius(PlayerStats.Instance.GetComponent<Rigidbody2D>(), own);
            bool Back() => Vector2.Distance(PlayerStats.Instance.transform.position, street) < 1f;
            foreach (Vector2 wrong in new[] { (Vector2)shop.position, new Vector2(0f, 838f) })
            {
                ZoneSceneTeleport.ApplyToPlayer(street);
                for (int i = 0; i < 5; i++) yield return null;
                GameObject passer = null;
                if (game == "somebody stands there")
                {
                    passer = new GameObject("Pedestrian_Passer") { tag = "Solid" };
                    passer.transform.position = street + new Vector2(-.45f, -.35f);
                    passer.AddComponent<CircleCollider2D>().radius = .3f;
                    Physics2D.SyncTransforms();
                }
                ZoneSceneTeleport.ApplyToPlayer(wrong);
                if (passer)
                {
                    for (int i = 0; i < 60; i++) yield return null;
                    Object.Destroy(passer);
                }
                int waited = 0;
                for (int i = 0; i < 20; i++) // only those count in which nobody stands on the way back
                {
                    while (!Back() && WorldMovementBlockingRules.WouldBlockPosition(street, radius, 0, own) && waited++ < 1800) yield return null;
                    yield return null;
                }
                Vector2 hero = PlayerStats.Instance.transform.position;
                Debug.Log($"[Doors] set down at {wrong}, somebody was on the way back for {waited} frames, the hero stands at {hero}");
                Assert.IsTrue(Back(), $"the hero stays at {hero}");
            }
        }

        // Every spot the hero gets to on foot, a quarter of a step apart.
        private static HashSet<Vector2Int> Walk(Vector2 from, Collider2D own, float radius)
        {
            Vector2Int start = Vector2Int.RoundToInt(from / Step);
            var open = new HashSet<Vector2Int> { start };
            var next = new Queue<Vector2Int>();
            next.Enqueue(start);
            var been = new HashSet<Vector2Int>(open);
            List<WorldBody> folk = WorldBodies.All.Where(b => b && b.Stands).ToList();
            Vector2 feet = WorldBodies.HeroFeet;
            while (next.Count > 0 && open.Count < 260000)
            {
                Vector2Int at = next.Dequeue();
                foreach (Vector2Int way in new[] { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right })
                {
                    Vector2Int to = at + way;
                    if (!been.Add(to)) continue;
                    Vector2 spot = (Vector2)to * Step;
                    if (WorldMovementBlockingRules.WouldBlockPosition(spot, radius, 0, own)) continue;
                    if (folk.Any(b => WorldBodies.Enters(spot + feet + Vector2.one * 9f, spot + feet, b.Feet, b.Room))) continue;
                    open.Add(to);
                    next.Enqueue(to);
                }
            }
            return open;
        }

        // The one the E key would go to from here.
        private static MonoBehaviour Answers(Vector2 at)
        {
            const BindingFlags any = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
            object chosen = typeof(InteractionManager).GetMethod("PickClosest", any).Invoke(InteractionManager.Instance, new object[] { (Vector3)at });
            return chosen?.GetType().GetField("owner", any).GetValue(chosen) as MonoBehaviour;
        }
    }
}
#endif
