#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.Map;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>Everywhere the wider zones look walkable the hero can really go, and nowhere up a wall or through water.</summary>
    public sealed class WiderZonesPlayModeTests
    {
        private const float Cell = .5f, Body = .3f;
        private readonly HashSet<Vector2Int> seen = new();
        private readonly List<Collider2D> elsewhere = new();
        private Scene before, zone;

        private IEnumerator Open(string scene)
        {
            LogAssert.ignoreFailingMessages = true;
            before = SceneManager.GetActiveScene();
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/" + scene + ".unity", new LoadSceneParameters(LoadSceneMode.Additive));
            zone = SceneManager.GetSceneByName(scene);
            SceneManager.SetActiveScene(zone);
            for (int i = 0; i < 8; i++) yield return null;
            // The zones share the same ground around the origin, and other tests may have left one of them open.
            foreach (Collider2D other in Object.FindObjectsByType<Collider2D>(FindObjectsSortMode.None))
                if (other.enabled && other.gameObject.scene != zone) { other.enabled = false; elsewhere.Add(other); }
            Physics2D.SyncTransforms();
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            seen.Clear();
            foreach (Collider2D other in elsewhere) if (other) other.enabled = true;
            elsewhere.Clear();
            if (before.IsValid() && before.isLoaded) SceneManager.SetActiveScene(before);
            if (zone.isLoaded) yield return SceneManager.UnloadSceneAsync(zone);
        }

        private void Walk(Vector2 from, Rect area)
        {
            var player = Object.FindObjectsByType<Collider2D>(FindObjectsSortMode.None).First(c => c.CompareTag("Player") && c.gameObject.scene == zone);
            var open = new Queue<Vector2Int>();
            open.Enqueue(Vector2Int.RoundToInt(from / Cell));
            seen.Add(open.Peek());
            while (open.Count > 0)
            {
                Vector2Int at = open.Dequeue();
                foreach (Vector2Int step in new[] { Vector2Int.left, Vector2Int.right, Vector2Int.up, Vector2Int.down })
                {
                    Vector2 spot = (Vector2)(at + step) * Cell;
                    if (!area.Contains(spot) || seen.Contains(at + step) || WorldMovementTagBlockingRules.OverlapsSolid(spot, Body, player)
                        || LakeBridgeWalkableRules.BlocksHeroMovement(spot)) continue;
                    seen.Add(at + step);
                    open.Enqueue(at + step);
                }
            }
        }

        private bool Reached(Vector2 spot, float reach)
        {
            int r = Mathf.CeilToInt(reach / Cell);
            Vector2Int middle = Vector2Int.RoundToInt(spot / Cell);
            for (int x = -r; x <= r; x++)
                for (int y = -r; y <= r; y++)
                    if (seen.Contains(middle + new Vector2Int(x, y)) && ((Vector2)(middle + new Vector2Int(x, y)) * Cell - spot).sqrMagnitude < reach * reach) return true;
            return false;
        }

        private void CheckLand(WorldTerraces land, Rect area, IEnumerable<Vector2> benches, IEnumerable<Rect> pools)
        {
            foreach (Vector2Int cell in seen)
                if (land.OnWall((Vector2)cell * Cell, -.3f)) Assert.Fail($"the wall can be climbed at {(Vector2)cell * Cell}: {Around((Vector2)cell * Cell)}");
            foreach (Vector3 flight in land.Flights)
                Assert.IsTrue(Reached(new Vector2(flight.x, land.RimAt((int)flight.y, flight.x) - 1.2f), .5f), $"the steps at {flight.x} are blocked: {Around(new Vector2(flight.x, land.RimAt((int)flight.y, flight.x) - 1.2f))}");
            foreach (WorldPath lane in land.Lanes)
                foreach (Vector2 spot in lane.Line)
                    if (area.Contains(spot)) Assert.IsTrue(Reached(spot, .75f), $"the lane is blocked at {spot}");
            foreach (Vector2 bench in benches) Assert.IsTrue(Reached(bench + Vector2.down * .4f, .8f), $"the bench at {bench} cannot be reached");
            foreach (Rect pool in pools) Assert.IsFalse(Reached(pool.center, .8f), $"the hero walks on the water at {pool.center}");
        }

        // What stands in the way, for the message.
        private string Around(Vector2 spot) => $"{seen.Count} places reached, x {seen.Min(c => c.x) * Cell} to {seen.Max(c => c.x) * Cell}, y {seen.Min(c => c.y) * Cell} to {seen.Max(c => c.y) * Cell}; "
            + string.Join(", ", Physics2D.OverlapCircleAll(spot, 1.5f).Where(c => !c.isTrigger).Select(c => c.name + " in " + c.gameObject.scene.name + " " + c.bounds));

        private static Rect Around(Vector2 middle, Vector2 size) => new(middle - size * .5f, size);

        private static void Stand(Transform root, params string[] names)
        {
            foreach (string name in names) Assert.IsNotNull(root.Find(name), name + " found no room");
        }

        [UnityTest]
        public IEnumerator Home_CanBeWalkedFromTheOrchardToTheMill()
        {
            yield return Open("Main");
            Walk(GameObject.Find("Player").transform.position, HomeHillLayoutRules.Area);
            CheckLand(HomeHillLayoutRules.Land, HomeHillLayoutRules.Area, HomeHill.Benches, new[] { Around(HomeHillLayoutRules.PondMiddle, HomeHillLayoutRules.PondSize) });
            Transform hill = Object.FindFirstObjectByType<HomeYardScenery>().transform.Find(HomeHill.RootName);
            Stand(hill, "Windmill", "MillSails", "Arbour");
            foreach (Rect field in HomeHillLayoutRules.Fields) Assert.IsTrue(Reached(field.center, .8f), "the field cannot be entered");
            Assert.GreaterOrEqual(hill.Cast<Transform>().Count(t => t.name.StartsWith("appletree") || t.name.StartsWith("orangetree")), 18, "the orchard");
        }

        [UnityTest]
        public IEnumerator Forest_CanBeWalkedFromTheElderTreeToTheShrine()
        {
            yield return Open("ForestZone");
            Walk(ForestZoneExpandedLayoutRules.ForestSpawnInFrontOfMainExit, ForestHillLayoutRules.Area);
            CheckLand(ForestHillLayoutRules.Land, ForestHillLayoutRules.Area, ForestHill.Benches, new[]
            {
                Around(ForestHillLayoutRules.TarnMiddle, ForestHillLayoutRules.TarnSize), Around(ForestHillLayoutRules.LakeMiddle, ForestHillLayoutRules.LakeSize),
            });
            Transform hill = Object.FindFirstObjectByType<ForestScenery>().transform.GetComponentsInChildren<Transform>().First(t => t.name == ForestHill.RootName);
            Stand(hill, "ElderTree", "Torii", "Lookout", "WoodcuttersCabin");
            foreach (Vector2 place in new[] { ForestHillLayoutRules.Elder, ForestHillLayoutRules.Shrine, ForestHillLayoutRules.Lookout, ForestHillLayoutRules.Cabin })
                Assert.IsTrue(Reached(place + Vector2.down * .6f, .8f), $"{place} cannot be reached");
            Assert.IsFalse(Reached(new Vector2(0f, 12f), 1.5f), "the great falls can be climbed");
        }

        [UnityTest]
        public IEnumerator Lake_CanBeWalkedFromTheCoveToTheHotSpring()
        {
            yield return Open("LakeZone");
            Walk(LakeZoneBiomeLayoutRules.PlayerSpawnPosition, LakeHillLayoutRules.Area);
            CheckLand(LakeHillLayoutRules.Land, LakeHillLayoutRules.Area, LakeHill.Benches, LakeHillLayoutRules.Pools);
            foreach (WorldPath path in LakeShoreLife.Paths)
                foreach (Vector2 spot in path.Line) Assert.IsTrue(Reached(spot, .75f), $"the path is blocked at {spot}");
            foreach (Vector2Int cell in seen)
            {
                Vector2 spot = (Vector2)cell * Cell;
                if (spot.x < 5f) Assert.Greater(spot.y, LakeHillLayoutRules.CoastAt(spot.x) - 1f, $"the hero walks into the sea at {spot}");
            }
            Transform hill = Object.FindFirstObjectByType<LakeShoreLife>().GetComponentsInChildren<Transform>().First(t => t.name == LakeHill.RootName);
            for (int i = 0; i < LakeHill.Huts.Length; i++)
            {
                Stand(hill, "BeachHut" + i);
                Assert.IsTrue(Reached(LakeHill.Huts[i].At + Vector2.down * .5f, .8f), $"hut {i} cannot be reached");
            }
            for (int i = 0; i < LakeHill.Homes.Length; i++)
            {
                Stand(hill, "CoastHome" + i);
                Assert.IsTrue(Reached(LakeHill.Homes[i].At + Vector2.down * .5f, .8f), $"home {i} cannot be reached");
            }
            Stand(hill, "Arbour", "Lookout", "ElderTree");
            Assert.AreEqual(3, hill.GetComponentsInChildren<Transform>().Count(t => t.name == "TimberDeck"));
        }
    }
}
#endif
