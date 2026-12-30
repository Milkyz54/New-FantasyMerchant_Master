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

        private sealed class Leaper
        {
            public SpriteRenderer body;
            public Vector2 from;
            public float since = -1f, rest, beside;
            public int way;
        }

        private readonly List<Gull> gulls = new();
        private readonly List<Leaper> pod = new();
        private readonly List<(SpriteRenderer art, float since)> crowns = new();
        private readonly List<(SpriteRenderer art, Vector2 going)> shoals = new();
        private float nextPod, podUntil;
        private readonly Queue<(SpriteRenderer foam, float born)> trail = new();
        private readonly Stack<SpriteRenderer> spare = new();
        private readonly List<SpriteRenderer> rings = new();
        private readonly List<(Transform raft, Vector2 at)> petals = new();
        private SpriteRenderer whale;
        private float nextWhale, whaleWay, whaleSince;
        private SpriteRenderer tail, ear;
        private float tailSince, nextTwitch;
        private int tailShows;
        private Vector2 earOf;
        private Transform sea;
        private Vector2 lastFoam;
        private SpriteRenderer beacon;
        private Texture2D glow;

        public int Gulls => gulls.Count;
        public int Foam => trail.Count;
        public int Rings => rings.Count;
        public int Petals => petals.Count;
        /// <summary>The gulls know who is coming, and leave.</summary>
        public bool Scared { get; set; }
        private float fright;
        /// <summary>The town's carbon: only where it is none, dolphins go along and shoals are seen in the clear water.</summary>
        public int Carbon { get; set; }
        /// <summary>Dolphins that go along with the boat now.</summary>
        public int Pod => pod.Count;
        /// <summary>Something large is under the water near the boat.</summary>
        public bool WhalePasses => whale && whale.enabled;
        /// <summary>The gate of Pearlmere was opened, and she swims at large: what passes under the boat comes up behind it and waves.</summary>
        public bool Fathom { get; set; }
        /// <summary>Her tail stands over the water now.</summary>
        public bool Waving => tail && tail.enabled;
        /// <summary>Which way the bow looks. Whatever lies behind the stern, nobody aboard is looking at.</summary>
        public int Facing { get; set; } = 1;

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
            fright = Mathf.MoveTowards(fright, Scared ? 1f : 0f, Time.deltaTime / (Scared ? 3f : 9f));
            foreach (var one in gulls)
            {
                one.body.enabled = fair && wings.Length > 0 && fright < 1f;
                if (!one.body.enabled) continue;
                float t = Time.time * one.speed + one.phase, before = one.body.transform.localPosition.x;
                var middle = one.follows ? Vector2.zero : one.isle.Middle;
                var at = middle + new Vector2(Mathf.Cos(t) * one.wide, one.up + Mathf.Sin(t) * one.high + Mathf.Sin(t * 2.7f) * .5f);
                at += new Vector2(Mathf.Cos(one.phase) < 0f ? -46f : 46f, 15f) * (fright * fright);
                one.body.transform.localPosition = at;
                if (Mathf.Abs(at.x - before) > .0005f) one.body.flipX = at.x < before;
                // A few beats, then a glide; no glide for whoever is in a hurry.
                bool beats = Scared || Mathf.Repeat(Time.time * .4f + one.phase, 1f) < .45f;
                one.body.sprite = wings[beats ? (int)(Time.time * 7f + one.phase) % wings.Length : 0];
            }
            Trail(boat, way);
            Shine(boat, sky, hour, view);
            Drift(boat);
            Deep(boat, way, view);
            Wave();
            Twitch(boat);
            Leap(boat, way, sky, hour);
            Shoals(boat);
            Crowns();
        }

        /// <summary>A small crown of water where somebody comes up or goes down, on the chart's own coordinates.</summary>
        public void Crown(Vector2 at, float size = 1f)
        {
            var art = SeaArt.Put(sea, "Crown", SeaArt.Get("ink_splash-0"), at, WorldArt.Standing);
            art.transform.localScale = Vector3.one * size;
            crowns.Add((art, Time.time));
        }

        private void Crowns()
        {
            if (crowns.Count == 0) return;
            var frames = SeaArt.Frames("ink_splash");
            for (int i = crowns.Count - 1; i >= 0; i--)
            {
                int n = (int)((Time.time - crowns[i].since) * 13f);
                if (n < frames.Length) crowns[i].art.sprite = frames[n];
                else
                {
                    Destroy(crowns[i].art.gameObject);
                    crowns.RemoveAt(i);
                }
            }
        }

        private const float LeapSeconds = 1.15f, LeapFar = 5.2f, LeapHigh = 2f, PodSeconds = 12f, PodRest = 26f;

        // Beside a boat that is under way, one after the other: up, over, and in again.
        private void Leap(Vector2 boat, Vector2 way, SkyKind sky, float hour)
        {
            bool fit = Carbon <= 0 && !Scared && way.sqrMagnitude > 4f && SeaRules.Waves(sky) < 4 && hour is >= 6f and < 20f;
            if (pod.Count == 0)
            {
                if (!fit || Time.time < nextPod) return;
                podUntil = Time.time + PodSeconds;
                for (int i = 0; i < 3; i++) pod.Add(new Leaper { body = SeaArt.Put(sea, "Dolphin", null, boat, WorldArt.Standing), rest = .2f + i * .55f, beside = i == 2 ? 3.1f : -4.5f - i * 1.3f });
            }
            bool some = false;
            foreach (var one in pod)
            {
                if (one.since < 0f)
                {
                    one.rest -= Time.deltaTime;
                    bool more = fit && Time.time < podUntil;
                    some |= more;
                    one.body.enabled = false;
                    if (!more || one.rest > 0f) continue;
                    one.way = way.x < 0f ? -1 : 1;
                    one.from = boat + way * .6f + new Vector2(one.way * (Random.value * 5f - 4f), one.beside + Random.value * .8f);
                    if (!SeaShores.Open(one.from, 1f, .5f, true) || !SeaShores.Open(one.from + Vector2.right * (one.way * LeapFar), 1f, .5f, true))
                    {
                        one.rest = .8f;
                        continue;
                    }
                    one.since = 0f;
                    Crown(one.from);
                    Sounds.SoundHost.NoiseAt("splash", one.from - boat, .25f, 1.5f);
                }
                some = true;
                one.since += Time.deltaTime;
                float t = Mathf.Clamp01(one.since / LeapSeconds);
                var frames = SeaArt.Frames(one.way > 0 ? "dolphin_r" : "dolphin_l");
                one.body.enabled = frames.Length > 0;
                if (frames.Length > 0) one.body.sprite = frames[Mathf.Min(frames.Length - 1, (int)(t * frames.Length))];
                one.body.transform.localPosition = one.from + new Vector2(one.way * LeapFar * t, LeapHigh * 4f * t * (1f - t));
                if (t < 1f) continue;
                Crown(one.from + Vector2.right * (one.way * LeapFar));
                one.since = -1f;
                one.rest = .7f + Random.value * .7f;
            }
            if (some) return;
            foreach (var one in pod) Destroy(one.body.gameObject);
            pod.Clear();
            nextPod = Time.time + PodRest;
        }

        // Clear water has a floor with somebody on it.
        private void Shoals(Vector2 boat)
        {
            if (Carbon > 0)
            {
                foreach (var (art, _) in shoals) art.enabled = false;
                return;
            }
            while (shoals.Count < 3) shoals.Add((SeaArt.Put(sea, "Shoal", SeaArt.Get("dolphin_shoal-0"), boat + Vector2.one * 99f, WorldArt.Path + 1), new Vector2(.8f + .3f * shoals.Count, .1f)));
            for (int i = 0; i < shoals.Count; i++)
            {
                var (art, going) = shoals[i];
                Vector2 at = (Vector2)art.transform.localPosition + going * Time.deltaTime;
                if (Vector2.Distance(at, boat) > 34f) at = boat + new Vector2(-24f + 5f * i, (i - 1) * 9f - 4f);
                art.transform.localPosition = at;
                art.enabled = SeaShores.Open(at, 2f, 1.5f, true);
                art.color = new Color(1f, 1f, 1f, .26f);
                art.sprite = SeaArt.Get("dolphin_shoal-" + (int)(Time.time * 3f + i) % 4);
            }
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
        private void Deep(Vector2 boat, Vector2 way, Rect view)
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
                if (Time.time < nextWhale || !road || Waving) return;
                // Beside a boat that rests she comes up on the left, where nothing of the screen's own lies over the picture.
                whaleWay = off.x > 0f && (!Fathom || way.sqrMagnitude > 4f) ? 1f : -1f;
                whaleSince = Time.time;
                whale.transform.localPosition = boat + new Vector2(-whaleWay * 32f, -6f);
                whale.flipX = whaleWay < 0f;
                whale.enabled = true;
            }
            Vector2 at = whale.transform.localPosition;
            bool before = road && (boat.x - at.x) * whaleWay > 0f;      // it keeps to its road and does not come along to the islands
            at += new Vector2(whaleWay * WhaleSpeed, before ? Mathf.Clamp(boat.y - 3.7f - at.y, -.8f, .8f) : -.35f) * Time.deltaTime;
            whale.transform.localPosition = at;
            whale.sprite = SeaArt.Get("lb_whale-" + (int)(Time.time * 1.6f) % 4);
            // Under the boat and out again on the other side. A boat that sails away from her she never catches up with, so she comes up ahead of it.
            bool sails = way.sqrMagnitude > 4f;
            if (Fathom && !Scared && road && ((at.x - boat.x) * whaleWay > 8f || sails && Time.time - whaleSince > 5f) && Rise(boat, way, sails && Mathf.Abs(way.x) > 1f ? Mathf.Sign(way.x) : whaleWay, view))
            {
                whale.enabled = false;
                nextWhale = Time.time + 2f * WhaleRest;
                return;
            }
            if (before || Vector2.Distance(boat, at) < 36f) return;
            whale.enabled = false;
            nextWhale = Time.time + WhaleRest;
        }

        // How long each picture of the tail stays: up, a wave to one side, a wave to the other, and down.
        private static readonly float[] TailBeats = { .16f, .15f, .16f, .20f, .28f, .52f, .26f, .26f, .52f, .30f, .22f, .20f, .18f, .18f };

        private bool Rise(Vector2 boat, Vector2 way, float side, Rect view)
        {
            if (Beside(boat, way, side, view) is not { } at) return false;
            if (!tail) tail = SeaArt.Put(sea, "Tail", null, at, WorldArt.Standing - 1);
            tail.transform.localPosition = at;
            tail.enabled = true;
            (tailSince, tailShows) = (0f, -1);
            Sounds.SoundHost.Noise("whale", .8f, 1f, Mathf.Clamp((at.x - boat.x) / 11f, -1f, 1f) * .6f);
            return true;
        }

        /// <summary>
        /// Where her tail comes up beside a boat, on this side of it or else on the other: over deep water, and all of it in the picture. Where the picture is
        /// narrow, that is close behind the rail. Null where there is no such place.
        /// </summary>
        public static Vector2? Beside(Vector2 boat, Vector2 way, float side, Rect view)
        {
            const float Half = 4.4f, Deep = 3.4f;
            foreach (float one in new[] { side, -side })
            {
                float far = Mathf.Clamp(one * 11.6f + way.x * 1.5f, view.xMin + Half, view.xMax - Half);
                Vector2 at = boat + new Vector2(far, 3f + way.y * 1.5f);
                if (SeaShores.Open(at + Vector2.up * 1.5f, Half, Deep, true)) return at;
            }
            return null;
        }

        private void Wave()
        {
            if (!Waving) return;
            int now = 0;
            for (float t = tailSince; now < TailBeats.Length && t >= TailBeats[now]; now++) t -= TailBeats[now];
            tailSince += Time.deltaTime;
            if (now == TailBeats.Length)
            {
                tail.enabled = false;
                return;
            }
            if (now == tailShows) return;
            Vector2 at = tail.transform.localPosition;
            if (tailShows < 0 || tailShows < 11 && now >= 11)
            {
                Sounds.SoundHost.Noise("splash", now >= 11 ? 1f : .6f, now >= 11 ? .55f : .8f);
                for (int i = -3; i <= 3; i++) Crown(at + new Vector2(i * 1.15f, i % 2 == 0 ? -.15f : .1f));
            }
            tailShows = now;
            tail.sprite = SeaArt.Get("lb_tail-" + now);
        }

        /// <summary>One ear of the island that lies there like a sleeping cat. It moves only behind everybody's back.</summary>
        public SpriteRenderer Ear(Transform cat)
        {
            if (!cat || ear) return ear;
            earOf = cat.localPosition;
            return ear = SeaArt.Put(cat, "Ear", SeaArt.Get("lb_ear-0"), Vector2.zero, WorldArt.Path + 2);
        }

        private static readonly int[] Flicks = { 1, 2, 1, 0, 0, 1, 2, 1, 0 };

        private void Twitch(Vector2 boat)
        {
            if (!ear) return;
            const float Each = .075f;
            int n = -1;
            if ((earOf.x - boat.x) * Facing > -3f) nextTwitch = Time.time + 1.5f;       // somebody looks: quite still, and at once
            else if (Time.time >= nextTwitch)
            {
                n = (int)((Time.time - nextTwitch) / Each);
                if (n >= Flicks.Length) (n, nextTwitch) = (-1, Time.time + 3f + 3f * Random.value);
            }
            ear.sprite = SeaArt.Get("lb_ear-" + (n < 0 ? 0 : Flicks[n]));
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
