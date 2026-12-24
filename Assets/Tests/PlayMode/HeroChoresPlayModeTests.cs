#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Equipment;
using FantasyMerchant.Farm;
using FantasyMerchant.House;
using FantasyMerchant.Inventory;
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
    /// The hero can be seen planting, watering, harvesting, stroking and feeding, each in its own way: the figure steps up to the work and
    /// comes back, and the plant, the fruit, the food and the hearts are shown when the hands get there. What the work brings is unchanged.
    /// </summary>
    public sealed class HeroChoresPlayModeTests
    {
        private const string Pen = "hero-chores-test";
        private static readonly Vector2 Field = new(60f, -60f);                // far away from everything in the zone

        private readonly List<GameObject> made = new();
        private readonly HashSet<GameObject> lasting = new();
        private Scene before, zone;
        private PlayerStats hero;
        private WorldArtSkin figure;
        private Vector2 at;
        private AnimalFarmSystem farm;
        private float normal;

        private IEnumerator Open()
        {
            LogAssert.ignoreFailingMessages = true;
            before = SceneManager.GetActiveScene();
            normal = Time.captureDeltaTime;
            lasting.UnionWith(Lasting());
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity", new LoadSceneParameters(LoadSceneMode.Additive));
            zone = SceneManager.GetSceneByName("Main");
            SceneManager.SetActiveScene(zone);
            for (int i = 0; i < 6; i++) yield return null;
            // Let the scene finish its deferred position restore before moving to the isolated test plot.
            for (int i = 0; i < 50; i++) yield return null;
            PlayerPositionMainLateApplyBridge.CancelPendingApply();
            // A resumed save may be inside the house, whose movement bounds exclude the test field.
            if (HouseInteriorManager.Instance && HouseInteriorManager.Instance.IsInsideHouse)
            {
                HouseInteriorManager.Instance.ExitHouse();
                yield return null;
            }
            if (!HeroInventorySystem.Instance) Make("Bag").AddComponent<HeroInventorySystem>();
            if (!InventorySystem.Instance) Make("Stock").AddComponent<InventorySystem>();
            HeroInventorySystem.Instance.ClearAllBags();
            ActiveFarmToolStore.ResetForTests();
            ActiveSeedStore.ResetForTests();
            ActiveAnimalFeedStore.ResetForTests();
            ItemDatabase.EnsureLoaded();
            CropCatalog.EnsureLoaded();
            hero = PlayerStats.Instance;
            figure = WorldArtSkin.Of(hero.gameObject);
            at = Field;
            Time.captureDeltaTime = 1f / 30f;
            yield return Stay(.3f);
        }

        private GameObject Make(string name)
        {
            var node = new GameObject("__ChoresTest_" + name);
            made.Add(node);
            return node;
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            Time.captureDeltaTime = normal;
            ActiveFarmToolStore.ResetForTests();
            ActiveSeedStore.ResetForTests();
            ActiveAnimalFeedStore.ResetForTests();
            EquipmentDurabilityStore.ClearForTests();
            if (HeroInventorySystem.Instance) HeroInventorySystem.Instance.ClearAllBags();
            Clear();
            if (farm) farm.ApplySaveSnapshots(System.Array.Empty<AnimalFarmPenSnapshot>());
            foreach (GameObject node in made) if (node) Object.Destroy(node);
            made.Clear();
            if (before.IsValid() && before.isLoaded) SceneManager.SetActiveScene(before);
            if (zone.isLoaded) yield return SceneManager.UnloadSceneAsync(zone);
            // The hero, the clock and the weather of the home zone outlive it; the next test starts without them, as this one did.
            foreach (GameObject node in Lasting()) if (!lasting.Contains(node)) Object.Destroy(node);
            lasting.Clear();
            yield return null;
        }

        private static GameObject[] Lasting()
        {
            var probe = new GameObject("__ChoresTest_Probe");
            Object.DontDestroyOnLoad(probe);
            GameObject[] all = probe.scene.GetRootGameObjects().Where(node => node != probe).ToArray();
            Object.DestroyImmediate(probe);
            return all;
        }

        private static void Clear() => WorldFarmTileSaveBridge.ApplyFromSaveFile(new GameSaveFile { worldFarmTiles = System.Array.Empty<WorldFarmTileSnapshot>() });

        private IEnumerator Stay(float seconds)
        {
            PlayerPositionMovementClampSafeSyncBridge.Sync(hero.gameObject, at);
            for (float end = Time.time + seconds; Time.time < end;)
            {
                hero.transform.position = at;
                yield return null;
            }
        }

        // The world is looked over a few times a second by the real clock, however fast the test runs.
        private IEnumerator Settle()
        {
            for (float end = Time.realtimeSinceStartup + .7f; Time.realtimeSinceStartup < end;)
            {
                hero.transform.position = at;
                yield return null;
            }
        }

        private WorldFarmTile Plot(WorldFarmTileState state, CropDefinition crop)
        {
            Vector2 cell = WorldFarmTileRules.CentreOf(WorldFarmTileRules.CellOf(Field + new Vector2(.7f, -.1f)));
            bool grows = state != WorldFarmTileState.Tilled;
            WorldFarmTileSaveBridge.ApplyFromSaveFile(new GameSaveFile
            {
                worldFarmTiles = new[]
                {
                    new WorldFarmTileSnapshot
                    {
                        worldX = cell.x, worldY = cell.y, state = state.ToString(), plantedCropId = grows ? crop.CropId : "", plantedSeedItemId = grows ? crop.SeedItemId : "",
                        harvestItemId = grows ? crop.HarvestItemId : "", harvestYieldCount = 1, requiredGrowthDays = 4, elapsedGrowthDays = state == WorldFarmTileState.Ready ? 4 : 0
                    }
                }
            });
            return Object.FindObjectsByType<WorldFarmTile>(FindObjectsSortMode.None).Single(tile => ((Vector2)tile.transform.position - cell).sqrMagnitude < .01f);
        }

        private static bool Grows(WorldFarmTile tile) => tile.transform.Find(WorldCrop.ChildName) is { } plant && plant.gameObject.activeSelf;

        private static string SoilOf(WorldFarmTile tile) => WorldArtSkin.Of(tile.gameObject).Id;

        /// <summary>What was seen while the hero worked.</summary>
        private sealed class Seen
        {
            public readonly HashSet<string> Poses = new(), Things = new();
            public float Furthest, Seconds, Nearest = float.MaxValue;
            public int Bits, Hearts;
        }

        // Keeps the hero in place until the arms are at rest; asks along the way.
        private IEnumerator Watch(Seen seen, float side, System.Action<float> also = null, Vector2? spot = null)
        {
            Vector3 home = figure.transform.localPosition;
            var arms = figure.GetComponent<WorldArms>();
            Assert.IsNotNull(arms, "the hero has no arms");
            float began = Time.time;
            yield return null;
            Assert.IsTrue(arms.Busy, "the hero's arms hang still");
            for (; arms.Busy && Time.time - began < 5f; seen.Seconds = Time.time - began)
            {
                Assert.AreEqual(side < 0f, figure.Picture.flipX, "the hero looks away from the work");
                seen.Poses.Add(figure.Picture.sprite.name);
                var tool = figure.transform.Find(WorldArms.ToolName).GetComponent<SpriteRenderer>();
                if (tool.enabled) seen.Things.Add(tool.sprite.name);
                seen.Furthest = Mathf.Max(seen.Furthest, arms.Stepped.magnitude);
                if (spot is { } there) seen.Nearest = Mathf.Min(seen.Nearest, ((Vector2)figure.transform.position - there).magnitude);
                seen.Bits = Mathf.Max(seen.Bits, Object.FindObjectsByType<WorldBit>(FindObjectsSortMode.None).Length);
                seen.Hearts = Mathf.Max(seen.Hearts, Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None).Count(sr => sr.name == AnimalPetHeartPopupRunner.HeartName));
                also?.Invoke(Time.time - began);
                hero.transform.position = at;
                yield return null;
            }
            Assert.IsFalse(arms.Busy, "the work never ends");
            yield return Stay(.1f);
            Assert.Less((figure.transform.localPosition - home).magnitude, .001f, "the figure did not come back to the hero");
            StringAssert.DoesNotContain(WorldArms.Suffix, figure.Picture.sprite.name);
            Assert.IsFalse(figure.transform.Find(WorldArms.ToolName).GetComponent<SpriteRenderer>().enabled, "something stays in the air");
            yield return Stay(1.2f);
            Assert.IsEmpty(Object.FindObjectsByType<WorldBit>(FindObjectsSortMode.None), "what fell stays for ever");
        }

        private static void Did(Seen seen, params int[] poses)
        {
            foreach (int pose in poses) Assert.IsTrue(seen.Poses.Any(p => p.EndsWith(WorldArms.Suffix + "-" + pose)), $"pose {pose} is missing: {string.Join(" ", seen.Poses)}");
        }

        [UnityTest]
        public IEnumerator PlantingWateringAndHarvesting_AreSeen()
        {
            yield return Open();
            DailyCycleSystem cycle = Object.FindFirstObjectByType<DailyCycleSystem>(FindObjectsInactive.Include);
            CropDefinition crop = new[] { "TomatoSeed", "CucumberSeed", "RedBeanSeed", "LettuceSeed", "GrassSeed", "GrapeSeed", "ChiliSeed", "AppleSeed", "CatnipSeed" }
                .Select(id => CropCatalog.TryGetBySeedItemId(id, out CropDefinition known) ? known : default)
                .First(known => known.CropId != null && !SeasonalCropPlantingRules.TryGetDenialMessage(known.CropId, cycle, known.CropId, out _));

            // The sprout comes up once the soil has been patted down.
            WorldFarmTile tile = Plot(WorldFarmTileState.Tilled, crop);
            yield return Settle();
            HeroInventorySystem.Instance.TryAddItem(FarmPlotHeroBagBridge.ResolveActiveHeroId(), crop.SeedItemId, 1);
            ActiveSeedStore.SetEquipped(crop.SeedItemId);
            tile.Interact();
            Assert.AreEqual(WorldFarmTileState.Seeded, tile.State, "the seed is in the ground at once");
            var seen = new Seen();
            float sprouted = 0f;
            yield return Watch(seen, 1f, age => { if (sprouted == 0f && Grows(tile)) sprouted = age; });
            Did(seen, 4, 5);
            Assert.IsEmpty(seen.Things, "nothing but the hands");
            Assert.Greater(seen.Bits, 1, "no seeds and no soil");
            Assert.That(sprouted, Is.InRange(.5f, 1.2f), "the sprout is not there when the hands are done");

            // The soil turns dark when the water gets there.
            HeroInventorySystem.Instance.TryAddItem(FarmPlotHeroBagBridge.ResolveActiveHeroId(), "WateringCan", 1);
            ActiveFarmToolStore.SetEquipped("WateringCan");
            WateringCanChargeRuntime.RefillToMax();
            Assert.AreEqual("soil_dry", SoilOf(tile));
            tile.Interact();
            Assert.IsTrue(tile.IsWateredToday, "watering failed");
            seen = new Seen();
            float wet = 0f;
            yield return Watch(seen, 1f, age => { if (wet == 0f && SoilOf(tile) == "soil_wet") wet = age; });
            Did(seen, 1);
            CollectionAssert.AreEquivalent(new[] { "i_WateringCan" }, seen.Things);
            Assert.Greater(seen.Bits, 3, "no water comes out");
            Assert.That(wet, Is.InRange(.2f, 1f), "the soil is not wet when the water gets there");

            // The plant stands until it is pulled, then its fruit is held up.
            Clear();
            yield return Stay(.1f);
            tile = Plot(WorldFarmTileState.Ready, crop);
            yield return Settle();
            Assert.IsTrue(Grows(tile));
            int had = FarmPlotHeroBagBridge.CountItem(crop.HarvestItemId);
            tile.Interact();
            Assert.Greater(FarmPlotHeroBagBridge.CountItem(crop.HarvestItemId), had, "the harvest is in the bag at once");
            seen = new Seen();
            float pulled = 0f;
            yield return Watch(seen, 1f, age => { if (pulled == 0f && !Grows(tile)) pulled = age; });
            Did(seen, 4, 5, 9);
            CollectionAssert.AreEquivalent(new[] { "i_" + crop.HarvestItemId }, seen.Things);
            Assert.That(pulled, Is.InRange(.2f, .8f), "the plant is not there until it is pulled");
        }

        [UnityTest]
        public IEnumerator StrokingAndFeeding_AreSeenWithEveryAnimal()
        {
            yield return Open();
            farm = Object.FindFirstObjectByType<AnimalFarmSystem>();
            if (!farm) farm = Make("Farm").AddComponent<AnimalFarmSystem>();
            farm.TryRegisterPen(Pen, AnimalFarmSystem.LivestockPenBuildingId);
            Assert.IsTrue(farm.TryGetPen(Pen, out AnimalPenState pen));
            GameObject yard = Make("Pen");
            yard.transform.position = Field + new Vector2(0f, 6f);
            yard.AddComponent<SpriteRenderer>().sprite = UnitWhiteSpriteRules.CreateUnitSprite(Texture2D.whiteTexture);
            yard.transform.localScale = new Vector3(4f, 3f, 1f);
            (string id, string feed)[] kinds = { ("AN001", "FlowerFeed"), ("AN002", "StrawFeed"), ("AN-NEW01", "StrawFeed"), ("AN-NEW02", "StrawFeed") };
            pen.slots[0].animalDefId = kinds[0].id;
            pen.slots[0].phase = AnimalFarmSlotPhase.IdleNeedsFeed;
            yard.AddComponent<LivestockPenWorldSlotsController>().Configure(Pen);
            WorldMovementLivestockPenBoundaryBridge.EnsureAllPenFences();
            SpriteRenderer[] squares = yard.GetComponentsInChildren<SpriteRenderer>().Where(one => one.name.StartsWith("PenWall_") || one.name.StartsWith("Edge_") || one.name == "PenInteriorFloor").ToArray();
            Assert.AreEqual(9, squares.Length);
            Assert.IsTrue(squares.All(one => one.forceRenderingOff), "the plain squares of a new pen are never seen");
            MethodInfo press = typeof(LivestockPenWorldAnimalInteract).GetMethod("Interact", BindingFlags.Instance | BindingFlags.NonPublic);
            for (int i = 0; i < kinds.Length; i++)
            {
                float side = i % 2 == 0 ? 1f : -1f;
                pen.slots[0].animalDefId = kinds[i].id;
                pen.slots[0].phase = AnimalFarmSlotPhase.IdleNeedsFeed;
                pen.slots[0].lastFedDayIndex = -1;
                pen.slots[0].affection = 1;
                yield return Settle();
                var animal = yard.GetComponentsInChildren<LivestockPenWorldAnimalInteract>().Single(one => one.SlotIndex == 0);
                Assert.AreEqual(kinds[i].id, animal.AnimalDefId);
                WorldArtSkin beast = WorldArtSkin.Of(animal.gameObject);
                at = (Vector2)beast.transform.position + new Vector2(-side * 1.2f, .2f);
                yield return Stay(.2f);
                Vector3 size = beast.transform.localScale;

                press.Invoke(animal, null);
                Assert.AreEqual(2, pen.slots[0].affection, "stroking it brings nothing");
                var seen = new Seen();
                yield return Watch(seen, side, _ => { if (beast.Loved) Assert.AreEqual(side > 0f, beast.Picture.flipX, kinds[i].id + " looks away"); }, beast.transform.position);
                Did(seen, 6, 7);
                Assert.IsEmpty(seen.Things);
                Assert.Greater(seen.Hearts, 1, "no hearts");
                Assert.Less(seen.Nearest, 2f, "the hand is nowhere near " + kinds[i].id);

                HeroInventorySystem.Instance.TryAddItem(FarmPlotHeroBagBridge.ResolveActiveHeroId(), kinds[i].feed, 1);
                ActiveAnimalFeedStore.SetEquipped(kinds[i].feed);
                press.Invoke(animal, null);
                Assert.AreEqual(0, FarmPlotHeroBagBridge.CountItem(kinds[i].feed), kinds[i].id + " was not fed");
                seen = new Seen();
                yield return Watch(seen, side);
                Did(seen, 7, 8);
                CollectionAssert.AreEquivalent(Enumerable.Range(0, 3).Select(k => $"hand_{kinds[i].feed}-{k}"), seen.Things, "the handful does not get smaller");
                Assert.Less((beast.transform.localScale - size).magnitude, .001f, kinds[i].id + " stays bent");
                Assert.Zero(Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None).Count(sr => sr.name == AnimalPetHeartPopupRunner.HeartName));
            }
        }

        [UnityTest]
        public IEnumerator WalkingOff_EndsTheWorkAtOnce()
        {
            yield return Open();
            HeroWork.Collect("ChickenEgg", at + new Vector2(1.1f, 0f));
            var arms = figure.GetComponent<WorldArms>();
            yield return Stay(.5f);
            Assert.IsTrue(arms.Busy);
            Assert.Greater(arms.Stepped.magnitude, .3f, "the figure stays where it is");
            at += new Vector2(-.5f, 0f);
            hero.transform.position = at;
            yield return Stay(.2f);
            Assert.IsFalse(arms.Busy, "the hero walks and works");
            Assert.AreEqual(Vector2.zero, arms.Stepped);
            StringAssert.DoesNotContain(WorldArms.Suffix, figure.Picture.sprite.name);
        }
    }
}
#endif
