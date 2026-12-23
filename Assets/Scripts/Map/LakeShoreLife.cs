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
        /// <summary>From the forest gate to the shop, the pier and along the sand on both sides.</summary>
        public static readonly WorldPath[] Paths =
        {
            new(true, new(0f, 15f), new(.2f, 10f), new(0f, 6.6f), new(.5f, 3.6f), new(-.4f, 1.2f), new(1.6f, -1.6f), new(4f, -4.2f), new(5.6f, -5f)),
            new(false, new(-.4f, 1.2f), new(-4f, -.6f), new(-8.6f, -1.9f), new(-13.5f, -1.9f), new(-19f, -1.9f), new(-23.5f, .4f), new(-28f, 2.6f), new(-34f, 2.2f), new(-42f, 3f)),
            new(false, new(.5f, 3.6f), new(5f, 3.2f), new(10f, 3.8f), new(16f, 3.1f), new(22f, 3.8f), new(28f, 3.1f), new(36f, 3.6f), new(50f, 3.2f)),
            new(false, new(2.4f, -2.6f), new(-1.4f, -5.2f), new(-6.5f, -6.3f), new(-12.5f, -5.6f), new(-17.4f, -4.4f), new(-19f, -1.9f)),
        };

        private static readonly Vector2[] Palms =
        {
            new(-31, 6.6f), new(-27.4f, 7.6f), new(-23.6f, 6.5f), new(-20.2f, 7.9f), new(-16.2f, 7.4f), new(-12, 8.2f), new(-8, 7.1f), new(-4.3f, 8.2f),
            new(4.2f, 8), new(8, 6.9f), new(12.2f, 8.1f), new(16.4f, 6.9f), new(20.4f, 8), new(24.6f, 6.8f), new(28.6f, 8), new(31.6f, 6.6f),
            new(-31.4f, -1.6f), new(-30.2f, -6.8f), new(-26.6f, -3.6f), new(-25.4f, -8.9f), new(-21.2f, -7.4f), new(-17, -9.4f), new(-12.4f, -8.9f), new(-7.8f, -9.6f),
            new(-3.2f, -8.9f), new(1.2f, -9.5f), new(-23.2f, -2.4f), new(-6.2f, 3.6f), new(14.2f, .7f), new(25.4f, .8f), new(4.6f, -8.6f),
        };

        private static readonly (string id, Vector2 at, Vector2 foot)[] Things =
        {
            ("parasol0", new(10.2f, 1.1f), new(1.6f, .4f)), ("parasol1", new(18.6f, .9f), new(1.6f, .4f)), ("parasol2", new(-25.6f, -5.6f), new(1.6f, .4f)),
            ("sandcastle", new(21.8f, .5f), new(1.6f, .5f)), ("rowboat", new(3.2f, -6.9f), new(3.2f, .9f)), ("fishnets", new(-20.9f, .9f), new(2.1f, .35f)),
            ("surfboards", new(7.4f, 1.3f), new(1.7f, .35f)), ("driftwood", new(-9.4f, -3.6f), new(2.2f, .4f)), ("driftwood", new(29.4f, .6f), new(2.2f, .4f)),
            ("boulder2", new(8.3f, -.35f), new(2.2f, .7f)), ("boulder1", new(6.1f, -2.7f), new(1.2f, .5f)), ("boulder0", new(-29.4f, -3.9f), new(1.8f, .6f)),
            ("boulder2", new(-23.4f, 4.3f), new(2.2f, .7f)), ("boulder0", new(5.6f, -9.7f), new(1.8f, .6f)), ("boulder0", new(12.6f, 5.6f), new(1.8f, .6f)),
            ("boulder1", new(27.2f, 5.4f), new(1.2f, .5f)), ("boulder1", new(-15.2f, -7.4f), new(1.2f, .5f)), ("boulder0", new(-28.6f, 4.9f), new(1.8f, .6f)),
            ("hibiscus0", new(-2.7f, 6.9f), new(1.4f, .45f)), ("hibiscus1", new(2.9f, 6.9f), new(1.4f, .45f)), ("hibiscus2", new(-10, 5.7f), new(1.4f, .45f)),
            ("hibiscus0", new(18.4f, 6), new(1.4f, .45f)), ("hibiscus1", new(-18.4f, 6.2f), new(1.4f, .45f)), ("hibiscus2", new(10, 5.6f), new(1.4f, .45f)),
            ("hibiscus1", new(-10, -8.2f), new(1.4f, .45f)), ("hibiscus0", new(-19.4f, -6.2f), new(1.4f, .45f)), ("hibiscus2", new(-28, -8.2f), new(1.4f, .45f)),
            ("hibiscus0", new(-.8f, -8.4f), new(1.4f, .45f)), ("hibiscus2", new(22.4f, 5.7f), new(1.4f, .45f)), ("hibiscus0", new(30, 5.2f), new(1.4f, .45f)),
        };

        private static readonly (string id, Vector2 at)[] Loose =
        {
            ("beachball", new(12.4f, .8f)), ("tidepool", new(16.3f, -.1f)), ("tidepool", new(5.4f, -7.8f)), ("shells0", new(9.4f, .2f)), ("shells1", new(20.4f, 0f)),
            ("shells0", new(5.9f, -3.9f)), ("shells1", new(24.2f, .1f)), ("shells1", new(-24.4f, -5.6f)), ("shells0", new(-16.6f, -2.8f)), ("shells0", new(27.6f, -.1f)),
        };

        private const int DuneGrass = 46;

        private readonly System.Random rng = new System.Random();
        private readonly List<Motion> motions = new List<Motion>();
        private Transform layer;
        private enum Kind { Wave, Gull, Fish, Crab, Boat }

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
            if (point.x > 5.4f && point.y < 1.2f || point.x > 1f && point.y < -1.8f) return true;
            if (point.x < -8.3f && point.x > -20f && Mathf.Abs(point.y - 1.7f) < 3.7f) return true;
            if (Mathf.Abs(point.x) < 2.4f && point.y > 4.6f) return true;
            foreach (WorldPath path in Paths) if (path.Near(point, .35f)) return true;
            return false;
        }

        private void Awake()
        {
            layer = new GameObject("LakeShoreLife").transform;
            layer.SetParent(transform, false);
            if (!WorldArt.LayGround(transform, "Lake"))
                for (int i = Paths.Length - 1; i >= 0; i--) Paths[i].Lay(layer, "SandPath" + i, "sand");
            for (int i = 0; i < Palms.Length; i++)
                Sway(WorldScenery.Plant(layer, "Palm" + i, "palm" + i % 3, Palms[i], new Vector2(.6f, .45f)), "CoconutPalm", i);
            foreach (var (id, at, foot) in Things)
                if (WorldScenery.Plant(layer, id + at, id, at, foot) is { } thing) thing.name = id;
            foreach (var (id, at) in Loose) WorldArt.Place(layer, id + at, id, at, WorldArt.Flat);

            // The grove goes on past the edge of the map, where nobody walks, and grass softens the dunes.
            var still = new System.Random(20261223);
            float Next(float a, float b) => Mathf.Lerp(a, b, (float)still.NextDouble());
            for (int row = 0; row < 3; row++)
                for (float x = -48f + row * 1.4f; x < 50f; x += 4.1f)
                {
                    if (Mathf.Abs(x) < 2.6f) continue;
                    Sway(WorldArt.Place(layer, $"Far{row}_{x}", "palm" + still.Next(3), new Vector2(x + Next(-.8f, .8f), 10.6f + row * 3.1f + Next(-.6f, .6f))), "FarPalm", row + (int)x);
                }
            for (float x = -47f; x < 3f; x += 4.3f)
                Sway(WorldArt.Place(layer, "Low_" + x, "palm" + still.Next(3), new Vector2(x + Next(-.8f, .8f), -12.3f + Next(-.5f, .5f))), "FarPalm", (int)x);
            for (float y = -8f; y < 10f; y += 3.2f)
                for (int k = 0; k < 3; k++)
                    if (Mathf.Abs(y - 2.8f) > 1.6f) Sway(WorldArt.Place(layer, $"West{k}_{y}", "palm" + still.Next(3), new Vector2(-36.4f - k * 4 + Next(-.8f, .8f), y + Next(-.6f, .6f))), "FarPalm", k);
            for (int i = 0; i < DuneGrass; i++)
            {
                var spot = new Vector2(Next(-33f, 33f), i % 3 == 0 ? Next(-9.2f, 5f) : Next(4.8f, 7.6f));
                if (!KeepClear(spot)) WorldArt.Place(layer, "DuneGrass" + i, "dunegrass" + i % 3, spot);
            }
            BuildSea();
            gameObject.AddComponent<LakeSeals>().Settle(layer);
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
            WorldArtLoop.Play(palm, "palm" + palm.sprite.name[4], .8f, offset * .37f);
        }

        private void BuildSea()
        {
            WorldArtLoop.Play(WorldArt.Place(layer, "Lighthouse", "lighthouse", new Vector2(29f, -8.8f)), "lighthouse", 1.2f);
            WorldArt.Place(layer, "Islet", "islet", new Vector2(24.2f, -13.4f), WorldArt.Path);
            Sway(WorldArt.Place(layer, "IsletPalm", "palm2", new Vector2(23.8f, -13.1f)), "FarPalm", 3);
            foreach (Vector2 p in new Vector2[] { new(21.4f, -8.9f), new(14.2f, -9.6f), new(26.6f, -4.2f) })
                WorldArtLoop.Play(WorldArt.Place(layer, "SeaRock" + p, "searock", p, WorldArt.Flat), "searock", 2f, p.x);
            WorldArtLoop.Play(WorldArt.Place(layer, "Buoy0", "buoy", new Vector2(20.6f, -4.7f)), "buoy", 1.6f);
            WorldArtLoop.Play(WorldArt.Place(layer, "Buoy1", "buoy", new Vector2(11.6f, -8.4f)), "buoy", 1.6f, .8f);
            Vector2[] corals = { new(9.6f, -2.6f), new(13, -2.2f), new(17.4f, -2.5f), new(23.2f, -2.3f), new(28, -2.4f), new(8.8f, -7.6f), new(8.6f, -9.4f) };
            for (int i = 0; i < corals.Length; i++) WorldArt.Place(layer, "Coral" + i, "coral" + i % 3, corals[i], WorldArt.Path);

            // Foam washes up the north and west shores, a stretch at a time.
            for (int i = 0; i < 9; i++) Surf(new Vector2(10.4f + i * 3.1f, -1f), i, 0f);
            for (int i = 0; i < 3; i++) Surf(new Vector2(7.1f, -4.3f - i * 3f), i + 4, 90f);
            for (int row = 0; row < 4; row++)
                for (int col = 0; col < 7; col++)
                    Add(Kind.Wave, "roller", new Vector2(10.5f + col * 3.4f + row % 2 * 1.5f, -4.2f - row * 2.6f), Range(3.4f, 6), Range(0, 3f));
            for (int i = 0; i < 5; i++) Add(Kind.Gull, "gull", new Vector2(0, i % 2 == 0 ? 5.5f : -3.5f), Range(20, 34), i * 3.7f);
            foreach (Vector2 p in new Vector2[] { new(9.6f, -4.3f), new(15.6f, -5.1f) })
                WorldArtLoop.Play(WorldArt.Place(layer, "PierGull" + p, "gullstand", p), "gullstand", 1.4f, p.x);
            foreach (Vector2 p in new Vector2[] { new(11.8f, .1f), new(23.4f, .9f), new(5.2f, -6.1f), new(-14f, -3.2f) }) Add(Kind.Crab, "crab", p, Range(5, 8), Range(0, 4));
            Add(Kind.Boat, "sailboat", new Vector2(22, -11.2f), 90, Range(20, 60));
            int index = 0;
            foreach (var p in new Vector2[] { new(11, -3.4f), new(17, -3.6f), new(24, -5), new(13, -8.8f), new(18, -10), new(25.6f, -8) })
            {
                var jump = Add(Kind.Fish, "leapfish", p, 1.05f, -1 - index++ * 1.9f);
                jump.ripple = WorldArt.Place(layer, "Splash" + index, "splash", p, WorldArt.Flat);
                if (!jump.ripple) continue;
                jump.ripple.name = "Splash";
                jump.ripple.enabled = false;
            }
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
            int order = kind == Kind.Gull ? WorldArt.Standing + 20 : kind == Kind.Wave ? WorldArt.Path : WorldArt.Standing;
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
