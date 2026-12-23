#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using FantasyMerchant.Farm;
using FantasyMerchant.Fishing;
using FantasyMerchant.Map;
using FantasyMerchant.NPC;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.PlayMode
{
    public class LakeShorePlayModeTests
    {
        [UnityTest]
        public IEnumerator ShoreWalksCastsAndWildlife()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(LakeNavContext.LakeScenePath,
                new LoadSceneParameters(LoadSceneMode.Additive));
            for (int i = 0; i < 8; i++) yield return null;
            var lake = SceneManager.GetSceneByName(LakeNavContext.LakeSceneName);
            var root = GameObject.Find("ForestRoot").transform;
            var layer = root.Find("LakeShoreLife");
            Assert.IsNotNull(layer);
            Assert.IsFalse(KappaSpawnSceneGate.IsForestScene(lake));
            Assert.IsNull(GameObject.Find("KappaNpcPlaceholder"));
            var pier = root.Find("LakeFishingBridge/TimberPier").GetComponent<SpriteRenderer>();
            var store = root.Find("NolandShop/NolandShop_Building/PixelArt").GetComponent<SpriteRenderer>();
            Assert.AreSame(Resources.Load<Texture2D>("CoastMarket"), pier.sprite.texture);
            Assert.AreEqual("shop_Noland", store.sprite.name);
            foreach (Vector3 step in LakeZoneContentLayoutRules.BridgePlankLocalOffsets)
                Assert.IsTrue(pier.bounds.Contains(root.TransformPoint(LakeZoneContentLayoutRules.BridgeRootLocalPosition + step)));
            Assert.IsTrue(store.bounds.Contains(GameObject.Find("NolandShop_EntryDoor").transform.position));
            Vector2 heroStart = GameObject.Find("Player").transform.position;
            Assert.IsFalse(root.Find("NolandShop/NolandShop_Walls").GetComponentsInChildren<Collider2D>().Any(c => c.OverlapPoint(heroStart)), "The hero starts inside the shop");
            var seals = Object.FindFirstObjectByType<LakeSeals>();
            Assert.IsNotNull(seals, "No seals live in the lake");
            seals.CallAshore();
            yield return null;
            yield return null;
            Assert.AreEqual(3, seals.Ashore);
            Assert.Zero(layer.GetComponentsInChildren<Collider2D>().Count(c => c.name.StartsWith("Seal")), "A seal blocks the way");
            var spots = root.GetComponentsInChildren<FishingSpot>();
            Assert.AreEqual(4, spots.Length);
            var pc = GameObject.Find("Player").GetComponent<Rigidbody2D>();
            var col = pc.GetComponent<Collider2D>();
            var radius = WorldMovementBlockingRules.ResolveBodyRadius(pc, col);
            Vector2 Move(Vector2 p, Vector2 q) => WorldMovementBlockingRules.ResolveMovement(p, q, radius, pc.GetInstanceID(), col);
            var original = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(lake);
            try
            {
                Physics2D.SyncTransforms();
                var obstacles = layer.GetComponentsInChildren<BoxCollider2D>();
                var palms = layer.Cast<Transform>().Where(t => t.name == "CoconutPalm").ToArray();
                Assert.Greater(palms.Length, 24);
                // Every palm is well over the hero's head: over twice its whole picture, hat room included.
                float heroHeight = GameObject.Find("Player").transform.Find(WorldArt.ChildName).GetComponent<SpriteRenderer>().bounds.size.y;
                foreach (var palm in palms) Assert.Greater(palm.GetComponent<SpriteRenderer>().bounds.size.y, heroHeight * 2.4f);
                foreach (var o in obstacles)
                {
                    Assert.IsTrue(WorldMovementTagBlockingRules.OverlapsSolid(o.bounds.center, .1f, col));
                    Assert.IsFalse(o.isTrigger);
                }
                foreach (var palm in palms)
                {
                    Vector2 trunk = palm.GetComponent<Collider2D>().bounds.center;
                    Assert.AreNotEqual(trunk, Move(trunk + Vector2.left * Mathf.Sign(trunk.x) * 1.5f, trunk), "Walked into a palm");
                }
                foreach (var path in LakeShoreLife.Paths)
                    foreach (var p in path.Line)
                        if (Mathf.Abs(p.x) < 31f && p.y < 9f) Assert.IsFalse(WorldMovementTagBlockingRules.OverlapsSolid(p, radius, col), $"Path blocked at {p}");
                Vector2 start = LakeZoneBiomeLayoutRules.PlayerSpawnPosition;
                var reached = new System.Collections.Generic.HashSet<Vector2Int>();
                var cells = new System.Collections.Generic.Queue<Vector2Int>();
                cells.Enqueue(Vector2Int.RoundToInt(start * 2));
                while (cells.Count > 0)
                {
                    var a = cells.Dequeue();
                    if (!reached.Add(a)) continue;
                    foreach (var step in new[] {Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right})
                    {
                        var b = a + step;
                        if (Mathf.Abs(b.x) >= 64 || Mathf.Abs(b.y) >= 20 || reached.Contains(b)) continue;
                        Vector2 dest = (Vector2)b * .5f;
                        if (Move((Vector2)a * .5f, dest) == dest) cells.Enqueue(b);
                    }
                }
                void Reach(Vector2 p, float arm = .9f)
                {
                    float nearest = reached.Min(c => Vector2.Distance((Vector2)c * .5f, p));
                    Assert.Less(nearest, arm, $"Unreachable {p}");
                }
                Reach(GameObject.Find("NolandShop_EntryDoor").transform.position);
                Reach(GameObject.Find("LakeForestExitGate").transform.position);
                Vector2 arrival = ZoneWarpSpawnPositionResolver.Resolve(ZoneWarpSpawnKind.LakeFromForest);
                Reach(arrival);
                Assert.IsFalse(WorldMovementTagBlockingRules.OverlapsSolid(arrival, radius, col));
                Assert.IsFalse(store.bounds.Intersects(GameObject.Find("LakeForestExitGate/PixelArt").GetComponent<SpriteRenderer>().bounds), "The gate stands on the shop");
                Assert.IsTrue(WorldMovementTagBlockingRules.OverlapsSolid(new Vector2(store.bounds.center.x, store.bounds.max.y - 1.5f), radius, col), "Nobody walks on the roof");
                Assert.IsTrue(WorldMovementTagBlockingRules.OverlapsSolid(new Vector2(-12f, 0f), radius, col), "Nobody stands on the shop window");
                var pickups = root.GetComponentsInChildren<LakeBeachMaterialPickup>();
                Assert.AreEqual(3, pickups.Length);
                foreach (var shell in pickups)
                {
                    Assert.IsFalse(LakeBridgeWalkableRules.BlocksHeroMovement(shell.transform.position));
                    Reach(shell.transform.position);
                }
                var nodes = Object.FindObjectsByType<FarmGatherNode>(FindObjectsSortMode.None).Where(n => n.gameObject.scene == lake).ToArray();
                Assert.AreEqual(16, nodes.Length);
                foreach (var node in nodes)
                    Assert.IsFalse(store.bounds.Contains(node.transform.position), node.name + " sits on Noland's shop");
                foreach (var n in nodes)
                {
                    Assert.IsFalse(LakeBridgeWalkableRules.BlocksHeroMovement(n.transform.position));
                    // Trees and rocks turn solid a moment after loading, so the hero gathers from beside them.
                    Reach(n.transform.position, 1.2f);
                }
                for (int i = 0; i <= 144; i++)
                {
                    float x = 6 + .1f * i;
                    var p = new Vector2(x, -5 - Mathf.Min(1.6f, (x - 6) * .125f));
                    Reach(p);
                    var active = spots.Where(s => s.OwnsCastAt(p) && s.GetComponent<Collider2D>().OverlapPoint(p)).ToArray();
                    Assert.AreEqual(1, active.Length, $"Cast at {p}");
                    Assert.AreEqual(x < 17 ? FishRarity.Common : x < 19.4f ? FishRarity.Rare : FishRarity.Legendary, active[0].ZoneRarity);
                }
                Assert.IsFalse(spots.Any(s => s.OwnsCastAt(new Vector2(6,-3))));
            }
            finally { SceneManager.SetActiveScene(original); }

            var gull = layer.Find("Gull");
            var wave = layer.Find("Wave");
            var fish = layer.GetComponentsInChildren<SpriteRenderer>().Where(sr => sr.name == "Fish").ToArray();
            Vector3 g = gull.localPosition, w = wave.localPosition;
            float old = Time.captureDeltaTime;
            bool jumped = false, splash = false;
            try
            {
                Time.captureDeltaTime = .08f;
                for (int frame = 0; frame < 80; frame++)
                {
                    yield return null;
                    jumped |= fish.Any(sr => sr.enabled);
                    splash |= layer.Find("Splash").GetComponent<SpriteRenderer>().enabled;
                }
                Assert.IsTrue(jumped && splash);
                Assert.AreNotEqual(g, gull.localPosition);
                Assert.AreNotEqual(w, wave.localPosition);
            }
            finally { Time.captureDeltaTime = old; }
        }

        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            var s = SceneManager.GetSceneByName(LakeNavContext.LakeSceneName);
            if (s.isLoaded) yield return SceneManager.UnloadSceneAsync(s);
        }
    }
}
#endif
