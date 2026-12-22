#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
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
            Walk(new Vector2(0, -6), new Vector2(0, -8));
            Assert.IsFalse(WorldMovementTagBlockingRules.OverlapsSolid(new Vector2(-3, 4.7f), radius, col));
            Assert.AreNotEqual(new Vector2(2, 4.7f), Resolve(new Vector2(-3, 4.7f), new Vector2(2, 4.7f)));
            Assert.AreNotEqual(new Vector2(2, 5), Resolve(new Vector2(-3, 5), new Vector2(2, 5)));
            Assert.AreNotEqual(new Vector2(-23, 3), Resolve(new Vector2(-27, 3), new Vector2(-23, 3)));
            Vector2 edge = new Vector2(-25f - .825f - radius * .75f, 3);
            Assert.IsTrue(WorldMovementTagBlockingRules.OverlapsSolid(edge, radius, col));
            Assert.AreEqual(edge, Resolve(edge, edge + Vector2.right * .1f));
            Assert.Less(Resolve(edge, edge + Vector2.left * .1f).x, edge.x);
            foreach (Transform obj in layer)
            {
                if (obj.name == "MossRock" || obj.name == "Falls" ||
                    (obj.name == "Brook" && Mathf.Abs(obj.localPosition.y - ForestScenery.BridgeCenter.y) > .8f))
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
            Assert.IsTrue(reached.Contains(new Vector2Int(-13, 12)));
            Assert.IsTrue(reached.Contains(new Vector2Int(4, 12)));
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

        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            var scene = SceneManager.GetSceneByName("ForestZone");
            if (scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
        }
    }
}
#endif
