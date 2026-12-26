#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.Map;
using FantasyMerchant.World;
using FantasyMerchant.Farm;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.PlayMode
{
    public class ForestSceneryPlayModeTests
    {
        [UnityTest]
        public IEnumerator ForestZone_VisitorsMoveAndSceneryLeavesGatesClear()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/ForestZone.unity",
                new LoadSceneParameters(LoadSceneMode.Additive));
            yield return null;
            var root = GameObject.Find("ForestRoot").transform;
            var layer = root.Find("ForestScenery");
            Assert.IsNotNull(layer);
            Assert.IsNotNull(layer.Find("Falls"));
            Assert.IsNotNull(layer.Find("Brook"));
            Assert.IsNotNull(layer.Find("MossRock"));
            Assert.IsNotNull(layer.Find("TimberDeck"));
            Assert.IsNotNull(layer.Find("Cliff"));
            Assert.IsNotNull(layer.Find(ForestScenery.PerchName));
            yield return null;
            yield return null;
            yield return null;
            Scene oldScene = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(root.gameObject.scene);
            try { CheckCrossing(layer, root.gameObject.scene); }
            finally { SceneManager.SetActiveScene(oldScene); }
            Assert.AreEqual(ForestZoneExpandedLayoutRules.ForestExitLocalPosition, root.Find("ForestExitPortal").localPosition);
            Assert.AreEqual(ForestZoneExpandedLayoutRules.DungeonGateLocalPosition, root.Find("DungeonGate").localPosition);
            Assert.AreEqual(ForestZoneExpandedLayoutRules.WaterZoneLocalPosition, root.Find("WaterZone").localPosition);
            var starts = new Dictionary<Transform, Vector3>();
            foreach (Transform child in layer)
            {
                if (child.name == "WildRabbit" || child.name == "Songbird" || child.name == "RedSquirrel")
                    starts.Add(child, child.localPosition);
            }
            Assert.That(starts.Count, Is.InRange(3, 6));
            Assert.IsNotNull(layer.Find("WildRabbit"));
            Assert.IsNotNull(layer.Find("Songbird"));
            Assert.IsNotNull(layer.Find("RedSquirrel"));
            var moved = new HashSet<Transform>();
            float old = Time.captureDeltaTime;
            try
            {
                Time.captureDeltaTime = .1f;
                for (int frame = 0; frame < 100; frame++)
                {
                    yield return null;
                    foreach (var pair in starts)
                    {
                        Vector3 p = pair.Key.localPosition;
                        Assert.Less(Mathf.Abs(p.x), 36);
                        Assert.Less(Mathf.Abs(p.y), 11);
                        if ((p - pair.Value).sqrMagnitude > .0001f) moved.Add(pair.Key);
                    }
                }
                Assert.AreEqual(starts.Count, moved.Count);
            }
            finally { Time.captureDeltaTime = old; }
        }

        /// <summary>
        /// Owner, 2026-12-25: at the first fork trees stood over the path. Whatever stands in the forest, grown, planted or to be felled,
        /// must leave the middle of every trail, walk and lane in view.
        /// </summary>
        [UnityTest]
        public IEnumerator NoTree_StandsOverAPath_AndEveryForkIsOpen()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/ForestZone.unity", new LoadSceneParameters(LoadSceneMode.Single));
            for (int i = 0; i < 8; i++) yield return null;
            var ways = new List<WorldPath>(ForestScenery.Paths);
            ways.AddRange(ForestHillLayoutRules.Lanes);
            bool Middle(Vector2 at) => ways.Exists(way => way.Near(at, .35f - way.HalfWidth));
            Rect area = ForestHillLayoutRules.Area;
            var over = new List<string>();
            int trees = 0;
            foreach (SpriteRenderer art in Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))
            {
                if (!art.enabled || !art.sprite || art.sortingOrder != WorldArt.Standing || !area.Contains(art.transform.position)) continue;
                string id = art.sprite.name.Split('-')[0];
                if (!SceneryGatherRules.TryKind(id, out SceneryKind kind) && !art.sprite.name.Contains("tree")) continue;
                if (kind == SceneryKind.Tree) trees++;
                if (WorldScenery.CrownHides(id, art.transform.position, Middle)) over.Add($"{art.sprite.name} ({art.transform.parent.name}/{art.name}) at {(Vector2)art.transform.position}");
            }
            Assert.Greater(trees, 200, "Where is the forest?");
            Assert.IsEmpty(over, over.Count + " over a path: " + string.Join("; ", over));

            // Both corners of every fork are dressed alike.
            Transform layer = GameObject.Find("ForestRoot").transform.Find("ForestScenery");
            foreach (var (at, _) in ForestScenery.Forks)
            {
                int lamps = 0;
                foreach (Transform child in layer)
                    if (child.name.StartsWith("Cornerlamp") && Mathf.Abs(child.position.x - at.x) < 2f && Mathf.Abs(child.position.y - at.y) < .5f) lamps++;
                Assert.AreEqual(2, lamps, "lamps at the fork " + at);
            }
        }

        // A zone left open would stand in the way of the next test.
        [UnityTearDown]
        public IEnumerator Leave()
        {
            Scene last = SceneManager.GetSceneByName("ForestZone");
            if (!last.isLoaded) yield break;
            if (SceneManager.GetActiveScene() == last) SceneManager.SetActiveScene(SceneManager.CreateScene("AfterTheForest"));
            yield return SceneManager.UnloadSceneAsync(last);
        }

        private static void CheckCrossing(Transform layer, Scene scene)
        {
            Physics2D.SyncTransforms();
            var player = GameObject.Find("Player").GetComponent<Rigidbody2D>();
            Assert.IsNotNull(player);
            var col = player.GetComponent<Collider2D>();
            float radius = WorldMovementBlockingRules.ResolveBodyRadius(player, col);
            Vector2 Resolve(Vector2 from, Vector2 to) =>
                WorldMovementBlockingRules.ResolveMovement(from, to, radius, player.GetInstanceID(), col);
            void Walk(Vector2 start, Vector2 end)
            {
                for (int i = 0; i < 500 && Vector2.Distance(start, end) > .001f; i++)
                {
                    Vector2 to = Vector2.MoveTowards(start, end, .2f);
                    var actual = Resolve(start, to);
                    Assert.Less(Vector2.Distance(actual, to), .001f, $"Blocked {start} to {to}, radius {radius}");
                    start = actual;
                }
                Assert.Less(Vector2.Distance(start, end), .001f);
            }

            Vector2 left = ForestScenery.BridgeCenter - Vector2.right * 4.5f;
            Vector2 right = ForestScenery.BridgeCenter + Vector2.right * 4.5f;
            Walk(left, right);
            Walk(right, left);
            Walk(new Vector2(-29.5f, -6), new Vector2(30, -6));
            Walk(new Vector2(7, -17.6f), new Vector2(0, -17.9f));                                          // along the glade's lane to the lake's temple

            // The footbridge carries the hero over the brook; beside it the brook cannot be waded.
            Vector2 foot = ForestScenery.FootbridgeCenter;
            Walk(foot + Vector2.left * 3f, foot + Vector2.right * 3f);
            Walk(foot + Vector2.right * 3f, foot + Vector2.left * 3f);
            foreach (WorldPath path in ForestScenery.Paths)
                for (int i = 0; i + 1 < path.Line.Count; i++)
                    if (Mathf.Abs(path.Line[i].x) < 30f && path.Line[i].y > -7.6f && Mathf.Abs(path.Line[i + 1].x) < 30f && path.Line[i + 1].y > -7.6f)
                        Walk(path.Line[i], path.Line[i + 1]);

            // Owner, 2026-12-26: on some bridges the hero got stuck. Whoever holds one key down walks over every one of them without a stop,
            // wherever on the planks or the lane they come from; and nobody steps off a bridge into the water.
            foreach (Vector2 deck in new[] { ForestScenery.BridgeCenter, ForestScenery.FootbridgeCenter }.Concat(ForestHillLayoutRules.Bridges)) Cross(player, deck);

            // The kappa's stone is reachable; the pool, the falls behind it and the cliff are not.
            Vector2 pool = ForestZoneExpandedLayoutRules.WaterZoneLocalPosition;
            Vector2 bank = ForestScenery.Perch + Vector2.down * .9f;
            Assert.IsFalse(WorldMovementTagBlockingRules.OverlapsSolid(bank, radius, col));
            foreach (float x in new[] { -8f, -4f, 0f, 4f, 8f })
                Assert.AreNotEqual(new Vector2(x, pool.y), Resolve(new Vector2(x, bank.y), new Vector2(x, pool.y)), $"Waded in at {x}");
            Assert.IsTrue(WorldMovementTagBlockingRules.OverlapsSolid(ForestScenery.CliffFoot + Vector2.up, radius, col));

            // A hero saved where a rock now stands can walk out of it, but not further in.
            Transform rock = layer.Find("MossRock");
            Bounds stone = rock.GetComponent<Collider2D>().bounds;
            var edge = new Vector2(stone.min.x - radius * .75f, stone.center.y);
            Assert.IsTrue(WorldMovementTagBlockingRules.OverlapsSolid(edge, radius, col));
            Assert.AreEqual(edge, Resolve(edge, edge + Vector2.right * .1f));
            Assert.Less(Resolve(edge, edge + Vector2.left * .1f).x, edge.x);
            foreach (Transform obj in layer)
            {
                if (obj.name == "MossRock" || obj.name == "Cliff" || obj.name == "Brook")
                    Assert.IsTrue(WorldMovementTagBlockingRules.OverlapsSolid(obj.position, .1f, col), obj.name);
            }

            // Flood fill at half-unit intervals from the actual forest entrance.
            var queue = new Queue<Vector2Int>();
            var reached = new HashSet<Vector2Int>();
            var startCell = new Vector2Int(-59, -12);
            queue.Enqueue(startCell);
            reached.Add(startCell);
            Vector2Int[] steps = { Vector2Int.left, Vector2Int.right, Vector2Int.up, Vector2Int.down };
            while (queue.Count > 0)
            {
                var cell = queue.Dequeue();
                foreach (var step in steps)
                {
                    var n = cell + step;
                    if (Mathf.Abs(n.x) >= 72 || Mathf.Abs(n.y) >= 22 || reached.Contains(n)) continue;
                    Vector2 to = (Vector2)n * .5f;
                    if (Resolve((Vector2)cell * .5f, to) != to) continue;
                    reached.Add(n);
                    queue.Enqueue(n);
                }
            }
            // Both sides of the pool, the kappa's bank and the far gate can all be walked to.
            foreach (Vector2 place in new[] { new Vector2(-12.5f, 7f), new Vector2(13.5f, 7f), bank, new Vector2(30f, -6f), new Vector2(-22f, 4f), new Vector2(24f, 2f) })
            {
                bool near = false;
                foreach (var cell in reached) if (Vector2.Distance((Vector2)cell * .5f, place) < 1.1f) { near = true; break; }
                Assert.IsTrue(near, $"No way to {place}");
            }
            int total = 0, iron = 0;
            foreach (var node in Object.FindObjectsByType<FarmGatherNode>(FindObjectsSortMode.None))
            {
                if (node.gameObject.scene != scene) continue;
                total++;
                if (node.Kind == FarmGatherKind.IronDeposit) iron++;
                Vector2 p = node.transform.position;
                Assert.IsFalse(ForestScenery.KeepClear(p), $"Approach occupied at {p}");
                foreach (var obstacle in layer.GetComponentsInChildren<Collider2D>())
                    Assert.Greater(Vector2.Distance(obstacle.ClosestPoint(p), p), 1f);
                bool accessible = false;
                foreach (var cell in reached)
                    if (Vector2.Distance((Vector2)cell * .5f, p) <= 1.2f) { accessible = true; break; }
                Assert.IsTrue(accessible, $"No approach to {p}");
            }
            Assert.AreEqual(18, total);
            Assert.AreEqual(2, iron);
            var scenery = layer.GetComponentsInChildren<Collider2D>();
            void CheckSeasonal(Vector2 p)
            {
                foreach (var obstacle in scenery)
                    if (obstacle.bounds.SqrDistance(p) < .8f * .8f)
                        Assert.Fail($"Seasonal spawn {p} near {obstacle.name}");
            }
            for (int day = 1; day <= 120; day++)
                for (int slot = 0; slot < 6; slot++)
                {
                    Vector2 mushroom = WildMushroomSpawnRules.RollSpawnPosition("ForestZone", slot, day);
                    CheckSeasonal(mushroom);
                    foreach (WinterForestSpawnKind kind in System.Enum.GetValues(typeof(WinterForestSpawnKind)))
                        CheckSeasonal(WinterForestSpawnRules.RollSpawnPosition(kind, slot, day));
                    CheckSeasonal(WinterForestSpawnRules.RollSpawnPosition(WinterForestSpawnKind.Deer, slot + 97, day));
                }
        }

        internal static void Cross(Rigidbody2D player, Vector2 deck)
        {
            const float step = 4f * .02f, reach = 3f;                                                       // one step of physics at walking pace
            Vector2 home = player.position;
            try
            {
                for (int side = -1; side <= 1; side += 2)
                    for (float feet = -1.3f; feet <= 1.31f; feet += .1f)
                    {
                        // The planks reach this far to either side: from there the way is free, whatever grows beside the lane further off.
                        Vector2 at = deck + new Vector2(-side * (WorldStream.Deck.x * .5f + .3f), feet + .5f);
                        float walked = 0f;
                        for (int i = 0; i < 160 && (at.x - deck.x) * side < reach; i++)
                        {
                            player.position = at;
                            Vector2 next = PlayerMovementBlockingBridge.ResolvePosition(player, Vector2.right * side * step);
                            Assert.Greater((next - at).magnitude, step * .2f, $"stuck on the bridge {deck} at {at - deck}, feet {feet:0.0} from its middle, going {(side > 0 ? "right" : "left")}, a body of {WorldMovementBlockingRules.ResolveBodyRadius(player, player.GetComponent<Collider2D>()):0.00} with feet {WorldBodies.HeroFeet}, by "
                                + string.Join(", ", Physics2D.OverlapCircleAll(at, .7f).Where(c => !c.isTrigger && c.attachedRigidbody != player).Select(c => $"{c.name} {(Vector2)c.bounds.min - deck}..{(Vector2)c.bounds.max - deck}")));
                            walked += (next - at).magnitude;
                            at = next;
                        }
                        Assert.GreaterOrEqual((at.x - deck.x) * side, reach, $"never over the bridge {deck}");
                        Assert.Less(walked, reach * 2f + 1.2f, $"a long way round over the bridge {deck}");
                    }
                foreach (float x in new[] { -1f, 0f, 1f })
                    for (int way = -1; way <= 1; way += 2)
                    {
                        Vector2 at = deck + new Vector2(x, .5f);
                        for (int i = 0; i < 60; i++)
                        {
                            player.position = at;
                            at = PlayerMovementBlockingBridge.ResolvePosition(player, Vector2.up * way * step);
                        }
                        Assert.Less(Mathf.Abs(at.y - .5f - deck.y), 1.1f, $"off the bridge {deck} into the water at {at - deck}");
                        Assert.Greater(Mathf.Abs(at.y - .5f - deck.y), .7f, $"the planks of {deck} end too early at {at - deck}");   // the upper cliff comes that close to one of them
                    }
            }
            finally { player.position = home; }
        }

        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            var scene = SceneManager.GetSceneByName("ForestZone");
            if (scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
        }
    }
}
#endif
