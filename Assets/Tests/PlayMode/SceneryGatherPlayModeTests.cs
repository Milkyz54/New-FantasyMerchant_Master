#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Equipment;
using FantasyMerchant.Farm;
using FantasyMerchant.House;
using FantasyMerchant.Inventory;
using FantasyMerchant.Map;
using FantasyMerchant.NPC;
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
    /// <summary>
    /// In all four outdoor zones: trees, rocks and logs stop the hero and grass does not; each is gathered with its own tool, leaves
    /// the way it should and grows back after its days. And the forest's water runs, with fish that jump in it.
    /// </summary>
    public sealed class SceneryGatherPlayModeTests
    {
        private readonly List<Collider2D> elsewhere = new();
        private readonly List<GameObject> keepers = new();
        private readonly List<GameObject> made = new();
        private Scene before, zone;
        private int dayBefore;
        private DailyCycleSystem days;

        private IEnumerator Open(string scene)
        {
            LogAssert.ignoreFailingMessages = true;
            before = SceneManager.GetActiveScene();
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/" + scene + ".unity", new LoadSceneParameters(LoadSceneMode.Additive));
            zone = SceneManager.GetSceneByName(scene);
            SceneManager.SetActiveScene(zone);
            // A save that the test before has put back sets its hero down in Main a while later and holds them there.
            for (int i = 0; i < 6 || i < 200 && (FantasyMerchant.Core.PlayerPositionPendingRestoreBridge.HasPending || FantasyMerchant.Core.PlayerPositionMainLateApplyBridge.HasPendingRestore); i++) yield return null;
            foreach (Collider2D other in Object.FindObjectsByType<Collider2D>(FindObjectsSortMode.None))
                if (other.enabled && other.gameObject.scene != zone) { other.enabled = false; elsewhere.Add(other); }
            // Nor may a shopkeeper of the scene below, which lies at the same place, offer the wares of the shop beside a tree.
            foreach (MonoBehaviour keeper in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
                if (keeper is ConstructionShopNpc or WeddingShopNpc && keeper.gameObject.scene != zone) { keeper.gameObject.SetActive(false); keepers.Add(keeper.gameObject); }
            if (!HeroInventorySystem.Instance) Make("Bag").AddComponent<HeroInventorySystem>();
            days = DailyCycleSystem.Instance ? DailyCycleSystem.Instance : Make("Days").AddComponent<DailyCycleSystem>();
            dayBefore = days.TotalDaysElapsed;
            FarmGatherDepletionStore.ResetForTests();
            ActiveFarmToolStore.ResetForTests();
            HeroInventorySystem.Instance.ClearAllBags();
            ItemDatabase.EnsureLoaded();
            FantasyMerchant.Sea.SeaSaveBridge.Now.boatSeen = true;               // or the scene of the boat's first morning stops the time in the middle of the work
            yield return null;
        }

        private GameObject Make(string name)
        {
            var node = new GameObject("__GatherTest_" + name);
            made.Add(node);
            return node;
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            foreach (Collider2D other in elsewhere) if (other) other.enabled = true;
            elsewhere.Clear();
            foreach (GameObject keeper in keepers) if (keeper) keeper.SetActive(true);
            keepers.Clear();
            FarmGatherDepletionStore.ResetForTests();
            ActiveFarmToolStore.ResetForTests();
            EquipmentDurabilityStore.ClearForTests();
            if (HeroInventorySystem.Instance) HeroInventorySystem.Instance.ClearAllBags();
            if (days) days.ApplyLoadedTotalDaysElapsed(dayBefore);
            foreach (GameObject node in made) if (node) Object.Destroy(node);
            made.Clear();
            if (before.IsValid() && before.isLoaded) SceneManager.SetActiveScene(before);
            if (zone.isLoaded) yield return SceneManager.UnloadSceneAsync(zone);
        }

        private static void Hold(string tool)
        {
            if (FarmPlotHeroBagBridge.CountItem(tool) <= 0) Assert.IsTrue(HeroInventorySystem.Instance.TryAddItem(FarmPlotHeroBagBridge.ResolveActiveHeroId(), tool, 1), tool);
            EquipmentDurabilityStore.SetCurrent(tool, 100);
            ActiveFarmToolStore.SetEquipped(tool);
        }

        // Waits with the hero held in place, whatever the zone would do with someone set down there.
        // By the game's own clock: one frame that takes long would use up the computer's time before the game has looked around even once.
        private static IEnumerator Stay(PlayerStats hero, Vector2 at, float s)
        {
            for (float end = Time.unscaledTime + s; Time.unscaledTime < end;)
            {
                hero.transform.position = at;
                yield return null;
            }
            hero.transform.position = at;
        }

        // The zone puts a hero who stands in something back where there was room, so the test only uses places with room.
        private static Vector2 Room(Vector2 around, float least, float most, Collider2D own)
        {
            if (Room(around, least, most, own, out Vector2 spot)) return spot;
            Assert.Fail("no room beside " + around);
            return default;
        }

        private static bool Room(Vector2 around, float least, float most, Collider2D own, out Vector2 spot)
        {
            for (float far = least; far <= most; far += .1f)
                for (int i = 0; i < 24; i++)
                {
                    float a = Mathf.PI + i * Mathf.PI / 12f;
                    spot = around + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * far;
                    if (!WorldMovementTagBlockingRules.OverlapsSolid(spot, .52f, own) && !LakeBridgeWalkableRules.BlocksHeroMovement(spot)) return true;
                }
            spot = default;
            return false;
        }

        [UnityTest]
        public IEnumerator EverythingThatGrows_CanBeGathered_AndComesBack([Values("Main", "ForestZone", "LakeZone", "CityIndoor")] string scene)
        {
            yield return Open(scene);
            SceneryGather keeper = Object.FindObjectsByType<SceneryGather>(FindObjectsSortMode.None).Single(k => k.gameObject.scene == zone);
            PlayerStats hero = PlayerStats.Instance;
            Assert.IsNotNull(hero);
            Physics2D.SyncTransforms();
            Assert.Greater(keeper.Things.Count(t => t.Kind == SceneryKind.Tree), 40, "trees");
            Assert.Greater(keeper.Things.Count(t => t.Kind == SceneryKind.Grass), 10, "grass");
            Assert.Greater(keeper.Things.Count(t => t.Kind == SceneryKind.Rock), 3, "rocks");
            if (scene != "CityIndoor") Assert.Greater(keeper.Things.Count(t => t.Kind == SceneryKind.Log), 0, "logs");

            var own = hero.GetComponentInChildren<Collider2D>();
            foreach (SceneryGather.Thing thing in keeper.Things)
            {
                if (!thing.Stands) continue;
                bool toWalkOn = thing.Id.StartsWith("tallgrass") || thing.Id.StartsWith("dunegrass");
                if (toWalkOn) Assert.IsNull(thing.Solid, thing.Id + " stops the hero at " + thing.Foot);
                // The islets out at sea and the like are nobody's way.
                else if (thing.Kind != SceneryKind.Grass && thing.Solid)
                    Assert.IsTrue(WorldMovementTagBlockingRules.OverlapsSolid(thing.Foot + Vector2.up * .2f, .1f, own), thing.Id + " can be walked through at " + thing.Foot);
            }

            foreach (SceneryKind kind in new[] { SceneryKind.Tree, SceneryKind.Rock, SceneryKind.Log, SceneryKind.Grass })
            {
                // One that stands apart, so the hero is next to nothing else of its kind, and that can be walked up to.
                SceneryGather.Thing thing = keeper.Things.Where(t => t.Kind == kind && t.Stands && (t.Solid || kind == SceneryKind.Grass))
                    .OrderByDescending(t => keeper.Things.Where(o => o != t && o.Stands).Min(o => (o.Foot - t.Foot).sqrMagnitude))
                    .FirstOrDefault(t => Room(t.Foot, t.Solid ? .6f : .1f, 1.9f, own, out _) && Room(t.Foot, 3f, 9f, own, out _));
                if (thing == null) continue;
                yield return Gather(keeper, hero, own, thing);
            }
        }

        private IEnumerator Gather(SceneryGather keeper, PlayerStats hero, Collider2D own, SceneryGather.Thing thing)
        {
            FarmGatherSpec node = FarmGatherRules.GetSpec(SceneryGatherRules.NodeKind(thing.Kind));
            SceneryGatherSpec spec = SceneryGatherRules.Spec(thing.Kind);
            hero.RestoreStamina(1000f);
            Vector2 beside = Room(thing.Foot, thing.Solid ? .6f : .1f, 1.9f, own), home = Room(thing.Foot, 3f, 9f, own);
            ActiveFarmToolStore.ResetForTests();
            yield return Stay(hero, beside, .25f);

            // Bare hands and the wrong tool do nothing.
            keeper.Work();
            Hold("Hoe");
            yield return Stay(hero, beside, .2f);
            keeper.Work();
            Assert.IsFalse(thing.Gone, thing.Id + " went without its tool");
            Assert.AreEqual(0, FarmPlotHeroBagBridge.CountItem(node.OutputItemId));

            Hold(node.RequiredToolId);
            Assert.AreSame(thing, keeper.Nearest(beside), thing.Id + " is out of reach at " + thing.Foot);
            yield return Stay(hero, beside, .25f);
            Assert.IsTrue(InteractionHintRegistry.TryGetBest(beside, 4.5f, out InteractionHintRegistry.HintSnapshot hint));
            Assert.AreEqual(node.ActionVerb, hint.Label);
            float stamina = hero.CurrentStamina;
            for (int i = 0; i < spec.Presses; i++)
            {
                Assert.IsFalse(thing.Gone, $"{thing.Id} went after {i} strokes");
                hero.transform.position = beside;
                keeper.Work();
                yield return null;
                HandHolds(hero, node.RequiredToolId, thing.Foot);
            }
            Assert.IsTrue(thing.Gone, thing.Id + " still stands");
            Assert.AreEqual(spec.Items, FarmPlotHeroBagBridge.CountItem(node.OutputItemId), node.OutputItemId);
            Assert.Less(hero.CurrentStamina, stamina, "it cost no stamina");
            Assert.AreEqual(100 - spec.Presses, EquipmentDurabilityStore.GetCurrent(node.RequiredToolId), "wear");
            if (thing.Kind == SceneryKind.Tree)
            {
                Assert.AreEqual(SceneryGather.StumpId, thing.Art.sprite.name);
                Assert.IsTrue(thing.Solid.enabled, "the stump can be walked through");
                Assert.IsNotNull(keeper.transform.Find(SceneryGatherEffect.FallingName), "nothing fell");
            }
            else
            {
                Assert.IsFalse(thing.Art.enabled);
                if (thing.Solid) Assert.IsFalse(thing.Solid.enabled, thing.Id + " left an invisible wall");
            }

            yield return HaulFliesToTheHero(hero, beside, thing.Kind == SceneryKind.Grass ? 0 : spec.Items);
            Assert.AreEqual(spec.Items, FarmPlotHeroBagBridge.CountItem(node.OutputItemId), "the flying pieces are only pictures");

            // Not a day early, and not up through the hero.
            int felled = days.TotalDaysElapsed;
            days.ApplyLoadedTotalDaysElapsed(felled + spec.RespawnDays - 1);
            yield return Stay(hero, thing.Foot, .6f);
            Assert.IsTrue(thing.Gone, thing.Id + " came back early");
            days.ApplyLoadedTotalDaysElapsed(felled + spec.RespawnDays);
            yield return Stay(hero, thing.Foot, .6f);
            if (thing.Kind is SceneryKind.Rock or SceneryKind.Log) Assert.IsTrue(thing.Gone, thing.Id + " grew up through the hero");
            // The zone looks twice a second. A frame that takes long must not count as a thing that never comes back.
            for (float end = Time.realtimeSinceStartup + 5f; thing.Gone && Time.realtimeSinceStartup < end;) yield return Stay(hero, home, .1f);
            Assert.IsFalse(thing.Gone, $"{thing.Id} did not grow back: felled on day {felled}, now {days.TotalDaysElapsed}, buried {thing.Buried}, hero at {hero.transform.position}, it at {thing.Foot}");
            Assert.IsTrue(thing.Art.enabled);
            Assert.AreEqual(thing.Whole.name.Split('-')[0], thing.Art.sprite.name.Split('-')[0]);
            if (thing.Solid) Assert.IsTrue(thing.Solid.enabled);
            HeroInventorySystem.Instance.ClearAllBags();
        }

        [UnityTest]
        public IEnumerator NothingGrows_OnGroundInUse_UntilItIsClearedAgain()
        {
            yield return Open("Main");
            SceneryGather keeper = Object.FindObjectsByType<SceneryGather>(FindObjectsSortMode.None).Single(k => k.gameObject.scene == zone);
            if (!City.BuildingSystem.Instance) Make("Town").AddComponent<City.BuildingSystem>();
            FarmDecorationSystem.EnsureHost();
            var town = (List<City.BuildingSystem.PlacedBuilding>)City.BuildingSystem.Instance.GetPlacedBuildings();
            List<FarmDecorationPlacedEntry> laid = FarmDecorationSystem.Instance.GetPlacedEntries().ToList();
            PlayerStats.Instance.transform.position = new Vector3(0f, 2f, 0f);

            // Each stands far from the others, so one use of the ground covers one thing.
            SceneryGather.Thing Lone(SceneryKind kind) => keeper.Things.Where(t => t.Kind == kind && t.Stands && t.Foot.magnitude > 6f)
                .OrderByDescending(t => keeper.Things.Where(o => o != t).Min(o => (o.Foot - t.Foot).sqrMagnitude)).First();
            SceneryGather.Thing tree = Lone(SceneryKind.Tree), rock = Lone(SceneryKind.Rock), log = Lone(SceneryKind.Log), grass = Lone(SceneryKind.Grass);
            SceneryGather.Thing[] all = { tree, rock, log, grass };
            Assert.IsTrue(BuiltGround.Occupied(zone, BuiltGround.Foot(AnimalFarmSystem.LivestockPenBuildingId, tree.Foot), out string what));
            Assert.AreEqual("Clear the tree here first", what);

            int day = days.TotalDaysElapsed;
            foreach (SceneryGather.Thing thing in all.Take(3)) FarmGatherDepletionStore.MarkDepleted(zone.name + "~", thing.Foot * 10f, day);
            // Grow polls every .5 unscaled seconds. A long frame can resume a realtime
            // delay before Update has observed the depletion, especially in the full suite.
            float deadline = Time.realtimeSinceStartup + 5f;
            while (all.Take(3).Any(t => !t.Gone) && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.IsTrue(all.Take(3).All(t => t.Gone),
                "Not depleted after the poll: " + string.Join(", ", all.Take(3).Where(t => !t.Gone).Select(t => t.Id)));
            Assert.IsTrue(tree.Art.enabled, "a stump is left");
            Assert.IsTrue(SceneryGather.IsStump(tree.Solid));

            var pen = new City.BuildingSystem.PlacedBuilding { instanceGuid = "gathertest", buildingId = AnimalFarmSystem.LivestockPenBuildingId, worldX = tree.Foot.x, worldY = tree.Foot.y, placementSceneName = "Main" };
            town.Add(pen);
            GameObject soil = Make("Soil"), meadow = Make("Meadow");
            foreach (var (bed, at) in new[] { (soil, rock.Foot), (meadow, grass.Foot) })
            {
                SceneManager.MoveGameObjectToScene(bed, zone);
                bed.transform.position = at;
                bed.AddComponent<WorldFarmTile>().Configure(Vector3.one * WorldFarmTileRules.CellSize, WorldFarmTileState.Tilled);
            }
            Vector2Int cell = FarmDecorationGridRules.WorldToCell(log.Foot);
            FarmDecorationSystem.Instance.ReplacePlacedEntriesForTests(laid.Append(new FarmDecorationPlacedEntry { instanceGuid = "gathertest", itemId = "GatherTest", cellX = cell.x, cellY = cell.y }).ToList());
            yield return new WaitForSecondsRealtime(.6f);
            Assert.IsTrue(grass.Gone, "grass is simply dug under");
            Assert.IsFalse(tree.Art.enabled, "the stump shows through the pen");
            Assert.IsFalse(tree.Solid.enabled, "an invisible stump stands in the pen");

            int most = all.Max(t => SceneryGatherRules.Spec(t.Kind).RespawnDays);
            days.ApplyLoadedTotalDaysElapsed(day += most * 3);
            yield return new WaitForSecondsRealtime(.6f);
            foreach (SceneryGather.Thing thing in all) Assert.IsTrue(thing.Gone && !thing.Art.enabled, thing.Id + " grew on ground in use");

            town.Remove(pen);
            Object.Destroy(soil);
            Object.Destroy(meadow);
            FarmDecorationSystem.Instance.ReplacePlacedEntriesForTests(laid);
            yield return new WaitForSecondsRealtime(.6f);
            foreach (SceneryGather.Thing thing in all) Assert.IsTrue(thing.Gone, thing.Id + " was back at once");
            days.ApplyLoadedTotalDaysElapsed(day + most);
            yield return new WaitForSecondsRealtime(.6f);
            foreach (SceneryGather.Thing thing in all) Assert.IsTrue(thing.Stands && thing.Art.enabled, thing.Id + " never came back");
        }

        [UnityTest]
        public IEnumerator DugSoil_IsFilledInWithTheShovel()
        {
            yield return Open("Main");
            var controller = Object.FindFirstObjectByType<WorldFarmTillController>();
            if (!controller) controller = Make("Till").AddComponent<WorldFarmTillController>();
            GameObject bed = Make("Bed");
            bed.transform.SetParent(controller.transform, false);
            bed.transform.position = WorldFarmTileRules.CentreOf(new Vector2Int(4, -6));
            var soil = bed.AddComponent<WorldFarmTile>();
            soil.Configure(Vector3.one * WorldFarmTileRules.CellSize, WorldFarmTileState.Tilled);
            yield return null;
            Vector2 at = bed.transform.position;
            Assert.IsTrue(BuiltGround.Covers(BuiltGround.In(zone), at, 0f));
            Hold("Hoe");
            soil.Interact();
            yield return null;
            Assert.IsTrue(bed, "the hoe leaves the bed alone");
            Hold("Shovel");
            soil.Interact();
            yield return null;
            Assert.IsFalse(bed, "the bed is still open");
            Assert.AreEqual(99, EquipmentDurabilityStore.GetCurrent("Shovel"));
            Assert.IsFalse(BuiltGround.Covers(BuiltGround.In(zone), at, 0f), "the ground is free again");
        }

        // The hero turned to the work, with arms that work and the tool in the hand.
        private static void HandHolds(PlayerStats hero, string toolId, Vector2 work)
        {
            WorldArtSkin figure = WorldArtSkin.Of(hero.gameObject);
            var arms = figure.GetComponent<WorldArms>();
            Assert.IsTrue(arms && arms.Busy, "the hero's arms hang still");
            StringAssert.Contains(WorldArms.Suffix, figure.Picture.sprite.name);
            var tool = figure.transform.Find(WorldArms.ToolName).GetComponent<SpriteRenderer>();
            Assert.IsTrue(tool.enabled);
            Assert.AreEqual("i_" + toolId, tool.sprite.name);
            Assert.AreEqual(work.x < hero.transform.position.x - .05f, figure.Picture.flipX, "the hero looks away from the work");
        }

        [UnityTest]
        public IEnumerator TheHerosArms_WorkWithEveryTool_AndComeToRest()
        {
            yield return Open("ForestZone");
            PlayerStats hero = PlayerStats.Instance;
            WorldArtSkin figure = WorldArtSkin.Of(hero.gameObject);
            Vector2 at = hero.transform.position;
            yield return Stay(hero, at, .3f);
            StringAssert.DoesNotContain(WorldArms.Suffix, figure.Picture.sprite.name);
            foreach (string toolId in new[] { "Axe", "RareAxe", "Shovel", "Hoe", "RareHoe", "Sickle", "WateringCan", "FishingRod", null })
                foreach (float side in new[] { 1f, -1f })
                {
                    if (toolId == null) HeroWork.ByHand(at + Vector2.right * side);
                    else HeroWork.With(toolId, at + Vector2.right * side);
                    var arms = figure.GetComponent<WorldArms>();
                    var tool = figure.transform.Find(WorldArms.ToolName).GetComponent<SpriteRenderer>();
                    var poses = new HashSet<string>();
                    for (float end = Time.realtimeSinceStartup + 3f; arms.Busy && Time.realtimeSinceStartup < end;)
                    {
                        hero.transform.position = at;
                        yield return null;
                        if (!arms.Busy) break;
                        poses.Add(figure.Picture.sprite.name);
                        Assert.AreEqual(side < 0f, figure.Picture.flipX, toolId + " is used the wrong way");
                        Assert.AreEqual(toolId != null, tool.enabled, toolId ?? "bare hands");
                        // The hand is somewhere in front of the hero or over the shoulder, never further than the arm reaches.
                        if (tool.enabled) Assert.Less(((Vector2)tool.bounds.center - (Vector2)figure.transform.position - new Vector2(side * .5f, .7f)).magnitude, 1.1f, toolId + " floats beside the hand");
                    }
                    Assert.IsFalse(arms.Busy, toolId + " never comes to rest");
                    int least = toolId is "WateringCan" ? 1 : 2;
                    Assert.GreaterOrEqual(poses.Count(p => p.Contains(WorldArms.Suffix)), least, toolId + ": " + string.Join(" ", poses));
                    yield return Stay(hero, at, .15f);
                    Assert.IsFalse(tool.enabled, toolId + " stays in the air");
                    StringAssert.DoesNotContain(WorldArms.Suffix, figure.Picture.sprite.name);
                }
        }

        private SceneryGatherEffect[] Flying() =>
            Object.FindObjectsByType<SceneryGatherEffect>(FindObjectsSortMode.None).Where(fx => fx.name == SceneryGatherEffect.HaulName && fx.gameObject.scene == zone).ToArray();

        private IEnumerator HaulFliesToTheHero(PlayerStats hero, Vector2 at, int pieces)
        {
            SceneryGatherEffect[] haul = Flying();
            Assert.AreEqual(pieces, haul.Length, "pieces in the air");
            var nearest = haul.ToDictionary(piece => piece, _ => float.MaxValue);
            for (float end = Time.realtimeSinceStartup + 6f; haul.Any(piece => piece) && Time.realtimeSinceStartup < end;)
            {
                hero.transform.position = at;
                yield return null;
                foreach (SceneryGatherEffect piece in haul)
                    if (piece) nearest[piece] = Mathf.Min(nearest[piece], Vector2.Distance(piece.transform.position, at));
            }
            foreach (SceneryGatherEffect piece in haul)
            {
                Assert.IsFalse(piece, "a piece stays lying about");
                Assert.Less(nearest[piece], .7f, "a piece never reached the hero");
            }
        }

        [UnityTest]
        public IEnumerator TheOldSpots_ThrowWoodStoneClayAndOreToTheHeroToo()
        {
            yield return Open("ForestZone");
            PlayerStats hero = PlayerStats.Instance;
            foreach (FarmGatherKind kind in System.Enum.GetValues(typeof(FarmGatherKind)))
            {
                FarmGatherNode spot = Object.FindObjectsByType<FarmGatherNode>(FindObjectsSortMode.None).First(n => n.gameObject.scene == zone && n.Kind == kind);
                FarmGatherSpec spec = FarmGatherRules.GetSpec(kind);
                Hold(spec.RequiredToolId);
                Vector2 beside = Room(spot.transform.position, .6f, 2.4f, hero.GetComponentInChildren<Collider2D>());
                hero.transform.position = beside;
                spot.Interact();
                yield return null;
                HandHolds(hero, spec.RequiredToolId, spot.transform.position);
                int got = FarmPlotHeroBagBridge.CountItem(spec.OutputItemId);
                Assert.Greater(got, 0, kind.ToString());
                yield return HaulFliesToTheHero(hero, beside, kind == FarmGatherKind.GrassBush ? 0 : got);
                HeroInventorySystem.Instance.ClearAllBags();
            }
        }

        /// <summary>
        /// Walks everywhere the hero can get to and looks at every tree, log and rock from there: each is one that can be gathered,
        /// except the few landmarks.
        /// </summary>
        [UnityTest]
        public IEnumerator EveryTreeLogAndRock_TheHeroCanWalkTo_CanBeGathered([Values("Main", "ForestZone", "LakeZone", "CityIndoor")] string scene)
        {
            yield return Open(scene);
            SceneryGather keeper = Object.FindObjectsByType<SceneryGather>(FindObjectsSortMode.None).Single(k => k.gameObject.scene == zone);
            Physics2D.SyncTransforms();
            HashSet<Vector2Int> ground = Walk();
            // What can be cleared away opens the way to what stands behind it.
            foreach (SceneryGather.Thing thing in keeper.Things)
                if (thing.Solid && thing.Kind != SceneryKind.Tree && InReach(ground, thing)) thing.Solid.enabled = false;
            Physics2D.SyncTransforms();
            ground.UnionWith(Walk());
            Assert.Greater(ground.Count, 5000, "the hero is shut in");

            bool edged = WorldMovementPlayAreaBoundsRules.TryGetPlayAreaBounds(out Bounds edge);

            // Home has no edge in sight, so only the land around the farm is walked there.
            bool Seen(Vector2 at) => Mathf.Abs(at.x) < Far.x - 3f && Mathf.Abs(at.y) < Far.y - 3f;
            foreach (SceneryKind kind in System.Enum.GetValues(typeof(SceneryKind)))
            {
                SceneryGather.Thing[] all = keeper.Things.Where(t => t.Kind == kind && t.Stands && Seen(t.Foot)).ToArray();
                // Out at sea there are two islets with a palm each.
                SceneryGather.Thing[] shut = all.Where(t => !InReach(ground, t) && !(scene == "LakeZone" && t.Foot.x > 20f && t.Foot.y < -12f)).ToArray();
                Debug.Log($"[GATHER] {scene} {kind}: {all.Length}, of those outside the zone {all.Count(t => edged && WorldMovementPlayAreaBoundsRules.IsOutsidePlayAreaForBounds(t.Foot, 0f, edge))}; out of reach {shut.Length} {string.Join(" ", shut.Select(t => t.Id + t.Foot))}");
                // A tuft of grass may grow on a ledge.
                if (kind == SceneryKind.Grass) continue;
                // In the row just outside the zone a few stand behind another tree, a brook or the end of a wall; inside it none does.
                bool Outside(SceneryGather.Thing t) => edged && WorldMovementPlayAreaBoundsRules.IsOutsidePlayAreaForBounds(t.Foot, 0f, edge);
                Assert.LessOrEqual(shut.Count(Outside), all.Count(Outside) * .2f, "the row around the zone");
                Assert.IsEmpty(shut.Where(t => !Outside(t)).Select(t => t.Id + " at " + t.Foot), "nobody can get to these");
            }

            var known = new HashSet<SpriteRenderer>(keeper.Things.Select(t => t.Art));
            var missed = new List<string>();
            foreach (SpriteRenderer art in Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))
            {
                if (art.gameObject.scene != zone || !art.enabled || !art.sprite || known.Contains(art) || art.GetComponentInParent<FarmGatherNode>()) continue;
                if (art.transform.parent && art.transform.parent.name == WorldShade.ChildName) continue;
                string id = art.sprite.name;
                bool looksIt = SceneryGatherRules.TryKind(id, out SceneryKind kind) ? kind != SceneryKind.Grass : id.Contains("tree") || id.Contains("rock");
                if (looksIt && !Landmarks.Any(art.name.StartsWith) && Around(ground, art.transform.position, 1.4f).Any()) missed.Add($"{art.name} ({id}) at {(Vector2)art.transform.position}");
            }
            Assert.IsEmpty(missed, "beside the hero's way, and no tool does anything to them");
        }

        private const float Cell = .5f;
        private static readonly Vector2 Far = new(62f, 48f);
        private static readonly string[] Landmarks = { "ElderTree", "Shrine", "Spring" };

        // Everywhere the hero can walk from where they stand, by the rules that really stop them.
        private static HashSet<Vector2Int> Walk()
        {
            PlayerStats hero = PlayerStats.Instance;
            var own = hero.GetComponentInChildren<Collider2D>();
            float body = WorldMovementBlockingRules.ResolveBodyRadius(hero.GetComponent<Rigidbody2D>(), own) - .02f;
            bool edged = WorldMovementPlayAreaBoundsRules.TryGetPlayAreaBounds(out Bounds edge);
            var seen = new HashSet<Vector2Int> { Vector2Int.RoundToInt((Vector2)hero.transform.position / Cell) };
            var open = new Queue<Vector2Int>(seen);
            while (open.Count > 0)
            {
                Vector2Int at = open.Dequeue();
                foreach (Vector2Int step in new[] { Vector2Int.left, Vector2Int.right, Vector2Int.up, Vector2Int.down })
                {
                    Vector2 spot = (Vector2)(at + step) * Cell;
                    if (Mathf.Abs(spot.x) > Far.x || Mathf.Abs(spot.y) > Far.y || seen.Contains(at + step)) continue;
                    if (edged && WorldMovementPlayAreaBoundsRules.IsOutsidePlayAreaForBounds(spot, body, edge)) continue;
                    if (LakeBridgeWalkableRules.BlocksHeroMovement(spot) || WorldMovementTagBlockingRules.OverlapsSolid(spot, body, own)) continue;
                    seen.Add(at + step);
                    open.Enqueue(at + step);
                }
            }
            return seen;
        }

        private static bool InReach(HashSet<Vector2Int> ground, SceneryGather.Thing thing) => Around(ground, thing.Spot, 3f).Any(at => thing.Away(at) <= SceneryGatherRules.Reach);

        private static IEnumerable<Vector2> Around(HashSet<Vector2Int> ground, Vector2 spot, float reach)
        {
            int r = Mathf.CeilToInt(reach / Cell);
            Vector2Int middle = Vector2Int.RoundToInt(spot / Cell);
            for (int x = -r; x <= r; x++)
                for (int y = -r; y <= r; y++)
                    if (ground.Contains(middle + new Vector2Int(x, y)) && Vector2.Distance((Vector2)(middle + new Vector2Int(x, y)) * Cell, spot) <= reach) yield return (Vector2)(middle + new Vector2Int(x, y)) * Cell;
        }

        [UnityTest]
        public IEnumerator TheForestsWater_Runs_AndFishJumpInIt()
        {
            yield return Open("ForestZone");
            Transform layer = Object.FindFirstObjectByType<ForestScenery>().transform.Find("ForestScenery");
            Assert.AreEqual("WorldFlow", layer.Find("Falls").GetComponent<SpriteRenderer>().sharedMaterial.name, "the great falls stand still");
            foreach (Transform fall in layer.GetComponentsInChildren<Transform>().Where(t => t.name.StartsWith("Cascade") && !t.name.StartsWith("CascadeRing")))
                Assert.AreEqual("WorldFlow", fall.GetComponent<SpriteRenderer>().sharedMaterial.name, fall.name + " stands still");
            WorldCurrent[] brooks = layer.GetComponentsInChildren<WorldCurrent>();
            Assert.GreaterOrEqual(brooks.Length, 3);
            WorldLeaps[] pools = layer.GetComponentsInChildren<WorldLeaps>();
            Assert.AreEqual(4, pools.Length);
            var jumped = new HashSet<WorldLeaps>();
            foreach (WorldCurrent brook in brooks)
            {
                Assert.IsNotNull(brook.Water, brook.name + " has no moving water");
                Assert.AreEqual("WorldRiver", brook.Water.sharedMaterial.name);
                Assert.IsEmpty(brook.Flecks);
            }
            float old = Time.captureDeltaTime;
            Time.captureDeltaTime = .1f;
            try
            {
                for (int i = 0; i < 250 && jumped.Count < pools.Length; i++)
                {
                    yield return null;
                    foreach (WorldLeaps pool in pools) if (pool.Leaping > 0) jumped.Add(pool);
                }
            }
            finally { Time.captureDeltaTime = old; }
            Assert.AreEqual(pools.Length, jumped.Count, "a pool without a jump in twenty-five seconds");

            // What the camera sees of them, half a second apart: the stream runs and the pool ripples, but nothing rushes.
            foreach (var (name, at) in new[] { ("the brook", new Vector2(15.3f, -10.4f)), ("the river", new Vector2(0f, 34.5f)), ("the kappa's pool", new Vector2(4f, 5.6f)) })
            {
                Color32[] first = Look(at, 32, 48);
                yield return new WaitForSecondsRealtime(.5f);
                Color32[] then = Look(at, 32, 48);
                int changed = 0;
                for (int i = 0; i < first.Length; i++)
                    if (Mathf.Abs(first[i].r - then[i].r) + Mathf.Abs(first[i].g - then[i].g) + Mathf.Abs(first[i].b - then[i].b) > 18) changed++;
                Assert.Greater(changed / (float)first.Length, .05f, name + " stands still");
                Assert.Less(changed / (float)first.Length, .75f, name + " rushes");
            }
        }

        private static Color32[] Look(Vector2 at, int wide, int high)
        {
            Camera eye = new GameObject("__Eye").AddComponent<Camera>();
            eye.orthographic = true;
            eye.orthographicSize = high * .5f / WorldArt.PixelsPerUnit;
            eye.transform.position = new Vector3(at.x, at.y, -10f);
            eye.targetTexture = new RenderTexture(wide, high, 24);
            eye.Render();
            RenderTexture.active = eye.targetTexture;
            var seen = new Texture2D(wide, high, TextureFormat.RGB24, false);
            seen.ReadPixels(new Rect(0, 0, wide, high), 0, 0);
            Color32[] dots = seen.GetPixels32();
            RenderTexture.active = null;
            RenderTexture view = eye.targetTexture;
            eye.targetTexture = null;
            Object.DestroyImmediate(view);
            Object.DestroyImmediate(seen);
            Object.DestroyImmediate(eye.gameObject);
            return dots;
        }
    }
}
#endif
