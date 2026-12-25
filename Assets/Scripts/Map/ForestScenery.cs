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
        private const float CliffTop = 16.9f;

        /// <summary>The flat stone at the pool's near bank where the kappa comes up.</summary>
        public static readonly Vector2 Perch = new(1.1f, 3.75f);

        /// <summary>The trail's bridge and the footbridge further up the brook.</summary>
        public static readonly Vector2 BridgeCenter = new(15f, -6f);
        public static readonly Vector2 FootbridgeCenter = new(14.3f, -.2f);

        public static readonly WorldPath Brook = new(false, new(8.6f, 5.6f), new(12f, 4.8f), new(14.6f, 2.8f), new(14.2f, -.4f),
            new(15.4f, -3.2f), new(15f, -6f), new(15.7f, -8.6f), new(15.2f, -12.4f));

        /// <summary>The trail between the gates, the way down to the lake, and the walks past the pool and through both wings.</summary>
        public static readonly WorldPath[] Paths =
        {
            new(true, new(-51f, -6.8f), new(-47f, -6.8f), new(-42.6f, -6.2f), new(-38f, -6.9f), new(-32f, -6f), new(-26f, -5.7f), new(-20f, -6.3f), new(-12f, -6.2f), new(-5f, -5.8f), new(3f, -6.2f),
                new(10f, -5.8f), new(15f, -6f), new(21f, -6.3f), new(27f, -5.7f), new(33f, -6.3f), new(38f, -5.8f), new(42.6f, -6.8f), new(46.4f, -6.8f), new(51.4f, -6.8f)),
            new(false, new(-8f, -6f), new(-9.4f, -2.8f), new(-7.2f, .8f), new(-3f, 2.3f), new(1f, 2.5f), new(6f, 2.3f), new(10f, 1f),
                new(14.3f, -.2f), new(17.4f, .3f), new(21f, 2.4f), new(25.5f, 2f), new(27.2f, -2f), new(26f, -5.8f)),
            new(false, new(-9.4f, -2.8f), new(-13.5f, -1.2f), new(-17f, 2.4f), new(-22f, 4.6f), new(-27f, 3.2f), new(-28.6f, -1f), new(-27f, -5.8f)),
            new(false, new(-17f, 2.4f), new(-14.4f, 5f), new(-12.6f, 7.4f)),
            new(false, new(17.4f, .3f), new(16.8f, 4f), new(13.8f, 7.6f)),
        };

        /// <summary>The trail from the gate home to the dungeon.</summary>
        public static readonly WorldPath[] Trail = { Paths[0] };

        /// <summary>Where a walk or a lane leaves the trail: a point on its line just past the trail's edge, and the way it goes.</summary>
        public static readonly (Vector2 At, bool Up)[] Forks = { (new(-27.4f, -4.1f), true), (new(-20.3f, -8.2f), false), (new(-8.7f, -4.2f), true), (new(26.3f, -4.1f), true), (new(23.8f, -8f), false) };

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

        /// <summary>True on the trail and the walks beside it.</summary>
        public static bool OnWalk(Vector2 point)
        {
            foreach (WorldPath path in Paths) if (path.Near(point, 0f)) return true;
            return false;
        }

        /// <summary>True on the paths, water, bridges and gate approaches: nothing wild grows there.</summary>
        public static bool KeepClear(Vector2 point) => KeepClear(point, .4f);

        public static bool KeepClear(Vector2 point, float margin)
        {
            foreach (WorldPath path in Paths) if (path.Near(point, margin)) return true;
            if (Brook.Near(point, margin + .4f) || WorldStream.OnDeck(point, 1f, Decks)) return true;
            Vector2 pool = point - (Vector2)ForestZoneExpandedLayoutRules.WaterZoneLocalPosition;
            if (Mathf.Abs(pool.x) < 10.6f && pool.y > -3.6f && point.y < CliffTop) return true;
            if (Mathf.Abs(point.x) < CliffSize.x * .5f + .6f && point.y > CliffFoot.y - .8f && point.y < CliffTop) return true;
            if (ZoneGate.Covers("gate_lake", ForestZoneExpandedLayoutRules.LakeGateLocalPosition, point) || ZoneGate.Covers("gate_home", ForestZoneExpandedLayoutRules.ForestExitLocalPosition, point)
                || ZoneGate.Covers("gate_dungeon", ForestZoneExpandedLayoutRules.DungeonGateLocalPosition, point)
                || GateWalk.Beside(ForestZoneExpandedLayoutRules.ForestExitLocalPosition, Trail, point) || GateWalk.Beside(ForestZoneExpandedLayoutRules.DungeonGateLocalPosition, Trail, point)
                || GateWalk.Beside(ForestZoneExpandedLayoutRules.LakeGateLocalPosition, ForestHillLayoutRules.LakeWay, point)) return true;
            return ForestHillLayoutRules.KeepClear(point, margin);
        }

        private static readonly Vector2[] Decks = { BridgeCenter, FootbridgeCenter };

        private void Awake()
        {
            layer = new GameObject("ForestScenery").transform;
            layer.SetParent(transform, false);
            painted = WorldArt.LayGround(transform, "Forest", ForestHillLayoutRules.ZoneCenter);
            if (painted)
                foreach (string square in new[] { "ForestTrail", "WaterZone" })
                    if (transform.Find(square) is { } host) WorldArt.Hide(host.gameObject);
            for (int i = Paths.Length - 1; i >= 0 && !painted; i--) Paths[i].Lay(layer, "Trail" + i, "wood");
            BuildFalls();
            BuildBrook();
            foreach (Vector2 bridge in Decks) WorldStream.Bridge(layer, bridge);
            foreach (var (at, up) in Forks) Corner(at, up);
            foreach (WorldPath stream in ForestHillLayoutRules.Streams) WorldStream.Bank(layer, stream, ForestHillLayoutRules.Bridges);
            foreach (Vector2 bridge in ForestHillLayoutRules.Bridges) WorldStream.Bridge(layer, bridge);
            ForestHill.Dress(layer);
            ForestWoods.Plant(layer);
            FantasyMerchant.Farm.SceneryGather.Tend(layer, ForestHillLayoutRules.Area);

            string[] names = { "WildRabbit", "Songbird", "RedSquirrel", "RedFox" };
            string[] pictures = { "wild_rabbit", "wild_bird", "wild_squirrel", "wild_fox" };
            // Habitats outside the central gathering ground and the gate approaches.
            Vector2[] homes = { new(-19, 0), new(19, 6.2f), new(22, -1), new(-23, 2), new(-14, 6.6f), new(29, 3) };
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
            WorldFlow.Pour(WorldArt.Place(layer, "Falls", "falls", CliffFoot + Vector2.down * .2f), 42f, 120f, 30f, WorldStream.Gentle * .9f);
            for (int i = 0; i < 5; i++) // rings run out over the pool from where the water lands
                WorldArtLoop.Play(WorldArt.Place(layer, "FallRing" + i, "ripple", CliffFoot + new Vector2(-2.8f + i * 1.4f, -1.35f - i % 2 * .35f), WorldArt.Path + 3), "ripple", 5f, i * 1.7f);

            // The pool's round ends, past the straight sides of the water zone itself.
            Vector2 pool = ForestZoneExpandedLayoutRules.WaterZoneLocalPosition;
            for (int side = -1; side <= 1; side += 2)
                WorldStream.Solid(layer, "PoolEnd", pool + Vector2.right * side * 8.2f, new Vector2(1.9f, 3f));
            WorldCurrent.Still(layer, pool + Vector2.up * .4f, new Vector2(ForestZoneExpandedLayoutRules.WaterZoneScale.x + 4.4f, ForestZoneExpandedLayoutRules.WaterZoneScale.y + 1.8f));
            Vector2[] rings = { new(-5.6f, .4f), new(-2.2f, -1.2f), new(3.6f, -.6f), new(6.4f, .9f), new(-.6f, .7f) };
            for (int i = 0; i < rings.Length; i++)
                WorldArtLoop.Play(WorldArt.Place(layer, "Ripple" + i, "ripple", pool + rings[i], WorldArt.Path + 2), "ripple", 3f, i * 1.3f);
            WorldLeaps.Settle(layer, pool + Vector2.down * .5f, new Vector2(12.6f, 1.7f), 2);
            WorldLeaps.Settle(layer, CliffFoot + Vector2.down * 1.1f, new Vector2(4.6f, .3f), 1, true);

            WorldArt.Place(layer, PerchName, "perch", Perch, WorldArt.Flat);
            WorldScenery.Plant(layer, "Toro0", "toro", new Vector2(-1.9f, 3.05f), new Vector2(.7f, .3f));
            WorldScenery.Plant(layer, "Toro1", "toro", new Vector2(4.1f, 3.05f), new Vector2(.7f, .3f));
            WorldScenery.Plant(layer, "PoolSign", "sign_kappa", new Vector2(-4.4f, 3.05f), new Vector2(1.9f, .25f));
            // The two great gates are out of sight from the trail's middle, so its forks say where they are.
            WorldScenery.Plant(layer, "WayToLake", "sign_way_lake", new Vector2(-17.6f, -7.9f), new Vector2(.4f, .25f));
            WorldScenery.Plant(layer, "WayToDungeon", "sign_way_dungeon", new Vector2(-14.6f, -4.3f), new Vector2(.4f, .25f));
            WorldScenery.Plant(layer, "Willow0", "willow", new Vector2(-10.4f, 3.9f), new Vector2(.7f, .5f));
            WorldScenery.Plant(layer, "Willow1", "willow", new Vector2(10.6f, 7.4f), new Vector2(.7f, .5f));
            WorldScenery.Plant(layer, "Bench0", "bench", new Vector2(-12.6f, 8.6f), new Vector2(1.7f, .35f));
            WorldScenery.Plant(layer, "Bench1", "bench", new Vector2(13.8f, 8.7f), new Vector2(1.7f, .35f));
        }

        private void BuildBrook()
        {
            if (!painted) Brook.Lay(layer, "BrookWater", "brook");
            WorldStream.Bank(layer, Brook, Decks);
            foreach (Vector2 point in new Vector2[] { new(12.6f, 2.9f), new(19.4f, 4.6f), new(12.8f, -2.9f), new(17f, -3.9f), new(17.4f, -8.9f), new(13.4f, -8.4f),
                new(-25, -.6f), new(23, 7.6f), new(31.5f, 1.4f), new(-32, 1.2f), new(-23.6f, -9f), new(27.4f, -9) })
                Named("MossRock", WorldScenery.Plant(layer, "Rock" + point, "rock2", point, new Vector2(1.6f, .8f)));
        }

        // Both corners of a fork look the same: a lamp, a bed of flowers and a round bush, in a row along the trail.
        private void Corner(Vector2 at, bool up)
        {
            string flowers = up ? "bed5" : "bed1";
            for (int side = -1; side <= 1; side += 2)
            {
                Set("lamp", 1.45f, 0f, new Vector2(.3f, .16f));
                Set("hydrangea" + (up ? 0 : 1), 4.5f, up ? -.1f : -.3f, new Vector2(1f, .45f));
                Vector2 bed = at + new Vector2(side * 2.85f, up ? -.15f : -.05f);
                if (!KeepClear(bed, .1f)) WorldArt.Place(layer, "CornerBed" + bed, flowers, bed, WorldArt.Flat);

                void Set(string id, float aside, float rise, Vector2 foot)
                {
                    Vector2 spot = at + new Vector2(side * aside, rise);
                    if (!KeepClear(spot, .1f)) WorldScenery.Plant(layer, "Corner" + id + spot, id, spot, foot);
                }
            }
        }

        private static void Named(string name, SpriteRenderer sr)
        {
            if (sr) sr.gameObject.name = name;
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
