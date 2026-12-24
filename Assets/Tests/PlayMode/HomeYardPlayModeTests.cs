#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.Farm;
using FantasyMerchant.Map;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.PlayMode
{
    public sealed class HomeYardPlayModeTests
    {
        [UnityTest]
        public IEnumerator HomeYard_EverythingIsInPlaceAndCanBeWalkedTo()
        {
            yield return Load("Main");
            for (int i = 0; i < 6; i++) yield return null;
            yield return new WaitForSecondsRealtime(.3f);
            Scene main = SceneManager.GetSceneByName("Main");
            GameObject Root(string name) => main.GetRootGameObjects().FirstOrDefault(o => o.name == name);
            Assert.IsNotNull(Root(HomeYardScenery.RootName));
            HashSet<Vector2Int> reached = Walk(main, Vector2.zero, new RectInt(-104, -30, 208, 56));

            foreach (var entry in HomeYardLayoutRules.Spots)
            {
                GameObject host = Root(entry.Key);
                Assert.IsNotNull(host, entry.Key);
                Assert.Less(Vector2.Distance(entry.Value.Use, host.transform.position), .01f, entry.Key);
                Assert.IsTrue(host.transform.Find(WorldArt.ChildName), entry.Key + " has no picture");
                if (host.TryGetComponent<SpriteRenderer>(out var square)) Assert.IsTrue(square.forceRenderingOff, entry.Key + " still shows its square");
                Bounds use = host.GetComponents<Collider2D>().First(c => c.isTrigger).bounds;
                Assert.IsTrue(CanTouch(main, reached, use), $"{entry.Key} cannot be used at {use}");
            }
            Assert.IsTrue(reached.Any(c => Vector2.Distance((Vector2)c * .5f, HomeYardLayoutRules.Spots["House"].Use) < .5f), "doorstep");
            foreach (Vector2 bed in HomeYardLayoutRules.GardenBeds)
                Assert.IsTrue(reached.Any(c => Vector2.Distance((Vector2)c * .5f, bed) < 1.2f), $"Garden bed {bed}");

            // Moving the yard about must not change what a day of gathering brings in.
            var nodes = Object.FindObjectsByType<FarmGatherNode>(FindObjectsSortMode.None).Where(n => n.gameObject.scene == main).ToArray();
            Assert.AreEqual(11, nodes.Length);
            CollectionAssert.AreEquivalent(new[] { 3, 3, 3, 2 }, nodes.GroupBy(n => n.Kind).Select(g => g.Count()).ToArray());
            foreach (FarmGatherNode node in nodes)
            {
                Vector2 p = node.transform.position;
                Assert.IsFalse(HomeYardLayoutRules.KeepClear(p), $"{node.name} in the way at {p}");
                Assert.IsTrue(reached.Any(c => Vector2.Distance((Vector2)c * .5f, p) < 1.2f), $"No approach to {node.name} at {p}");
            }
        }

        [UnityTest]
        public IEnumerator HomeYard_TreesGiveWayToWhatThePlayerBuilds()
        {
            yield return Load("Main");
            for (int i = 0; i < 6; i++) yield return null;
            Transform yard = SceneManager.GetSceneByName("Main").GetRootGameObjects().First(o => o.name == HomeYardScenery.RootName).transform;
            Transform tree = yard.Cast<Transform>().First(t => t.name.Contains("_tree"));
            var built = new GameObject("Placed_AF001_test", typeof(BoxCollider2D));
            SceneManager.MoveGameObjectToScene(built, yard.gameObject.scene);
            try
            {
                built.transform.position = tree.position;
                built.GetComponent<BoxCollider2D>().isTrigger = true;
                yield return new WaitForSecondsRealtime(.7f);
                Assert.IsFalse(tree.gameObject.activeSelf);
                built.transform.position = new Vector3(0, 90, 0);
                yield return new WaitForSecondsRealtime(.7f);
                Assert.IsTrue(tree.gameObject.activeSelf);
            }
            finally { Object.Destroy(built); }
        }

        [UnityTest]
        public IEnumerator ShopRoom_FittingsLeaveKeeperAndDoorReachable()
        {
            var wrong = new List<string>();
            foreach (string id in ShopInteriorRegistry.Interiors.Select(s => s.SceneName))
            {
                yield return Load(id);
                yield return new WaitForSecondsRealtime(.4f);
                Scene shop = SceneManager.GetSceneByName(id);
                var all = shop.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).ToArray();
                Transform fittings = all.First(t => t.name == InteriorScenery.FittingsName);
                bool noland = all.Any(t => t.name == "NolandShop_Counter");
                foreach (InteriorScenery.Fitting f in InteriorScenery.FittingsOf(InteriorScenery.RoomOf(id)))
                    Assert.AreEqual(!(noland && f.Name == "Till"), (bool)fittings.Find(f.Name), id + " " + f.Name);
                ShopInteriorDef def = ShopInteriorRegistry.Interiors.First(s => s.SceneName == id);
                // Whoever strolls through the aisle at this moment walks on; the room itself has to leave the way free.
                foreach (Transform who in all.Where(t => def.Npcs.Any(n => n.ObjectName == t.name)))
                    foreach (Collider2D body in who.GetComponentsInChildren<Collider2D>()) body.enabled = false;
                HashSet<Vector2Int> reached = Walk(shop, def.PlayerSpawn, new RectInt(-14, -12, 28, 24));
                Bounds exit = all.First(t => t.name == "Exit_Door").GetComponent<Collider2D>().bounds;
                if (!CanTouch(shop, reached, exit)) wrong.Add(id + " exit");
                foreach (ShopNpcSpawnDef npc in def.Npcs)
                    if (!reached.Any(c => Vector2.Distance((Vector2)c * .5f, npc.LocalPosition) < 1.3f)) wrong.Add(id + " " + npc.ObjectName);
                yield return SceneManager.UnloadSceneAsync(shop);
            }
            Assert.IsEmpty(wrong, string.Join(", ", wrong));
        }

        private static bool CanTouch(Scene scene, HashSet<Vector2Int> reached, Bounds use)
        {
            var before = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(scene);
            try
            {
                var body = GameObject.Find("Player").GetComponent<Rigidbody2D>();
                var col = body.GetComponent<Collider2D>();
                return Touches(reached, use, WorldMovementBlockingRules.ResolveBodyRadius(body, col), body, col);
            }
            finally { SceneManager.SetActiveScene(before); }
        }

        private static IEnumerator Load(string id)
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/" + id + ".unity", new LoadSceneParameters(LoadSceneMode.Additive));
            yield return null;
        }

        /// <summary>From any reached cell the hero walks straight at it and ends up touching it, not just near it.</summary>
        internal static bool Touches(HashSet<Vector2Int> reached, Bounds use, float radius, Rigidbody2D body, Collider2D col)
        {
            use.Expand(new Vector3(-.1f, -.1f, 1f));
            foreach (Vector2Int cell in reached)
            {
                Vector2 at = (Vector2)cell * .5f;
                if (use.SqrDistance(at) > 1f) continue;
                for (int i = 0; i < 12; i++)
                {
                    if (use.Intersects(new Bounds(at, col.bounds.size))) return true;
                    Vector2 to = Vector2.MoveTowards(at, use.center, .1f);
                    if (WorldMovementBlockingRules.ResolveMovement(at, to, radius, body.GetInstanceID(), col) != to) break;
                    at = to;
                }
            }
            return false;
        }

        /// <summary>Every half-unit step the hero's body can take from the start, within the given cells.</summary>
        private static HashSet<Vector2Int> Walk(Scene scene, Vector2 start, RectInt cells)
        {
            var before = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(scene);
            try
            {
                Physics2D.SyncTransforms();
                var body = GameObject.Find("Player").GetComponent<Rigidbody2D>();
                var col = body.GetComponent<Collider2D>();
                float radius = WorldMovementBlockingRules.ResolveBodyRadius(body, col);
                var first = Vector2Int.RoundToInt(start * 2);
                var reached = new HashSet<Vector2Int> { first };
                var queue = new Queue<Vector2Int>(reached);
                while (queue.Count > 0)
                {
                    Vector2Int from = queue.Dequeue();
                    foreach (Vector2Int step in new[] { Vector2Int.left, Vector2Int.right, Vector2Int.up, Vector2Int.down })
                    {
                        Vector2Int next = from + step;
                        if (!cells.Contains(next) || reached.Contains(next)) continue;
                        Vector2 to = (Vector2)next * .5f;
                        if (WorldMovementBlockingRules.ResolveMovement((Vector2)from * .5f, to, radius, body.GetInstanceID(), col) != to) continue;
                        reached.Add(next);
                        queue.Enqueue(next);
                    }
                }
                return reached;
            }
            finally { SceneManager.SetActiveScene(before); }
        }

        [UnityTearDown]
        public IEnumerator Unload()
        {
            for (int i = SceneManager.sceneCount - 1; i >= 0; i--)
            {
                Scene scene = SceneManager.GetSceneAt(i);
                if (scene.isLoaded && scene.path.StartsWith("Assets/Scenes/")) yield return SceneManager.UnloadSceneAsync(scene);
            }
        }
    }
}
#endif
