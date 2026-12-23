using System.Collections.Generic;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>
    /// The forest's landscape: the great falls and the kappa's pool at the top, the brook that runs from it across the
    /// trail, two bridges, winding paths and the animals. Only water, rock and rails block movement.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ForestScenery : MonoBehaviour
    {
        public const string PerchName = "KappaPerch";

        /// <summary>Foot of the cliff and of the falling water, just behind the pool.</summary>
        public static readonly Vector2 CliffFoot = new(0f, 8.5f);
        private static readonly Vector2 CliffSize = new(23f, 2.5f);

        /// <summary>The flat stone at the pool's near bank where the kappa comes up.</summary>
        public static readonly Vector2 Perch = new(1.1f, 3.75f);

        /// <summary>The trail's bridge and the footbridge further up the brook.</summary>
        public static readonly Vector2 BridgeCenter = new(15f, -6f);
        public static readonly Vector2 FootbridgeCenter = new(14.3f, -.2f);
        public const float DeckWidth = 4.8f;
        public const float DeckDepth = 2.2f;

        public static readonly WorldPath Brook = new(false, new(8.6f, 5.6f), new(12f, 4.8f), new(14.6f, 2.8f), new(14.2f, -.4f),
            new(15.4f, -3.2f), new(15f, -6f), new(15.7f, -8.6f), new(15.2f, -12.5f));

        /// <summary>The trail between the gates, the way down to the lake, and the walks past the pool and through both wings.</summary>
        public static readonly WorldPath[] Paths =
        {
            new(true, new(-39f, -6.4f), new(-32f, -6f), new(-26f, -5.7f), new(-20f, -6.3f), new(-12f, -6.2f), new(-5f, -5.8f), new(3f, -6.2f),
                new(10f, -5.8f), new(15f, -6f), new(21f, -6.3f), new(27f, -5.7f), new(32f, -6f), new(39f, -6.3f)),
            new(true, new(0f, -6f), new(.3f, -8f), new(0f, -12f)),
            new(false, new(-8f, -6f), new(-9.4f, -2.8f), new(-7.2f, .8f), new(-3f, 2.3f), new(1f, 2.5f), new(6f, 2.3f), new(10f, 1f),
                new(14.3f, -.2f), new(17.4f, .3f), new(21f, 2.4f), new(25.5f, 2f), new(27.2f, -2f), new(26f, -5.8f)),
            new(false, new(-9.4f, -2.8f), new(-13.5f, -1.2f), new(-17f, 2.4f), new(-22f, 4.6f), new(-27f, 3.2f), new(-28.6f, -1f), new(-27f, -5.8f)),
            new(false, new(-17f, 2.4f), new(-14.4f, 5f), new(-12.6f, 7.4f)),
            new(false, new(17.4f, .3f), new(16.8f, 4f), new(13.8f, 7.6f)),
        };

        private readonly System.Random dice = new System.Random();
        private readonly List<Visitor> visitors = new List<Visitor>();
        private Transform layer;
        private bool painted; // paths, pool and brook are all in the one picture
        private float Range(float min, float max) => Mathf.Lerp(min, max, (float)dice.NextDouble());

        private sealed class Visitor
        {
            public SpriteRenderer body;
            public Vector2 home, from, to;
            public float wait, elapsed, length;
            public int kind;
            public WorldArtLoop loop;
        }

        /// <summary>True on the paths, water, bridges and gate approaches: nothing wild grows there.</summary>
        public static bool KeepClear(Vector2 point) => KeepClear(point, .4f);

        public static bool KeepClear(Vector2 point, float margin)
        {
            foreach (WorldPath path in Paths) if (path.Near(point, margin)) return true;
            if (Brook.Near(point, margin + .4f) || OnDeck(point, 1f)) return true;
            Vector2 pool = point - (Vector2)ForestZoneExpandedLayoutRules.WaterZoneLocalPosition;
            if (Mathf.Abs(pool.x) < 10.6f && pool.y > -3.6f) return true;
            if (Mathf.Abs(point.x) < CliffSize.x * .5f + .6f && point.y > CliffFoot.y - .8f) return true;
            foreach (Vector2 gate in new Vector2[] { ForestZoneExpandedLayoutRules.LakeGateLocalPosition,
                ForestZoneExpandedLayoutRules.ForestExitLocalPosition, ForestZoneExpandedLayoutRules.DungeonGateLocalPosition })
                if (Mathf.Abs(point.x - gate.x) < 3f && point.y > gate.y - 2.2f && point.y < gate.y + 3f) return true;
            return false;
        }

        private static bool OnDeck(Vector2 point, float margin)
        {
            foreach (Vector2 deck in new[] { BridgeCenter, FootbridgeCenter })
                if (Mathf.Abs(point.x - deck.x) < DeckWidth * .5f + margin && Mathf.Abs(point.y - deck.y) < DeckDepth * .5f + margin) return true;
            return false;
        }

        private void Awake()
        {
            layer = new GameObject("ForestScenery").transform;
            layer.SetParent(transform, false);
            painted = WorldArt.LayGround(transform, "Forest");
            if (painted)
                foreach (string square in new[] { "ForestTrail", "WaterZone" })
                    if (transform.Find(square) is { } host) WorldArt.Hide(host.gameObject);
            for (int i = Paths.Length - 1; i >= 0 && !painted; i--) Paths[i].Lay(layer, "Trail" + i, "wood");
            BuildFalls();
            BuildBrook();
            BuildBridge(BridgeCenter);
            BuildBridge(FootbridgeCenter);
            ForestWoods.Plant(layer);

            string[] names = { "WildRabbit", "Songbird", "RedSquirrel", "RedFox" };
            string[] pictures = { "wild_rabbit", "wild_bird", "wild_squirrel", "wild_fox" };
            // Habitats outside the central gathering ground and the gate approaches.
            Vector2[] homes = { new(-19, 0), new(19, 7), new(22, -1), new(-23, 2), new(-14, 8), new(29, 3) };
            int count = dice.Next(4, homes.Length + 1);
            for (int i = 0; i < count; i++)
            {
                int kind = i % names.Length;
                Vector2 start = homes[i] + new Vector2(Range(-2, 2), Range(-1, 1));
                SpriteRenderer sr = WorldArt.Place(layer, names[kind] + (i < names.Length ? "" : i.ToString()), pictures[kind], start);
                WorldArtLoop loop = WorldArtLoop.Play(sr, pictures[kind], kind == 1 ? 8f : 3f, i);
                if (kind != 1 && loop) loop.Span(0, 2, 1.2f);
                visitors.Add(new Visitor { body = sr, loop = loop, kind = kind, home = homes[i], to = start, wait = Range(.1f, 1.8f) });
            }
        }

        private void BuildFalls()
        {
            SpriteRenderer cliff = WorldArt.Place(layer, "Cliff", "cliff", CliffFoot);
            WorldArt.Block(cliff.gameObject, CliffSize, new Vector2(0f, CliffSize.y * .5f));
            WorldArtLoop.Play(WorldArt.Place(layer, "Falls", "falls", CliffFoot + Vector2.down * .2f), "falls", 9f);

            // The pool's round ends, past the straight sides of the water zone itself.
            Vector2 pool = ForestZoneExpandedLayoutRules.WaterZoneLocalPosition;
            for (int side = -1; side <= 1; side += 2)
                Solid("PoolEnd", pool + Vector2.right * side * 8.2f, new Vector2(1.9f, 3f));
            Vector2[] rings = { new(-5.6f, .4f), new(-2.2f, -1.2f), new(3.6f, -.6f), new(6.4f, .9f), new(-.6f, .7f) };
            for (int i = 0; i < rings.Length; i++)
                WorldArtLoop.Play(WorldArt.Place(layer, "Ripple" + i, "ripple", pool + rings[i], WorldArt.Path + 2), "ripple", 3f, i * 1.3f);

            WorldArt.Place(layer, PerchName, "perch", Perch, WorldArt.Flat);
            WorldScenery.Plant(layer, "Toro0", "toro", new Vector2(-1.9f, 3.05f), new Vector2(.7f, .3f));
            WorldScenery.Plant(layer, "Toro1", "toro", new Vector2(4.1f, 3.05f), new Vector2(.7f, .3f));
            WorldScenery.Plant(layer, "PoolSign", "sign_kappa", new Vector2(-4.4f, 3.05f), new Vector2(1.9f, .25f));
            WorldScenery.Plant(layer, "Willow0", "willow", new Vector2(-10.9f, 4.4f), new Vector2(.7f, .5f));
            WorldScenery.Plant(layer, "Willow1", "willow", new Vector2(10.6f, 7.4f), new Vector2(.7f, .5f));
            WorldScenery.Plant(layer, "Bench0", "bench", new Vector2(-12.6f, 8.6f), new Vector2(1.7f, .35f));
            WorldScenery.Plant(layer, "Bench1", "bench", new Vector2(13.8f, 8.7f), new Vector2(1.7f, .35f));
        }

        private void BuildBrook()
        {
            if (!painted) Brook.Lay(layer, "BrookWater", "brook");
            for (int i = 0; i < Brook.Line.Count; i++)
            {
                Vector2 p = Brook.Line[i];
                // Open under both decks, so the hero can cross there and nowhere else.
                if (!OnDeck(p, -.1f)) Solid("Brook", p, new Vector2(1.5f, .7f));
                if (i % 5 == 2 && !OnDeck(p, .3f))
                    WorldArtLoop.Play(WorldArt.Place(layer, "Eddy" + i, "ripple", p, WorldArt.Path + 3), "ripple", 4f, i * .7f);
            }
            foreach (Vector2 point in new Vector2[] { new(12.6f, 2.9f), new(19.4f, 4.6f), new(12.8f, -2.9f), new(17f, -4.3f), new(17.4f, -8.9f), new(13.4f, -8.4f),
                new(-25, -.6f), new(23, 7.6f), new(31.5f, 1.4f), new(-32, 1.2f), new(-19, -8.9f), new(24, -9) })
                Named("MossRock", WorldScenery.Plant(layer, "Rock" + point, "rock2", point, new Vector2(1.6f, .8f)));
        }

        private void BuildBridge(Vector2 centre)
        {
            SpriteRenderer deck = WorldArt.Place(layer, "Deck" + centre, "bridge", centre, WorldArt.Flat);
            Named("TimberDeck", deck);
            deck.gameObject.tag = WorldMovementTagDefinitions.Bridge;
            // The near rail stands in front of whoever crosses.
            Named("TimberRail", WorldArt.Place(layer, "Rail" + centre, "bridge_rail", centre + Vector2.down * (DeckDepth * .5f + .1f)));
            for (int side = -1; side <= 1; side += 2)
                Solid("RailBlock", centre + Vector2.up * side * (DeckDepth * .5f + .1f), new Vector2(2.6f, .16f));
        }

        private static void Named(string name, SpriteRenderer sr)
        {
            if (sr) sr.gameObject.name = name;
        }

        private void Solid(string name, Vector2 centre, Vector2 size)
        {
            var node = new GameObject(name);
            node.transform.SetParent(layer, false);
            node.transform.position = centre;
            WorldArt.Block(node, size, Vector2.zero);
        }

        private void Update()
        {
            foreach (Visitor v in visitors)
            {
                if (!v.body) continue;
                if (v.wait > 0)
                {
                    v.wait -= Time.deltaTime;
                    if (v.wait > 0) continue;
                    v.from = v.to;
                    v.to = v.home + new Vector2(Range(-3, 3), Range(-1.5f, 1.5f));
                    v.body.flipX = v.to.x < v.from.x;
                    v.length = Mathf.Max(.45f, Vector2.Distance(v.from, v.to) / (v.kind == 1 ? 3.5f : 2f));
                    v.elapsed = 0;
                    if (v.kind != 1 && v.loop) v.loop.Span(2, 2, 8f);
                }
                v.elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(v.elapsed / v.length);
                Vector2 p = Vector2.Lerp(v.from, v.to, t);
                float lift = v.kind == 1 ? .95f * Mathf.Sin(Mathf.PI * t)
                    : (v.kind == 0 ? .28f : .08f) * Mathf.Abs(Mathf.Sin(Mathf.PI * t * Mathf.Ceil(v.length * 3)));
                v.body.transform.localPosition = p + Vector2.up * lift;
                if (t < 1) continue;
                v.wait = Range(.8f, 4f);
                if (v.kind != 1 && v.loop) v.loop.Span(0, 2, 1.2f);
            }
        }

        private void OnDestroy()
        {
            if (layer) Destroy(layer.gameObject);
        }
    }
}
