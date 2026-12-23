#if UNITY_EDITOR
using FantasyMerchant.Map;
using FantasyMerchant.World;
using FantasyMerchant.UI;
using System.Collections;
using FantasyMerchant.Ambient;
using NUnit.Framework;
using FantasyMerchant.Environment;
using UnityEngine.UI;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.PlayMode
{
    public sealed class MarketSidewalkPlayModeTests
    {
        [UnityTest]
        public IEnumerator CityIndoor_ResidentsWalkOnVisiblePavement()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/CityIndoor.unity",
                new LoadSceneParameters(LoadSceneMode.Additive));
            yield return null;
            Transform crowd = GameObject.Find(PedestrianPopulationRules.PedestriansRootName).transform;
            Assert.Greater(crowd.childCount, 0);
            var starts = new Vector3[crowd.childCount];
            for (int i = 0; i < starts.Length; i++)
                starts[i] = crowd.GetChild(i).position;

            bool moved = false;
            for (int frame = 0; frame < 60; frame++)
            {
                yield return null;
                for (int i = 0; i < starts.Length; i++)
                {
                    Vector3 point = crowd.GetChild(i).position;
                    Bounds road = GameObject.Find($"MarketSidewalk_{i % 3}").GetComponent<SpriteRenderer>().bounds;
                    Assert.IsTrue(road.Contains(point), $"Pedestrian {i} at {point} outside {road}");
                    moved |= (starts[i] - point).sqrMagnitude > 0.000001f;
                }
            }
            Assert.IsTrue(moved);
        }

        [UnityTest]
        public IEnumerator VisibleResident_SpeaksThaiAndStopsWhenWeatherChanges()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/CityIndoor.unity",
                new LoadSceneParameters(LoadSceneMode.Additive));
            yield return null;
            var crowd = GameObject.Find(PedestrianPopulationRules.PedestriansRootName).transform;
            var host = new GameObject("MarketTest");
            SceneManager.MoveGameObjectToScene(host, crowd.gameObject.scene);
            var weather = FantasyMerchant.Farm.DailyCycleEnvironmentResolver.ResolveWeatherSystem(DailyCycleSystem.Instance)
                ?? host.AddComponent<WeatherSystem>();
            var oldSky = weather.CurrentWeather;
            weather.RestoreSavedWeather(WeatherType.Freezing);
            host.AddComponent<SeasonSystem>().Initialize(81);
            var backdrop = Object.FindFirstObjectByType<OnboardingEntryWorldBackdropBridge>();
            bool restoreBackdrop = backdrop && backdrop.enabled;
            var original = Camera.main;
            Camera cam = host.AddComponent<Camera>();
            host.tag = "MainCamera";
            bool restoreCamera = original && original != cam;
            try
            {
                if (restoreBackdrop) backdrop.enabled = false;
                if (restoreCamera) original.enabled = false;
                cam.orthographic = true;
                cam.orthographicSize = 12;
                cam.aspect = 1.6f;
                cam.transform.position = crowd.GetChild(0).position + Vector3.back * 10;
                if (WelcomeModal.IsVisible) WelcomeModal.Hide();
                if (OnboardingTitleScreenModal.IsVisible) OnboardingTitleScreenModal.Hide();
                float timeout = Time.time + 9;
                while (Time.time < timeout && !GameObject.Find("ResidentLine")) yield return null;
                yield return null;
                var line = GameObject.Find("ResidentLine");
                Assert.IsNotNull(line, $"main={Camera.main} camera={cam.transform.position}, first={crowd.GetChild(0).position}, blocked={FantasyMerchant.UI.InteractionHintSuppressRules.ShouldSuppressHintsRuntime()}, hero={FantasyMerchant.UI.HeroSpeechBubbleSingleActiveGuardRules.HasActiveBubble}, sky={weather.CurrentWeather}");
                Text label = line.GetComponent<Text>();
                Assert.IsTrue(label.font.HasCharacter('ก'), label.font.name);
                Assert.IsFalse(label.raycastTarget);
                Assert.IsTrue(label.cachedTextGenerator.vertexCount > 4);
                StringAssert.IsMatch("หนาว|กองไฟ|เตาผิง|ซุป", label.text);
                weather.RestoreSavedWeather(WeatherType.Scorching);
                yield return null;
                yield return null;
                Assert.IsFalse(line.activeSelf);
            }
            finally
            {
                if (weather) weather.RestoreSavedWeather(oldSky);
                if (restoreCamera && original) original.enabled = true;
                if (restoreBackdrop && backdrop) backdrop.enabled = true;
            }
        }

        [UnityTest]
        public IEnumerator RushHour_ResidentsYieldBrowseAndLeaveWithoutOverlap()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/CityIndoor.unity",
                new LoadSceneParameters(LoadSceneMode.Additive));
            yield return null;
            Scene market = SceneManager.GetSceneByName("CityIndoor");
            var root = GameObject.Find(PedestrianPopulationRules.PedestriansRootName).transform;
            float original = Time.captureDeltaTime;
            var visible = new System.Collections.Generic.List<Vector3>();
            bool stopped = false, resumed = false;
            FantasyMerchant.NPC.ShopNpcWander shopper = null;
            try
            {
                Time.captureDeltaTime = .1f;
                foreach (int target in new[] { 30, 3, 28 })
                {
                    // Ask for 31 in the first wave to exercise overflow protection.
                    PedestrianPopulationTransitionCoordinator.ApplyTargetCount(market, target == 30 ? 31 : target);
                    PedestrianPopulationTransitionCoordinator.ApplyTargetCount(market, target);
                    int stable = 0;
                    for (int frame = 0; frame < 900 && stable < 100; frame++)
                    {
                        yield return null;
                        visible.Clear();
                        foreach (Transform person in root)
                        {
                            if (!person.GetComponent<SpriteRenderer>().enabled) continue;
                            Vector3 p = person.position;
                            foreach (Vector3 other in visible)
                                if (Mathf.Abs(other.x - p.x) < 1f && Mathf.Abs(other.y - p.y) < 1f)
                                    Assert.Fail($"Overlap at {p} and {other}, frame {frame}, target {target}");
                            visible.Add(p);
                            if (!stopped && person.TryGetComponent<FantasyMerchant.NPC.ShopNpcWander>(out var walk)
                                && walk.enabled && walk.Browsing)
                            {
                                shopper = walk;
                                stopped = true;
                            }
                        }
                        if (shopper && shopper.enabled && !shopper.Browsing) resumed = true;
                        if (!PedestrianPopulationTransitionCoordinator.IsBusy) stable++;
                    }
                    if (PedestrianPopulationTransitionCoordinator.IsBusy)
                        foreach (Transform child in root)
                            Debug.Log($"Queue {child.name} {child.position} visible={child.GetComponent<SpriteRenderer>().enabled} in={child.GetComponent<PedestrianWalkInTransition>() != null} out={child.GetComponent<PedestrianWalkAwayTransition>() != null}");
                    Assert.IsFalse(PedestrianPopulationTransitionCoordinator.IsBusy, $"Blocked at {target}");
                    Assert.AreEqual(target, root.childCount);
                }
                Assert.IsTrue(stopped && resumed);
            }
            finally { Time.captureDeltaTime = original; }
        }

        [UnityTest]
        public IEnumerator MarketGardens_DoNotBlockStoresOrResidents()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/CityIndoor.unity",
                new LoadSceneParameters(LoadSceneMode.Additive));
            for (int i = 0; i < 6; i++) yield return null;
            var garden = GameObject.Find("StreetGardens").transform;
            var blocks = garden.GetComponentsInChildren<BoxCollider2D>();
            // 18 gaps between shops with a tree, a bush and a stone, 15 lamps, and 18 trees and benches by the lots.
            Assert.AreEqual(87, blocks.Length);
            Physics2D.SyncTransforms();
            foreach (var hit in blocks)
            {
                Assert.IsTrue(hit.CompareTag("Solid"));
                Assert.IsFalse(hit.isTrigger);
                Assert.IsTrue(WorldMovementTagBlockingRules.OverlapsSolid(hit.bounds.center, .1f, null));
                Assert.IsFalse(CityIndoorCommercialZoneLayoutRules.IsWorldPositionInBuildingPad(hit.bounds.center), hit.name + " takes up a building lot");
                if (hit.name.StartsWith("Park")) continue;
                Assert.Less(hit.bounds.max.x, -1);
                foreach (var row in CityIndoorSidewalkPathLayoutRules.GetMarketRowWaypointPaths())
                    Assert.Greater(Mathf.Abs(row[0].y - hit.bounds.center.y), 1.8f + hit.bounds.extents.y);
            }
            var atlas = WorldArt.Atlas;
            Assert.AreEqual(FilterMode.Point, atlas.filterMode);
            Assert.AreEqual(2048, atlas.width);
            var original = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(garden.gameObject.scene);
            try
            {
                var player = GameObject.Find("Player");
                var col = player.GetComponent<Collider2D>();
                float radius = WorldMovementBlockingRules.ResolveBodyRadius(player.GetComponent<Rigidbody2D>(), col);
                var cells = new System.Collections.Generic.Queue<Vector2Int>();
                var visited = new System.Collections.Generic.HashSet<Vector2Int>();
                cells.Enqueue(Vector2Int.RoundToInt((Vector2)CityIndoorCommercialZoneLayoutRules.CitySpawnInFrontOfMainExit * 2));
                Vector2Int[] directions = {Vector2Int.left, Vector2Int.right, Vector2Int.up, Vector2Int.down};
                while (cells.Count > 0)
                {
                    var p = cells.Dequeue();
                    if (!visited.Add(p)) continue;
                    foreach (var delta in directions)
                    {
                        var q = p + delta;
                        if (q.x < -70 || q.x > 2 || q.y < -32 || q.y > 24 || visited.Contains(q)) continue;
                        Vector2 to = (Vector2)q * .5f;
                        if (WorldMovementBlockingRules.ResolveMovement((Vector2)p * .5f, to, radius,
                            player.GetInstanceID(), col) == to) cells.Enqueue(q);
                    }
                }
                int doors = 0;
                foreach (var shop in ShopInteriorRegistry.Interiors)
                {
                    var door = GameObject.Find(shop.DoorName).transform;
                    Assert.AreSame(atlas, door.Find("PixelArt").GetComponent<SpriteRenderer>().sprite.texture);
                    Assert.IsTrue(door.GetComponent<SpriteRenderer>().forceRenderingOff, shop.DoorName + " square covers its art");
                    Bounds entry = door.GetComponent<Collider2D>().bounds;
                    Assert.IsTrue(HomeYardPlayModeTests.Touches(visited, entry, radius, player.GetComponent<Rigidbody2D>(), col),
                        $"{shop.DoorName} cannot be used at {entry}");
                    doors++;
                }
                Assert.AreEqual(15, doors);
            }
            finally { SceneManager.SetActiveScene(original); }
            var cats = garden.GetComponentsInChildren<MarketWalkerArt>();
            Assert.AreEqual(3, cats.Length);
            var starts = System.Array.ConvertAll(cats, cat => cat.transform.position);
            yield return new WaitForSeconds(.35f);
            for (int i = 0; i < cats.Length; i++)
            {
                Assert.AreNotEqual(starts[i].x, cats[i].transform.position.x);
                Assert.AreEqual(starts[i].y, cats[i].transform.position.y);
                Assert.AreSame(Resources.Load<Texture2D>("CoastMarket"), cats[i].GetComponent<SpriteRenderer>().sprite.texture);
            }
            var crowd = GameObject.Find(PedestrianPopulationRules.PedestriansRootName).transform;
            foreach (Transform person in crowd)
                Assert.AreSame(atlas, person.Find("PixelArt").GetComponent<SpriteRenderer>().sprite.texture);
        }

        [UnityTearDown]
        public IEnumerator UnloadMarket()
        {
            Scene scene = SceneManager.GetSceneByName("CityIndoor");
            if (scene.isLoaded)
                yield return SceneManager.UnloadSceneAsync(scene);
        }
    }
}
#endif
