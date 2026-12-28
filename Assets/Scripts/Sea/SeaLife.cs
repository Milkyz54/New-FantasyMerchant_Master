using System.Collections.Generic;
using FantasyMerchant.Environment;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Sea
{
    /// <summary>
    /// What moves on the sea besides the boat: gulls over the islands and behind the sails, the wake, the lighthouse's lamp, the smoke of the
    /// teapot, petals on the water, and something large under the Whale Road.
    /// </summary>
    public sealed class SeaLife : MonoBehaviour
    {
        private const int Sky = 40, OnWater = 3, Lamp = WorldGlow.Order + 2;
        private const float TrailStep = .55f, TrailSeconds = 5f;
        private const float RingSeconds = 6.4f, WhaleSpeed = 3.4f, WhaleRest = 24f;
        private static readonly Vector2 LampAt = new(-7.8f, -5.6f), SpoutAt = new(0f, 2.4f), Road = new(30f, 9f);

        private sealed class Gull
        {
            public SpriteRenderer body;
            public SeaIsle isle;
            public bool follows;
            public float phase, speed, wide, high, up;
        }

        private readonly List<Gull> gulls = new();
        private readonly Queue<(SpriteRenderer foam, float born)> trail = new();
        private readonly Stack<SpriteRenderer> spare = new();
        private readonly List<SpriteRenderer> rings = new();
        private readonly List<(Transform raft, Vector2 at)> petals = new();
        private SpriteRenderer whale;
        private float nextWhale, whaleWay;
        private Transform sea;
        private Vector2 lastFoam;
        private SpriteRenderer beacon;
        private Texture2D glow;

        public int Gulls => gulls.Count;
        public int Foam => trail.Count;
        public int Rings => rings.Count;
        public int Petals => petals.Count;
        /// <summary>Something large is under the water near the boat.</summary>
        public bool WhalePasses => whale && whale.enabled;

        public static SeaLife Build(Transform parent, Transform sea, bool noNameThere)
        {
            var life = new GameObject("SeaLife").AddComponent<SeaLife>();
            life.transform.SetParent(parent, false);
            life.sea = sea;
            foreach (var isle in SeaMap.Isles)
            {
                if (isle.IsCoast || isle.Id == SeaMap.NoName && !noNameThere) continue;
                for (int i = 0; i < 2; i++) life.Fly(isle, false, life.gulls.Count);
            }
            for (int i = 0; i < 3; i++) life.Fly(default, true, life.gulls.Count);
            life.Light();
            life.Strew();
            return life;
        }

        private void Fly(SeaIsle isle, bool follows, int n)
        {
            var body = SeaArt.Put(follows ? transform : sea, "Gull" + n, WorldArt.Get("gull-0"), Vector2.zero, Sky);
            gulls.Add(new Gull
            {
                body = body, isle = isle, follows = follows, phase = n * 2.399f, speed = .34f + .07f * (n % 4),
                wide = follows ? 8.5f + n % 3 * 1.6f : isle.Half.x * (.7f + .25f * (n % 3)), high = follows ? 2.6f : isle.Half.y * .55f, up = follows ? 7f : 6.5f + n % 3,
            });
        }

        public void Step(Vector2 boat, Vector2 way, SkyKind sky, float hour, Rect view)
        {
            bool fair = SeaRules.Waves(sky) < 4 && hour is >= 5.5f and < 20.5f;
            var wings = WorldArt.Frames("gull");
            foreach (var one in gulls)
            {
                one.body.enabled = fair && wings.Length > 0;
                if (!one.body.enabled) continue;
                float t = Time.time * one.speed + one.phase, before = one.body.transform.localPosition.x;
                var middle = one.follows ? Vector2.zero : one.isle.Middle;
                var at = middle + new Vector2(Mathf.Cos(t) * one.wide, one.up + Mathf.Sin(t) * one.high + Mathf.Sin(t * 2.7f) * .5f);
                one.body.transform.localPosition = at;
                if (Mathf.Abs(at.x - before) > .0005f) one.body.flipX = at.x < before;
                // A few beats, then a glide.
                bool beats = Mathf.Repeat(Time.time * .4f + one.phase, 1f) < .45f;
                one.body.sprite = wings[beats ? (int)(Time.time * 7f + one.phase) % wings.Length : 0];
            }
            Trail(boat, way);
            Shine(boat, sky, hour, view);
            Drift(boat);
            Deep(boat);
        }

        /// <summary>Warm steam over the crater of Teapot Isle, and rings of smoke that rise out of it one after the other.</summary>
        public void Smoke(Transform teapot)
        {
            if (!teapot) return;
            for (int i = 0; i < 3; i++)
            {
                var steam = SeaArt.Put(teapot, "Steam", WorldArt.Get("steam-0"), SpoutAt + new Vector2((i - 1) * .9f, i % 2 * -.35f), WorldArt.Standing);
                steam.color = new Color(1f, 1f, 1f, .7f);
                WorldArtLoop.Play(steam, "steam", 4f, i * 1.7f);
            }
            for (int i = 0; i < 3; i++) rings.Add(SeaArt.Put(teapot, "SmokeRing", SeaArt.Get("lb_ring-0"), SpoutAt, Sky - 1));
        }

        // Petals of the trees that flower all year, on the water round Blossom Isle.
        private void Strew()
        {
            foreach (var isle in SeaMap.Isles)
                for (int i = 0; isle.Id == SeaMap.Blossom && i < 22; i++)
                {
                    float a = i * 2.399f, off = 1.4f + i * 1.7f % 5.2f;
                    var at = isle.Middle + new Vector2(Mathf.Cos(a) * (isle.Half.x + off), Mathf.Sin(a) * (isle.Half.y + off * .8f));
                    petals.Add((SeaArt.Put(sea, "PetalRaft", SeaArt.Get("lb_petals" + i % 3), at, OnWater).transform, at));
                }
        }

        private void Drift(Vector2 boat)
        {
            for (int i = 0; i < rings.Count; i++)
            {
                float t = Mathf.Repeat(Time.time / RingSeconds + i / (float)rings.Count, 1f);
                rings[i].sprite = SeaArt.Get("lb_ring-" + Mathf.Min(3, (int)(t * t * 4.4f)));
                rings[i].transform.localPosition = SpoutAt + new Vector2(.35f * Mathf.Sin(t * 5f + i), .5f + 6.2f * t);
                rings[i].transform.localScale = Vector3.one * (.55f + .75f * t);
            }
            if (petals.Count == 0 || Vector2.Distance(petals[0].at, boat) > 60f) return;
            for (int i = 0; i < petals.Count; i++)
                petals[i].raft.localPosition = petals[i].at + new Vector2(.5f * Mathf.Sin(Time.time * .23f + i), .18f * Mathf.Sin(Time.time * .9f + i * 1.3f));
        }

        // Out on the Whale Road a great shadow comes along now and then, swims under the boat and away again. Nobody aboard mentions it.
        private void Deep(Vector2 boat)
        {
            if (!whale)
            {
                whale = SeaArt.Put(sea, "WhaleShadow", SeaArt.Get("lb_whale-0"), Vector2.zero, WorldArt.Path + 1);    // over the water; it never comes near land
                whale.enabled = false;
            }
            var off = boat - SeaMap.WhaleRoad;
            bool road = Mathf.Abs(off.x) <= Road.x && Mathf.Abs(off.y) <= Road.y;
            if (!whale.enabled)
            {
                if (Time.time < nextWhale || !road) return;
                whaleWay = off.x > 0f ? 1f : -1f;
                whale.transform.localPosition = boat + new Vector2(-whaleWay * 32f, -6f);
                whale.flipX = whaleWay < 0f;
                whale.enabled = true;
            }
            Vector2 at = whale.transform.localPosition;
            bool before = road && (boat.x - at.x) * whaleWay > 0f;      // it keeps to its road and does not come along to the islands
            at += new Vector2(whaleWay * WhaleSpeed, before ? Mathf.Clamp(boat.y - 3.7f - at.y, -.8f, .8f) : -.35f) * Time.deltaTime;
            whale.transform.localPosition = at;
            whale.sprite = SeaArt.Get("lb_whale-" + (int)(Time.time * 1.6f) % 4);
            if (before || Vector2.Distance(boat, at) < 36f) return;
            whale.enabled = false;
            nextWhale = Time.time + WhaleRest;
        }

        private void Trail(Vector2 boat, Vector2 way)
        {
            while (trail.Count > 0 && Time.time - trail.Peek().born > TrailSeconds)
            {
                var old = trail.Dequeue().foam;
                old.enabled = false;
                spare.Push(old);
            }
            foreach (var (foam, born) in trail)
            {
                float t = (Time.time - born) / TrailSeconds;
                foam.color = new Color(1f, 1f, 1f, Mathf.Floor((1f - t) * 5f) / 5f * .8f);
                foam.transform.localScale = new Vector3(1f + t * 1.4f, 1f, 1f);
            }
            if (way.sqrMagnitude < 1f || Vector2.Distance(boat, lastFoam) < TrailStep) return;
            lastFoam = boat;
            var mark = spare.Count > 0 ? spare.Pop() : SeaArt.Put(sea, "Wake", WorldArt.Get("lb_trail"), Vector2.zero, OnWater);
            mark.enabled = true;
            Vector2 behind = -way.normalized;
            float side = trail.Count % 2 == 0 ? .5f : -.5f;
            mark.transform.localPosition = boat + new Vector2(behind.x * 5.6f, -1.1f + behind.y * 1.2f) + new Vector2(-behind.y, behind.x) * side;
            trail.Enqueue((mark, Time.time));
        }

        private void Light()
        {
            if (!WorldGlow.Shining) return;
            const int N = 64;
            glow = new Texture2D(N, N, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, name = "SeaBeacon" };
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    // Soft to the edge, like every other lamp in the game.
                    float near = Mathf.Clamp01(1f - new Vector2(x - (N - 1) * .5f, y - (N - 1) * .5f).magnitude / (N * .5f - 1f)), light = near * near * (3f - 2f * near) * near;
                    glow.SetPixel(x, y, new Color(light, light, light, light));
                }
            glow.Apply();
            var sprite = Sprite.Create(glow, new Rect(0, 0, N, N), Vector2.one * .5f, N);
            beacon = SeaArt.Put(transform, "Beacon", sprite, Vector2.zero, Lamp);
            beacon.sharedMaterial = WorldGlow.Shining;
        }

        // The lamp goes round once in five seconds. In fog and after dark it is seen from everywhere, as a glow at the edge of the picture.
        private void Shine(Vector2 boat, SkyKind sky, float hour, Rect view)
        {
            if (!beacon) return;
            float need = SeaRules.Foggy(sky) ? 1f : WorldMood.Darkness > .3f ? .6f * WorldMood.Darkness : 0f;
            float turn = Mathf.Pow(Mathf.Max(0f, Mathf.Cos(Time.time * Mathf.PI * 2f / 5f)), 6f);
            beacon.enabled = need > 0f;
            if (!beacon.enabled) return;
            var lamp = SeaMap.Isles[0].Middle + LampAt + Vector2.up * 7.2f - boat;
            var seen = new Vector2(Mathf.Clamp(lamp.x, view.xMin, view.xMax), Mathf.Clamp(lamp.y, view.yMin, view.yMax));
            float far = Mathf.Clamp01(Vector2.Distance(lamp, seen) / 90f);
            beacon.transform.position = seen;
            beacon.transform.localScale = Vector3.one * Mathf.Lerp(13f, 7f, far);
            beacon.color = new Color(1f, .86f, .55f) * (need * Mathf.Lerp(.95f, .5f, far) * (.12f + .88f * turn));
        }

        private void OnDestroy()
        {
            if (glow) Destroy(glow);
        }
    }
}
