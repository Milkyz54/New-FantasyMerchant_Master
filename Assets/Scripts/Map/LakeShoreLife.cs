using System.Collections.Generic;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>
    /// Everything that stands and moves on the lake shore: sandy paths, coconut palms, beach things, the lighthouse,
    /// surf, gulls, crabs, boats and leaping fish. Ambient movement never consumes the fishing or event RNG.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class LakeShoreLife : MonoBehaviour
    {
        /// <summary>From the foot of the hill to the shop, the pier and along the sand on both sides.</summary>
        public static readonly WorldPath[] Paths =
        {
            new(true, new(0f, 15f), new(.2f, 10f), new(0f, 6.6f), new(.5f, 3.6f), new(-.4f, 1.2f), new(1.6f, -1.6f), new(4f, -4.2f), new(5.6f, -5f)),
            new(false, new(-.4f, 1.2f), new(-4f, -.6f), new(-8.6f, -1.9f), new(-13.5f, -1.9f), new(-19f, -1.9f), new(-23.5f, .4f), new(-28f, 2.6f), new(-34f, 2.2f), new(-42f, 3.4f), new(-51f, 3f)),
            new(false, new(.5f, 3.6f), new(5f, 3.2f), new(10f, 3.8f), new(16f, 3.1f), new(22f, 3.8f), new(28f, 3.1f), new(36f, 3.6f), new(44f, 3.1f), new(52f, 3.4f)),
            new(false, new(2.4f, -2.6f), new(-1.4f, -5.2f), new(-6.5f, -6.3f), new(-12.5f, -5.6f), new(-17.4f, -4.4f), new(-19f, -1.9f)),
            // Up through the grove to the foot of the hill.
            new(false, new(-23.5f, .4f), new(-25.7f, 3f), new(-25.6f, 7f), new(-24.8f, 11f), new(-24f, 15.4f)),
            new(false, new(10f, 3.8f), new(10.3f, 7f), new(9.8f, 11f), new(10f, 15.4f)),
            new(false, new(36f, 3.6f), new(36.6f, 8f), new(35.8f, 12f), new(36f, 15.5f)),
            new(false, new(-42f, 3.4f), new(-43f, 8f), new(-42f, 14.8f)),
            // Round the cove in the south.
            new(false, new(-12.5f, -5.6f), new(-13.8f, -9.4f), new(-13f, -14.4f)),
            new(false, new(-47.6f, -17.4f), new(-34f, -16.8f), new(-22f, -15.6f), new(-13f, -14.4f), new(-4f, -13.6f), new(1.4f, -12f), new(2.6f, -9.4f), new(.2f, -6.8f), new(-1.4f, -5.2f)),
            new(false, new(-44f, 3.2f), new(-46.6f, -3f), new(-45f, -10f), new(-46f, -17.3f)),
        };

        private static readonly Vector2[] Palms =
        {
            new(-31, 6.6f), new(-28.8f, 8.4f), new(-21.6f, 6.5f), new(-19.4f, 8.6f), new(-16.2f, 7.4f), new(-14.4f, 8.6f),
            new(4.2f, 8), new(6.4f, 6.4f), new(13.8f, 8.1f), new(16.4f, 6.4f), new(25.4f, 6.2f), new(28.6f, 8), new(31.6f, 6.6f),
            new(-31.4f, -1.6f), new(-30.2f, -6.8f), new(-26.6f, -3.6f), new(-25.4f, -8.9f), new(-21.2f, -7.4f), new(-17, -9.4f), new(-12.4f, -8.9f), new(-7.8f, -9.6f),
            new(-3.2f, -8.9f), new(-.4f, -9.6f), new(-23.2f, -2.4f), new(14.2f, .7f), new(25.4f, .8f), new(-9.9f, -7.3f),
            new(34f, 1f), new(43.6f, .9f), new(50.6f, 1.2f), new(38.6f, 6.8f), new(-34.6f, -4.4f), new(-39.4f, -6.6f), new(-51f, -1f), new(-30.6f, -14.4f), new(-40.4f, -14.8f), new(-51.2f, -14.6f), new(-8.2f, -15.4f),
        };

        private static readonly (string id, Vector2 at, Vector2 foot)[] Things =
        {
            ("parasol0", new(10.2f, 1.1f), new(1.6f, .4f)), ("parasol1", new(18.6f, .9f), new(1.6f, .4f)), ("parasol2", new(-25.6f, -5.6f), new(1.6f, .4f)),
            ("sandcastle", new(21.8f, .5f), new(1.6f, .5f)), ("rowboat", new(3.2f, -6.9f), new(3.2f, .9f)), ("fishnets", new(-20.9f, .9f), new(2.1f, .35f)),
            ("surfboards", new(7.4f, 1.3f), new(1.7f, .35f)), ("driftwood", new(-9.4f, -3.6f), new(2.2f, .4f)), ("driftwood", new(29.4f, .6f), new(2.2f, .4f)),
            ("boulder2", new(8.3f, -.35f), new(2.2f, .7f)), ("boulder1", new(6.1f, -2.7f), new(1.2f, .5f)), ("boulder0", new(-29.4f, -3.9f), new(1.8f, .6f)),
            ("boulder2", new(-23.4f, 4.3f), new(2.2f, .7f)), ("boulder0", new(5.6f, -9.7f), new(1.8f, .6f)), ("boulder0", new(12.6f, 5.6f), new(1.8f, .6f)),
            ("boulder1", new(27.2f, 5.4f), new(1.2f, .5f)), ("boulder1", new(-15.2f, -7.4f), new(1.2f, .5f)), ("boulder0", new(-28.6f, 4.9f), new(1.8f, .6f)),
            ("hibiscus0", new(-14.2f, 6.3f), new(1.4f, .45f)), ("hibiscus1", new(2.9f, 6.9f), new(1.4f, .45f)), ("hibiscus2", new(4.9f, 5.2f), new(1.4f, .45f)),
            ("hibiscus0", new(18.4f, 6), new(1.4f, .45f)), ("hibiscus1", new(-18.4f, 6.2f), new(1.4f, .45f)), ("hibiscus2", new(12.6f, 6.9f), new(1.4f, .45f)),
            ("hibiscus1", new(-10, -8.2f), new(1.4f, .45f)), ("hibiscus0", new(-19.4f, -6.2f), new(1.4f, .45f)), ("hibiscus2", new(-28, -8.2f), new(1.4f, .45f)),
            ("hibiscus0", new(-.8f, -8.4f), new(1.4f, .45f)), ("hibiscus2", new(22.4f, 5.7f), new(1.4f, .45f)), ("hibiscus0", new(30, 5.2f), new(1.4f, .45f)),
            // The guests' beach in the east.
            ("parasol2", new(37f, .8f), new(1.6f, .4f)), ("parasol0", new(40.6f, 1f), new(1.6f, .4f)), ("parasol1", new(47.4f, .8f), new(1.6f, .4f)),
            ("surfboards", new(48.6f, 5.4f), new(1.7f, .35f)), ("driftwood", new(52f, .3f), new(2.2f, .4f)), ("boulder0", new(33.4f, 5f), new(1.8f, .6f)),
            // The fishers' cove in the south.
            ("rowboat", new(-24.4f, -18.1f), new(3.2f, .9f)), ("rowboat", new(-37f, -19f), new(3.2f, .9f)), ("fishnets", new(-28.6f, -17.9f), new(2.1f, .35f)),
            ("fishrack", new(-20.4f, -13.9f), new(2.4f, .35f)), ("fishrack", new(-37f, -14.6f), new(2.4f, .35f)), ("parasol1", new(-9.4f, -16f), new(1.6f, .4f)), ("sandcastle", new(-5.6f, -15.6f), new(1.6f, .5f)),
            ("driftwood", new(-16.6f, -16.6f), new(2.2f, .4f)), ("boulder2", new(-43f, -19.8f), new(2.2f, .7f)), ("boulder0", new(-1f, -14.9f), new(1.8f, .6f)), ("boulder1", new(-32f, -18.8f), new(1.2f, .5f)),
            ("logpile", new(-49.6f, -10.4f), new(2.4f, .5f)), ("hut1", new(-37.4f, -11.4f), new(3f, 1.3f)), ("hut0", new(-50.6f, -8.2f), new(3f, 1.3f)),
        };

        private static readonly (string id, Vector2 at)[] Loose =
        {
            ("beachball", new(12.4f, .8f)), ("tidepool", new(16.3f, -.1f)), ("tidepool", new(5.4f, -7.8f)), ("shells0", new(9.4f, .2f)), ("shells1", new(20.4f, 0f)),
            ("shells0", new(5.9f, -3.9f)), ("shells1", new(24.2f, .1f)), ("shells1", new(-24.4f, -5.6f)), ("shells0", new(-16.6f, -2.8f)), ("shells0", new(27.6f, -.1f)),
            ("shells0", new(34.8f, 0f)), ("shells1", new(42f, -.1f)), ("tidepool", new(45.4f, -.1f)), ("beachball", new(38.8f, .5f)), ("shells1", new(-12.4f, -16.8f)), ("tidepool", new(-19.6f, -17.8f)),
            ("shells0", new(-26.6f, -18.7f)), ("shells1", new(-34.6f, -19f)), ("tidepool", new(-46.4f, -20.4f)), ("shells0", new(-2.6f, -15f)), ("beachball", new(-7.4f, -15.9f)),
        };

        private const int DuneGrass = 90;

        private readonly System.Random rng = new System.Random();
        private readonly List<Motion> motions = new List<Motion>();
        private Transform layer;
        private enum Kind { Wave, Gull, Fish, Crab, Boat, Floe }

        /// <summary>What stands in the same place, on the same footing, while the snow lies.</summary>
        private static readonly Dictionary<string, string> InWinter = new Dictionary<string, string>
        {
            ["parasol0"] = "campfire", ["parasol1"] = "snowman", ["parasol2"] = "campfire", ["sandcastle"] = "snowman", ["surfboards"] = "sledge",
        };

        private readonly List<GameObject> warm = new List<GameObject>(), cold = new List<GameObject>();
        private bool frozen;

        private sealed class Motion
        {
            public Kind kind;
            public SpriteRenderer body, ripple;
            public Sprite[] frames;
            public Vector2 home;
            public float age, duration, direction;
        }

        private float Range(float a, float b) => Mathf.Lerp(a, b, (float)rng.NextDouble());

        /// <summary>True on the paths, the water's edge, the shopfront and the gate, where nothing to gather may lie.</summary>
        public static bool KeepClear(Vector2 point)
        {
            if (point.x > 5.4f && point.y < 1.2f || point.x > 1f && point.y < -1.8f || point.y < -10f && point.y < LakeHillLayoutRules.CoastAt(point.x) + 1f) return true;
            if (point.x < -8.3f && point.x > -20f && Mathf.Abs(point.y - 1.7f) < 3.7f) return true;
            if (Mathf.Abs(point.x) < 2.4f && point.y > 4.6f || ZoneGate.Covers("gate_forest", LakeZoneBiomeLayoutRules.ForestExitGateLocalPosition, point)) return true;
            foreach (WorldPath path in Paths) if (path.Near(point, .35f)) return true;
            return false;
        }

        private void Awake()
        {
            layer = new GameObject("LakeShoreLife").transform;
            layer.SetParent(transform, false);
            if (!WorldArt.LayGround(transform, "Lake", LakeHillLayoutRules.ZoneCenter))
                for (int i = Paths.Length - 1; i >= 0; i--) Paths[i].Lay(layer, "SandPath" + i, "sand");
            for (int i = 0; i < Palms.Length; i++)
                Sway(WorldScenery.Plant(layer, "Palm" + i, "palm" + i % 3, Palms[i], new Vector2(.6f, .45f)), "CoconutPalm", i);
            foreach (var (id, at, foot) in Things)
            {
                if (WorldScenery.Plant(layer, id + at, id, at, foot) is not { } thing) continue;
                thing.name = id;
                if (!InWinter.TryGetValue(id, out string other)) continue;
                warm.Add(thing.gameObject);
                if (WorldScenery.Plant(layer, other + at, other, at, foot) is not { } instead) continue;
                instead.name = other;
                if (WorldArt.Frames(other).Length > 1) WorldArtLoop.Play(instead, other, 7f, at.x);
                cold.Add(instead.gameObject);
            }
            foreach (var (id, at) in Loose)
                if (WorldArt.Place(layer, id + at, id, at, WorldArt.Flat) is { } flat && id is "beachball" or "tidepool") warm.Add(flat.gameObject);

            // The grove goes on past the edge of the map, where nobody walks, and grass softens the dunes.
            var still = new System.Random(20261223);
            float Next(float a, float b) => Mathf.Lerp(a, b, (float)still.NextDouble());
            Rect area = LakeHillLayoutRules.Area;
            for (float y = area.yMin + 13f; y < area.yMax + 4f; y += 2.9f)
                for (int k = 0; k < 4; k++)
                {
                    Grow($"West{k}_{y}", still, new Vector2(area.xMin - 1.2f - k * 3f + Next(-.6f, .6f), y + Next(-.7f, .7f)), k);
                    if (y > 5f) Grow($"East{k}_{y}", still, new Vector2(area.xMax + 1.2f + k * 3f + Next(-.6f, .6f), y + Next(-.7f, .7f)), k + 1);
                }
            for (int row = 0; row < 2; row++)
                for (float x = area.xMin - 1f + row * 1.6f; x < area.xMax; x += 3.3f)
                    Grow($"North{row}_{x}", still, new Vector2(x + Next(-.8f, .8f), area.yMax + 1f + row * 2.6f + Next(-.3f, .5f)), (int)x + row);
            for (int i = 0; i < DuneGrass; i++)
            {
                var spot = i % 4 == 0 ? new Vector2(Next(-50f, 0f), Next(-17.6f, -13.4f)) : new Vector2(Next(-34f, 52f), i % 3 == 0 ? Next(-9.2f, 5f) : Next(4.8f, 7.6f));
                if (!KeepClear(spot)) WorldArt.Place(layer, "DuneGrass" + i, "dunegrass" + i % 3, spot);
            }
            BuildSea();
            LakeHill.Dress(layer, Footings());
            FantasyMerchant.Farm.SceneryGather.Tend(layer, LakeHillLayoutRules.Area);
            gameObject.AddComponent<LakeSeals>().Settle(layer);
        }

        private static IEnumerable<(Vector2 At, Vector2 Foot)> Footings()
        {
            foreach (Vector2 palm in Palms) yield return (palm, new Vector2(.6f, .45f));
            foreach (var (_, at, foot) in Things) yield return (at, foot);
        }

        /// <summary>True when nothing stands on the straight way between two points of the beach.</summary>
        internal static bool OpenSand(Vector2 a, Vector2 b, float room)
        {
            foreach (Vector2 palm in Palms) if (Near(palm, a, b) < room) return false;
            foreach (var (_, at, foot) in Things) if (Near(at, a, b) < room + foot.x * .4f) return false;
            return true;
        }

        private static float Near(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 way = b - a;
            float t = way.sqrMagnitude < 1e-6f ? 0f : Mathf.Clamp01(Vector2.Dot(p - a, way) / way.sqrMagnitude);
            return Vector2.Distance(p, a + way * t);
        }

        private void Sway(SpriteRenderer palm, string objectName, int offset)
        {
            if (!palm) return;
            palm.name = objectName;
            WorldArtLoop.Play(palm, "palm" + palm.sprite.name[4], 2.2f, offset * 1.37f);
        }

        // The grove out of reach: palms old and young, with flowering bushes and boulders between them.
        private void Grow(string objectName, System.Random still, Vector2 at, int offset)
        {
            int kind = still.Next(20);
            if (kind < 16) Sway(WorldArt.Place(layer, objectName, "palm" + (kind < 11 ? kind % 3 : 3), at), "FarPalm", offset);
            else WorldArt.Place(layer, objectName, kind < 19 ? "hibiscus" + kind % 3 : "boulder" + offset * offset % 3, at);
        }

        /// <summary>Puts out what belongs to the season: parasols and crabs, or snowmen, camp fires and floes on the water.</summary>
        public void Dress(bool winter)
        {
            frozen = winter;
            foreach (GameObject thing in warm) thing.SetActive(!winter);
            foreach (GameObject thing in cold) thing.SetActive(winter);
        }

        private void BuildSea()
        {
            WorldArtLoop.Play(WorldArt.Place(layer, "Lighthouse", "lighthouse", new Vector2(28.4f, -13.1f)), "lighthouse", 1.2f);   // clear of the boat that lies at the pier
            WorldArt.Place(layer, "Islet", "islet", new Vector2(24.2f, -13.4f), WorldArt.Path + 1);
            Sway(WorldArt.Place(layer, "IsletPalm", "palm2", new Vector2(23.8f, -13.1f)), "FarPalm", 3);
            WorldArt.Place(layer, "FarIslet", "islet", new Vector2(44.6f, -15.6f), WorldArt.Path + 1);
            Sway(WorldArt.Place(layer, "FarIsletPalm", "palm0", new Vector2(44.2f, -15.3f)), "FarPalm", 6);
            foreach (Vector2 p in new Vector2[] { new(21.4f, -8.9f), new(14.2f, -9.6f), new(26.6f, -4.2f), new(40.6f, -8.4f), new(51f, -5.6f), new(36f, -20f), new(-15f, -22.4f), new(-30.6f, -23.8f), new(3.4f, -19.6f), new(12f, -20.8f) })
                WorldArtLoop.Play(WorldArt.Place(layer, "SeaRock" + p, "searock", p, WorldArt.Flat), "searock", 2f, p.x);
            WorldArtLoop.Play(WorldArt.Place(layer, "Buoy0", "buoy", new Vector2(23.4f, -7.4f)), "buoy", 1.6f);
            WorldArtLoop.Play(WorldArt.Place(layer, "Buoy1", "buoy", new Vector2(11.6f, -8.4f)), "buoy", 1.6f, .8f);
            Vector2[] corals = { new(9.6f, -2.6f), new(13, -2.2f), new(15.2f, -2.4f), new(23.2f, -2.3f), new(28, -2.4f), new(8.8f, -7.6f), new(8.6f, -9.4f), new(35.4f, -2.5f), new(42.6f, -2.3f), new(49f, -2.6f), new(-11f, -20f), new(-26f, -21.8f) };
            for (int i = 0; i < corals.Length; i++)
            {
                if (WorldArt.Place(layer, "Coral" + i, "coral" + i % 3, corals[i], WorldArt.Path + 1) is not { } coral) continue;
                coral.color = new Color(.85f, 1f, 1f, .62f);
                warm.Add(coral.gameObject);
            }
            if (!WorldSea.Lay(transform, "Lake", LakeHillLayoutRules.ZoneCenter)) BuildStillSea();
            foreach (var (at, slow) in new[] { (new Vector2(13.6f, -8.2f), 9f), (new Vector2(24.6f, -6.6f), 11f), (new Vector2(29.6f, -5.2f), 8f), (new Vector2(17.4f, -11.6f), 10f), (new Vector2(38f, -6.4f), 9f), (new Vector2(46f, -9f), 11f), (new Vector2(-6f, -21f), 10f), (new Vector2(-22f, -22.6f), 8f) })
                if (Add(Kind.Floe, "floe", at, slow, Range(0, slow)).body is { } floe) cold.Add(floe.gameObject);
            if (WorldArt.Place(layer, "FloeSeal", "seal", new Vector2(24.6f, -6.5f)) is { } dozing)
            {
                WorldArtLoop.Play(dozing, "seal", .4f).Span(0, 2, .4f);
                cold.Add(dozing.gameObject);
            }
            if (WorldArt.Place(layer, "IceHole", "icehole", new Vector2(11.6f, -2.1f), WorldArt.Path + 1) is { } hole) cold.Add(hole.gameObject);
            for (int i = 0; i < 5; i++) Add(Kind.Gull, "gull", new Vector2(0, i % 2 == 0 ? 5.5f : -3.5f), Range(20, 34), i * 3.7f);
            foreach (Vector2 p in new Vector2[] { new(9.7f, -4.25f), new(18.3f, -6.5f) })
                WorldArtLoop.Play(WorldArt.Place(layer, "PierGull" + p, "gullstand", p), "gullstand", 1.4f, p.x);
            foreach (Vector2 p in new Vector2[] { new(11.8f, .1f), new(23.4f, .9f), new(3.2f, -8.9f), new(-14f, -3.2f), new(35.6f, .2f), new(45.6f, 1.4f), new(-15.4f, -17.4f), new(-40f, -18.4f) })
                if (Add(Kind.Crab, "crab", p, Range(5, 8), Range(0, 4)).body is { } crab) warm.Add(crab.gameObject);
            Add(Kind.Boat, "sailboat", new Vector2(22, -11.2f), 90, Range(20, 60));
            Add(Kind.Boat, "sailboat", new Vector2(40, -19.4f), 120, Range(20, 90));
            int index = 0;
            foreach (var p in new Vector2[] { new(11, -3.1f), new(23.6f, -3.4f), new(26.4f, -6), new(13, -8.8f), new(18, -10), new(27.6f, -11), new(38.4f, -4), new(48, -7.4f), new(-4f, -20.6f), new(-19f, -22.4f) })
            {
                var jump = Add(Kind.Fish, "leapfish", p, 1.05f, -1 - index++ * 1.9f);
                jump.ripple = WorldArt.Place(layer, "Splash" + index, "splash", p, WorldArt.Flat);
                if (!jump.ripple) continue;
                jump.ripple.name = "Splash";
                jump.ripple.enabled = false;
            }
            Dress(false);
        }

        // Without the moving water: foam washes up the north and west shores a stretch at a time, and rollers cross the painted sea.
        private void BuildStillSea()
        {
            for (int i = 0; i < 9; i++) Surf(new Vector2(10.4f + i * 3.1f, -1f), i, 0f);
            for (int i = 0; i < 3; i++) Surf(new Vector2(7.1f, -4.3f - i * 3f), i + 4, 90f);
            for (int row = 0; row < 4; row++)
                for (int col = 0; col < 7; col++)
                    Add(Kind.Wave, "roller", new Vector2(10.5f + col * 3.4f + row % 2 * 1.5f, -4.2f - row * 2.6f), Range(3.4f, 6), Range(0, 3f));
        }

        private void Surf(Vector2 at, int i, float turn)
        {
            SpriteRenderer foam = WorldArt.Place(layer, "Surf" + at, "surf", at, WorldArt.Path + 1);
            if (!foam) return;
            foam.transform.rotation = Quaternion.Euler(0, 0, turn);
            WorldArtLoop.Play(foam, "surf", 1.7f, i * 1.7f);
        }

        private Motion Add(Kind kind, string id, Vector2 p, float duration, float age)
        {
            int order = kind == Kind.Gull ? WorldArt.Standing + 20 : kind is Kind.Wave or Kind.Floe ? WorldArt.Path + 1 : WorldArt.Standing;
            var m = new Motion { kind = kind, body = WorldArt.Place(layer, kind.ToString() + motions.Count, id, p, order), frames = WorldArt.Frames(id),
                home = p, age = age, duration = duration, direction = rng.Next(2) == 0 ? -1 : 1 };
            if (!m.body) return m;
            m.body.name = kind.ToString();
            m.body.enabled = age >= 0;
            motions.Add(m);
            return m;
        }

        private void Update()
        {
            if (WorldWeather.Winter > .5f != frozen) Dress(!frozen);
            foreach (var m in motions)
            {
                m.age += Time.deltaTime;
                float t = Mathf.Repeat(m.age / m.duration, 1);
                Transform tr = m.body.transform;
                switch (m.kind)
                {
                    case Kind.Wave:
                        tr.localPosition = m.home + new Vector2(.3f * Mathf.Sin(2 * Mathf.PI * t), 1.2f * t);
                        m.body.sprite = m.frames[Mathf.Min(m.frames.Length - 1, (int)(t * m.frames.Length))];
                        break;
                    case Kind.Gull:
                        tr.localPosition = m.home + new Vector2(m.direction * (t - .5f) * 70, 1.1f * Mathf.Sin(9 * t));
                        m.body.flipX = m.direction < 0;
                        // A few beats of the wings, then a glide.
                        m.body.sprite = m.frames[Mathf.Repeat(m.age, 5f) < 2f ? (int)(m.age * 8) % m.frames.Length : 1];
                        break;
                    case Kind.Crab:
                        // Sideways, stop, and back again.
                        tr.localPosition = m.home + new Vector2(m.direction * Mathf.Clamp(Mathf.PingPong(t * 6, 3) - 1, 0, 1) * 1.3f, 0);
                        m.body.sprite = m.frames[(int)(m.age * 5) % m.frames.Length];
                        break;
                    case Kind.Floe:
                        tr.localPosition = m.home + new Vector2(.25f * Mathf.Sin(2 * Mathf.PI * t), 0f);
                        m.body.sprite = m.frames[(int)(m.age * .8f) % m.frames.Length];
                        break;
                    case Kind.Boat:
                        tr.localPosition = m.home + Vector2.right * (m.direction * (t - .5f) * 60);
                        m.body.flipX = m.direction < 0;
                        m.body.enabled = tr.localPosition.x > 12f;
                        m.body.sprite = m.frames[(int)(m.age * 1.5f) % m.frames.Length];
                        break;
                    default:
                        Leap(m, tr, t);
                        break;
                }
            }
        }

        private void Leap(Motion m, Transform tr, float t)
        {
            m.body.enabled = m.age >= 0 && m.age < m.duration;
            if (m.body.enabled)
            {
                tr.localPosition = m.home + new Vector2(m.direction * (t - .5f) * 2.2f, 4.4f * t * (1 - t));
                m.body.flipX = m.direction < 0;
                tr.localRotation = Quaternion.Euler(0, 0, m.direction * (55 - 110 * t));
            }
            float after = m.age - m.duration;
            if (m.ripple)
            {
                Sprite[] rings = WorldArt.Frames("splash");
                m.ripple.enabled = after >= 0 && after < .6f;
                if (m.ripple.enabled)
                {
                    m.ripple.transform.localPosition = m.home + Vector2.right * (1.1f * m.direction);
                    m.ripple.sprite = rings[Mathf.Min(rings.Length - 1, (int)(after / .15f))];
                }
            }
            if (after < .6f) return;
            m.age = -Range(7, 15);
            m.direction = -m.direction;
        }

        private void OnDestroy()
        {
            if (layer) Destroy(layer.gameObject);
        }
    }
}
