using System.Collections.Generic;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using UnityEngine;
using Random = System.Random;

namespace FantasyMerchant.Sea
{
    /// <summary>
    /// The told scenes of the open sea (round 7C), on the same stage as those of the city: the boat has come, the storm, the Overdue Fleet, waking at home, and
    /// Ink. The skies and waves are painted for them (LongBlueTales), the ships and the people are those of the game. Each is told once; waking has a short form.
    /// </summary>
    public static class SeaTales
    {
        public const string Arrive = "arrive", Storm = "storm", Fleet = "fleet", Waking = "waking", Again = "again", Ink = "ink";

        public static readonly string[] All = { Arrive, Storm, Fleet, Waking, Again, Ink };

        public static PearlScene Of(string id) => id switch
        {
            Arrive => new ArriveScene(), Storm => new StormScene(), Fleet => new FleetScene(), Waking => new WakingScene(false), Again => new WakingScene(true), Ink => new InkScene(), _ => null,
        };
    }

    /// <summary>What the scenes on the water have in common. x and y are dots of the stage from its upper left corner; the bars cover the uppermost 25 and the lowest 44 of them.</summary>
    internal abstract class SeaTale : PearlScene
    {
        /// <summary>One of the painted layers, or anything else of the sea's own sheets.</summary>
        protected Actor Paint(string id, float x, float y, float size = 1f, Transform on = null) => Own(id, SeaArt.Frames(id), x, y, size, on);

        /// <summary>The Maybe Tuesday with her captain asleep, by the foot of her mast.</summary>
        protected Vessel Boat(int way, bool hero)
        {
            string s = way > 0 ? "_r" : "_l";
            var boat = new Vessel(Stage, "MaybeTuesday");
            boat.With("lb_deck" + s, 0f, -34f).With("lb_glass", 17f * way, -41f).With("lb_book", 47f * way, -27f).With("lb_wake", -77f * way, -19f, 1.6f).With("lb_lamp", -132f * way, -8f).Lay(SeaBoat.Cloth(true, way), 6f).With("lb_wheel", 89f * way, 3f);
            if (hero) boat.Take(Hero("", 62f * way, 5f, 1f, boat.Root));
            return boat.With("lb_side" + s, 0f, 30f).Wet("lb_foam" + s, 5f, false).Wet("lb_run" + s, 9f, true);
        }

        /// <summary>A ship of the Overdue Fleet; the flagship has her crew at the rail.</summary>
        protected Vessel Red(string kind, string side, int way)
        {
            string s = way > 0 ? "_r" : "_l";
            var ship = new Vessel(Stage, "Overdue");
            ship.Lay(SeaArt.Frames("lf_" + kind + "_back" + s)).Lay(SeaArt.Frames("lf_" + kind + "_sail" + s), 6f);
            if (kind == "big") ship.Lay(SeaArt.Frames(SeaPeople.Carry), 4.2f, -42f * way, -42f).Lay(SeaArt.Frames(SeaPeople.Ditto), 4.2f, 30f * way, -42f).Lay(SeaArt.Frames(SeaPeople.Margo), 4.2f, 92f * way, -46f);
            return ship.Lay(SeaArt.Frames("lf_" + kind + "_" + side + s)).Wet("lf_" + kind + "_foam" + s, 8f, true, 0f);
        }

        /// <summary>One movement that comes to rest again: 0 before, then swinging less and less.</summary>
        protected static float Rock(float t, float from, float every, float calms) => t < from ? 0f : Mathf.Exp(-(t - from) * calms) * Mathf.Sin((t - from) / every * Mathf.PI * 2f);

        /// <summary>A picture sequence that runs once.</summary>
        protected static void Once(Actor one, int frames, float t, float from, float seconds, float x, float y)
        {
            float k = (t - from) / seconds;
            one.Shown = k is >= 0f and < 1f;
            one.Frame(Mathf.Clamp(k, 0f, .999f) * frames).At(x, y);
        }

        /// <summary>Points of light that come and go on the water, always the same ones.</summary>
        protected sealed class Glints
        {
            private readonly List<(Actor One, float X, float Y, float Every, float From)> all = new();

            public Glints(SeaTale scene, int count, float left, float right, float top, float foot, int seed, Color tone)
            {
                var dice = new Random(seed);
                for (int i = 0; i < count; i++)
                {
                    float deep = (float)dice.NextDouble();
                    var one = scene.Paint("st_glint", 0f, 0f);
                    one.Tone = tone;
                    all.Add((one, left + (right - left) * (float)dice.NextDouble(), Mathf.Lerp(top, foot, deep * deep), 1.6f + 2.4f * (float)dice.NextDouble(), (float)dice.NextDouble()));
                }
            }

            public void Play(float t)
            {
                foreach (var (one, x, y, every, from) in all)
                {
                    float k = Mathf.Repeat(t / every + from, 1f) * 5f;
                    one.Shown = k < 4f;
                    one.Frame(Mathf.Min(k, 3.9f)).At(x, y);
                }
            }
        }
    }

    /// <summary>A ship of several pictures that rides the water as one.</summary>
    internal sealed class Vessel
    {
        public readonly RectTransform Root;
        private readonly List<(Actor One, float Fps)> parts = new();
        private Actor calm, runs;

        public Vessel(Transform stage, string name)
        {
            Root = PixelUi.Node(stage, name);
            Root.anchorMin = Root.anchorMax = new Vector2(0f, 1f);
            Root.pivot = Vector2.one * .5f;
            Root.sizeDelta = Vector2.zero;
        }

        public Vessel With(string id, float x, float y, float fps = 0f)
        {
            var frames = WorldArt.Frames(id);
            return Lay(frames.Length > 0 ? frames : new[] { WorldArt.Get(id) }, fps, x, y);
        }

        public Vessel Lay(Sprite[] frames, float fps = 0f, float x = 0f, float y = 0f) => Take(new Actor(PixelUi.Icon(Root, "Part", frames.Length > 0 ? frames[0] : null), frames, x, y, 1f), fps);

        public Vessel Take(Actor one, float fps = 0f)
        {
            parts.Add((one, fps));
            return this;
        }

        /// <summary>The water along her side: what lies there when she lies still, and what runs when she does.</summary>
        public Vessel Wet(string id, float fps, bool running, float y = 32f)
        {
            var frames = SeaArt.Frames(id) is { Length: > 0 } own ? own : WorldArt.Frames(id);
            var one = new Actor(PixelUi.Icon(Root, "Water", frames.Length > 0 ? frames[0] : null), frames, 0f, y, 1f);
            if (running) runs = one; else calm = one;
            one.Shown = running;
            return Take(one, fps);
        }

        public void Water(bool running, bool any = true)
        {
            if (runs != null) runs.Shown = any && running;
            if (calm != null) calm.Shown = any && !running;
        }

        public Color Tone { set { foreach (var (one, _) in parts) one.Tone = value; } }
        public Color Foam { set { if (runs != null) runs.Tone = value; if (calm != null) calm.Tone = value; } }
        public bool Shown { set => Root.gameObject.SetActive(value); }

        public void At(float x, float y, float t, float size = 1f, float turn = 0f)
        {
            float dot = Actor.Dot(Root.parent);
            Root.anchoredPosition = new Vector2(Mathf.Round(x * dot) / dot, -Mathf.Round(y * dot) / dot);
            Root.localScale = Vector3.one * size;
            Root.localRotation = Quaternion.Euler(0f, 0f, turn);
            foreach (var (one, fps) in parts) one.Frame(t * fps).At(one.Spot.x, one.Spot.y);
        }
    }

    /// <summary>A bright morning at Amberlake. The boat runs up on the sand, a crab has to make room, and nobody aboard wakes up.</summary>
    internal sealed class ArriveScene : SeaTale
    {
        private const float Lands = 3.5f;
        private Actor clouds, sand, lace, lines, crab, tully, hero, palm, gull, second, foam;
        private Vessel boat;
        private Glints glints;
        public override float Seconds => 8.4f;

        protected override void Lay()
        {
            Paint("st_day", 0f, 0f);
            clouds = Paint("st_day_clouds", 0f, 160f);
            Paint("st_isle", 560f, 164f);
            glints = new Glints(this, 30, 6f, 634f, 166f, 262f, 5, new Color(1f, 1f, .94f));
            second = Own("Gull", WorldArt.Frames("gull"), 0f, 0f, 2f / 3f);
            lines = Paint("st_lines", -20f, 232f);
            boat = Boat(-1, false);
            foam = Paint("st_spray", 0f, 0f);
            sand = Paint("st_sand", -20f, 232f);
            lace = Paint("st_lace", -20f, 232f);
            crab = Own("Crab", WorldArt.Frames("crab"), 0f, 0f);
            tully = Own("Tully", WorldArt.Frames("tully_tell"), 0f, 0f);
            hero = Hero("_back", 236f, 306f);
            palm = Paint("st_palm", 40f, 332f);
            gull = Own("Gull", WorldArt.Frames("gull"), 0f, 0f);
            Say(3.9f, 8f, SeaPeople.Tully, SeaWords.NeverLate);
            Piece(.1f, "tale_arrive");
            Noise(.5f, "gull", .8f);
            Noise(2.2f, "gull_far", .7f);
            Noise(Lands - .05f, "splash", .7f, .8f);
            Noise(Lands, "set_down", .8f, .6f);
        }

        public override void Play(float t)
        {
            float left = 1f - Mathf.Clamp01(t / Lands), bump = Rock(t, Lands, 1.1f, 2.4f);
            clouds.At(-150f + t * 3.2f, 160f);
            glints.Play(t);
            boat.At(436f + 420f * Mathf.Pow(left, 1.7f), 235f + (t < Lands ? 1.4f * Wave(t, 2.1f) : -2f * bump), t, 1f, t < Lands ? .7f * Wave(t, 2.9f) : 1.6f * bump);
            Once(foam, 5, t, Lands - .1f, .7f, 286f, 280f);
            boat.Water(t < Lands + .2f);
            sand.At(-20f, 232f);
            lines.Frame(t * 1.1f).At(-20f, 232f);
            lace.Frame(t * 1.4f).At(-20f, 232f);
            // It waits until the last moment, and then it is somebody else's beach.
            float run = Mathf.Max(0f, t - (Lands - .35f));
            crab.Frame(run > 0f ? t * 12f : t * 2f).At(318f + run * 105f, 301f + 4f * Mathf.Sin(run * 3f));
            tully.Frame(t > Lands ? t * 4f : t * 1.5f).At(194f, 312f);
            hero.At(236f, 306f - (t > Lands ? 4f * Mathf.Abs(Mathf.Sin(Mathf.Min(t - Lands, .6f) / .6f * Mathf.PI)) : 0f));
            palm.Turn = .7f * Wave(t, 5.3f);
            palm.At(40f, 332f);
            gull.Flip = true;
            gull.Frame(t * 5f).At(690f - t * 92f, 84f + 9f * Wave(t, 3.4f));
            second.Frame(t * 4f + 1f).At(-40f + t * 60f, 70f + 6f * Wave(t, 4f));
        }
    }

    /// <summary>A mountain of water goes under the boat. The lightning comes a second before the thunder, and the captain sleeps through both.</summary>
    internal sealed class StormScene : SeaTale
    {
        private static readonly float[] Strikes = { 1.5f, 5.1f };
        private const float Under = 3.7f;
        private Actor lit, sea, far, hump, breast, near, climbs, dives;
        private readonly Actor[] bolts = new Actor[2];
        private readonly List<(Actor One, int Column, int Row)> rain = new();
        private Vessel boat;
        private UnityEngine.UI.Image white;
        public override float Seconds => 7.4f;

        protected override void Lay()
        {
            Paint("st_storm", 0f, 0f);
            lit = Paint("st_storm_lit", 0f, 0f);
            for (int i = 0; i < bolts.Length; i++) bolts[i] = Own("Bolt", new[] { SeaArt.Get("st_bolt-" + i) }, 470f, 10f);
            sea = Paint("st_storm_sea", 0f, 190f);
            far = Paint("st_swell_far", 0f, 176f);
            hump = Paint("st_swell", 0f, 160f);
            boat = Boat(1, true);
            boat.Water(false, false);
            breast = Paint("st_swell", 0f, 160f);                // the same mountain on this side of her: she lies in it, not on it
            climbs = Paint("st_spray", 0f, 0f);
            dives = Paint("st_spray", 0f, 0f, 4f / 3f);
            near = Paint("st_swell_near", 0f, 228f);
            for (int i = 0; i < 3; i++) for (int j = 0; j < 4; j++) rain.Add((Paint("st_rain", 0f, 0f), i, j));
            white = Cover(new Color(.86f, .91f, 1f, 0f));
            Say(Strikes[0] + 1.6f, 7f, SeaPeople.Wake, SeaWords.SkyOn);
            Piece(.1f, "tale_storm");
            foreach (float at in Strikes) Noise(at + 1f, "thunder", 1f, at < 3f ? 1f : .86f);
            Noise(2.5f, "splash", .9f, .6f);
            Noise(5f, "splash", 1f, .5f);
        }

        // The upper edge of the painted mountain, as longblue_tales.py draws it.
        private static float Hump(float x) => 96f - 84f * Mathf.Exp(-Mathf.Pow((x - 400f) / 126f, 2f)) - 5f * Mathf.Sin(x * .017f) + 90f * (Mathf.Exp(-x / 46f) + Mathf.Exp((x - 800f) / 46f));

        private static float Flash(float t)
        {
            float bright = 0f;
            foreach (float at in Strikes)
            {
                float s = t - at;
                // Whoever wants a calm picture gets one soft glow that fades, not two beats.
                if (s >= 0f) bright = Mathf.Max(bright, ReduceMotion.On ? ReduceMotion.Light * Mathf.Clamp01(1.25f - s * 1.5f) : s < .08f ? 1f : s < .15f ? .15f : s < .34f ? .95f : Mathf.Clamp01(.9f - (s - .34f) * 2.2f));
            }
            return bright;
        }

        public override void Play(float t)
        {
            float bright = Flash(t), shake = 0f;
            foreach (float at in Strikes) if (t > at + 1f) shake += 2.4f * ReduceMotion.Shaking * Rock(t, at + 1f, .085f, 3.6f);
            lit.Alpha = bright;
            for (int i = 0; i < bolts.Length; i++)
            {
                bolts[i].Shown = (bright > .4f || ReduceMotion.On) && t >= Strikes[i] && t < Strikes[i] + .5f;
                bolts[i].Flip = i == 1;
                bolts[i].At(i == 0 ? 470f : 214f, 6f);
            }
            white.color = new Color(.86f, .91f, 1f, bright > .9f ? .22f : 0f);
            sea.At(0f, 190f);
            far.At(-20f - 26f * t, 178f + 4f * Wave(t, 4.4f) + shake * .5f);
            const float Mast = 300f;
            float over = Mast - 400f - (t - Under) * 150f;
            hump.At(over, 160f + shake * .5f);
            breast.At(over - 10f, 198f + shake);
            float Water(float x) => Mathf.Min(256f + 4f * Wave(t, 2.6f, x * .002f), 160f + (x - over is > 60f and < 740f ? Hump(x - over) : 100f));
            float aft = Water(Mast - 84f), fore = Water(Mast + 84f), lift = 256f - (aft + fore + Water(Mast)) / 3f;
            boat.Tone = Color.Lerp(new Color(.80f, .85f, .96f), Color.white, bright);
            boat.At(Mast + shake, 236f - lift * .86f + shake, t, 1f, Mathf.Atan2(aft - fore, 168f) * Mathf.Rad2Deg * .72f + 1.4f * Wave(t, 2.2f));
            Once(climbs, 5, t, 2.45f, .7f, 450f, 208f);
            Once(dives, 5, t, 4.95f, .8f, 450f, 268f);
            near.At(-6f - 34f * t, 230f + 5f * Wave(t, 3.1f) + shake);
            foreach (var (one, column, row) in rain) one.At(column * 320f - Mathf.Repeat(t * 196f, 320f), row * 180f - 180f + Mathf.Repeat(t * 545f, 180f));
        }
    }

    /// <summary>An accordion in the fog; then red sails, and a very large ship with a very long list.</summary>
    internal sealed class FleetScene : SeaTale
    {
        private const float Comes = 3f, Fires = 5f, Falls = 5.8f;
        private static readonly Color Dusk = new(1f, .90f, .90f), Foam = new(.98f, .74f, .78f);
        private readonly Actor[] fog = new Actor[3];
        private Actor sun, near, puff, flash, ball, spout;
        private Vessel first, last, flag, boat;
        private Glints glints;
        public override float Seconds => 9.6f;

        protected override void Lay()
        {
            Paint("st_dusk", 0f, 0f);
            sun = Glow(250f, 186f, 5f, new Color(.34f, .16f, .08f, 1f));
            glints = new Glints(this, 26, 190f, 330f, 206f, 300f, 9, new Color(1f, .86f, .62f));
            first = Red("small", "front1", -1);
            last = Red("small", "front2", -1);
            fog[0] = Paint("st_fog0", 0f, 0f);
            fog[1] = Paint("st_fog1", 0f, 0f);
            flag = Red("big", "front", -1);
            puff = Paint("lf_puff", 0f, 0f, 4f / 3f);
            flash = Glow(0f, 0f, 1.6f, new Color(1f, .62f, .24f, 1f));
            boat = Boat(1, true);
            ball = Paint("lf_ball", 0f, 0f, 4f / 3f);
            spout = Paint("lf_spout", 0f, 0f);
            near = Paint("st_dusk_near", 0f, 262f);
            fog[2] = Paint("st_fog2", 0f, 0f);
            Say(Falls + .1f, 9.2f, SeaPeople.Margo, SeaWords.YouAreOverdue);
            Piece(.1f, "tale_fleet");
            Noise(Fires, "fleet_gun", 1f);
            Noise(Falls, "splash", 1f, .55f);
        }

        public override void Play(float t)
        {
            float clears = Soft(t, .8f, 4.4f), seen = Soft(t, .9f, 2.8f);
            sun.Alpha = .7f + .16f * Wave(t, 4.2f);
            glints.Play(t);
            // Behind the fog there is a colour that does not belong to an evening.
            first.Tone = new Color(.94f, .74f, .80f, seen * .66f * (1f - Soft(t, Comes + .2f, Comes + 1.4f)));
            last.Tone = new Color(.90f, .66f, .74f, seen * .8f);
            first.At(392f - t * 7f, 214f + 1.5f * Wave(t, 3.3f), t, 2f / 3f, .8f * Wave(t, 4.1f));
            last.At(262f - t * 2.4f, 206f + 1.5f * Wave(t, 3.9f, .4f), t + 2f, 1f / 3f, .6f * Wave(t, 3.7f));
            fog[0].Alpha = 1f - .72f * clears;
            fog[1].Alpha = 1f - .90f * clears;
            fog[2].Alpha = .85f - .55f * clears;
            fog[0].At(250f - t * 15f, 190f);
            fog[1].At(390f + t * 24f, 214f);
            fog[2].At(330f - t * 19f, 288f);
            float still = Mathf.Pow(1f - Mathf.Clamp01((t - Comes) / 1.9f), 2.4f), kick = Rock(t, Fires, .9f, 2.2f);
            flag.Shown = t > Comes - .2f;
            flag.Tone = Dusk;
            flag.Foam = Foam;
            flag.At(474f + 620f * still - 3f * Mathf.Max(0f, t - 5f) + 5f * Mathf.Max(0f, kick), 258f + 2f * Wave(t, 3.6f), t, 4f / 3f, .7f * Wave(t, 4.6f) - 1.1f * kick);
            Vector2 gun = new(366f, 243f);
            Once(puff, 7, t, Fires, .75f, gun.x - 4f, gun.y);
            flash.Alpha = t >= Fires ? Mathf.Clamp01(1f - (t - Fires) * 5f) : 0f;
            flash.At(gun.x, gun.y);
            float fly = (t - Fires) / (Falls - Fires);
            ball.Shown = fly is >= 0f and < 1f;
            fly = Mathf.Clamp01(fly);
            ball.Frame(t * 14f).At(Mathf.Lerp(gun.x, 254f, fly), Mathf.Lerp(gun.y, 288f, fly) - 270f * fly * (1f - fly));
            Once(spout, 9, t, Falls, .95f, 254f, 294f);
            float thrown = Rock(t, Falls, 1.25f, 1.1f);
            boat.Tone = Dusk;
            boat.Foam = Foam;
            boat.At(118f - 5f * thrown, 262f + 2f * Wave(t, 2.7f, .2f) - 3f * thrown, t, 2f / 3f, 1.2f * Wave(t, 3.4f) + 8f * thrown);
            near.At(-60f - t * 9f, 264f + 2f * Wave(t, 3f));
        }
    }

    /// <summary>One's own bed, the morning in the window, a bandage, and a crate with every fish in it. Painted half as large and shown twice as large, like the people in it.</summary>
    internal sealed class WakingScene : SeaTale
    {
        private static readonly Vector2[] Places = { new(188f, 121f), new(175f, 118f), new(201f, 118f), new(181f, 124f), new(195f, 124f) };
        private readonly bool again;
        private readonly List<Actor> fish = new(), motes = new();
        private Actor hero, bandage, noland, lamp, ray, sleeps;
        private RectTransform home;
        private UnityEngine.UI.Image white;
        public override float Seconds => again ? 2.2f : 8.4f;
        /// <summary>The bedroom of the game turns white, and this comes out of the white.</summary>
        private float Eyes => again ? .5f : 2f;

        public WakingScene(bool again) => this.again = again;

        protected override void Lay()
        {
            home = PixelUi.Node(Stage, "Home");
            home.anchorMin = home.anchorMax = new Vector2(0f, 1f);
            home.sizeDelta = Vector2.zero;
            home.localScale = Vector3.one * 2f;
            Paint("st_room", 0f, 0f, 1f, home);
            Paint("st_lamp", 286f, 150f, 1f, home);
            Paint("st_bed", 14f, 150f, 1f, home);
            hero = Hero("", 56f, 112f, 1f, home);
            sleeps = Hero("_hurt", 56f, 112f, 1f, home);
            bandage = Paint("st_bandage", 56f, 83f, 1f, home);
            Paint("st_quilt", 40f, 152f, 1f, home);
            Paint("st_crate_in", 188f, 122f, 1f, home);
            foreach (var (one, _) in SeaMarket.InBag())
            {
                if (fish.Count == Places.Length) break;
                fish.Add(Own(one.Id, new[] { WorldArt.Get("i_" + one.Id) }, 0f, 0f, 1f, home));
            }
            fish.Reverse();                                        // the dearest lies on top
            for (int i = fish.Count - 1; i >= 0; i--) fish[i].Image.transform.SetSiblingIndex(fish[0].Image.transform.GetSiblingIndex());
            Paint("st_crate", 188f, 152f, 1f, home);
            noland = Own("Noland", WorldArt.Frames("npc_noland"), 246f, 150f, 1f, home);
            lamp = Glow(286f, 101f, .9f, new Color(.40f, .28f, .12f, 1f), home);
            ray = Glow(206f, 66f, 2.6f, new Color(.30f, .24f, .12f, 1f), home);
            var dice = new Random(4);
            for (int i = 0; i < 12; i++) motes.Add(Glow(120f + 110f * (float)dice.NextDouble(), 60f + 80f * (float)dice.NextDouble(), .05f, new Color(1f, .92f, .66f, 1f), home));
            white = Cover(new Color(1f, .97f, .88f, 1f));
            if (!again) Say(2.9f, 8f, "noland", fish.Count > 0 ? SeaWords.FishAreFine : SeaWords.NoFishAtAll);
            Piece(.1f, again ? "tale_again" : "tale_waking");
            Noise(.5f, "bird_2", .5f);
            if (again) return;
            Noise(1.9f, "bird_4", .45f);
            if (fish.Count > 0) Noise(3.75f, "plop", .6f);
        }

        public override void Play(float t)
        {
            white.color = new Color(1f, .97f, .88f, ReduceMotion.Light * (1f - Soft(t, .15f, again ? .7f : 1.5f)));
            bool awake = t > Eyes;
            float up = Soft(t, Eyes, Eyes + .5f), breath = awake ? 0f : Mathf.Round(.5f + .5f * Wave(t, 2.4f)), y = 112f - 3f * up + breath;
            sleeps.Shown = !awake;
            hero.Shown = awake;
            sleeps.At(56f, y);
            hero.At(56f, y);
            bandage.At(56f, y - 29f);
            for (int i = 0; i < fish.Count; i++)
            {
                var place = Places[fish.Count - 1 - i];
                // One of them wants to be asked again.
                float hop = i == fish.Count - 1 && !again ? Mathf.Clamp01((t - 3.3f) / .45f) : 0f;
                fish[i].Turn = 5f * Wave(t, 1.7f + i * .3f, i * .23f) + (hop is > 0f and < 1f ? 24f * Mathf.Sin(hop * Mathf.PI * 2f) : 0f);
                fish[i].At(place.x, place.y - 16f * Mathf.Sin(hop * Mathf.PI));
            }
            noland.Frame(t * 1.8f).At(246f, 150f);
            lamp.Alpha = .62f + .06f * Wave(t, 1.9f);
            ray.Alpha = .8f + .12f * Wave(t, 5f);
            for (int i = 0; i < motes.Count; i++)
            {
                var at = motes[i].Spot;
                motes[i].Alpha = .35f + .35f * Wave(t, 2.6f + i * .2f, i * .17f);
                motes[i].At(at.x, at.y);
                motes[i].Image.rectTransform.anchoredPosition += new Vector2(4f * Wave(t, 7f + i, i * .3f), 3f * Wave(t, 5f + i, i * .2f));
            }
        }
    }

    /// <summary>
    /// Bells over the evening water. A wave grows where there was none, and on it, in front of the moon, stands somebody with horns of coral. Then once round the
    /// boat; and then he is there, larger than one thought, with somebody small on his back who holds on.
    /// </summary>
    internal sealed class InkScene : SeaTale
    {
        private const float Grows = .4f, High = 1.7f, Shows = 1.1f, Leaps = 2.9f, Round = 3.4f, Gone = 6.5f, Stands = 7.5f, Line = 262f, Behind = 2f / 3f;
        private static readonly Vector2 Middle = new(176f, 252f), Crest = new(460f, 160f);
        private Actor wave, belt, moon, lamp, beam, rider, behind, beside, large, ring, near, burst, crown, halo;
        private Vessel boat;
        private Glints glints;
        private Sprite[] left, calm;
        private readonly List<(Actor Mark, Actor Light, Actor Core, float Start, Vector2 Spot)> prints = new();
        public override float Seconds => 11f;

        protected override void Lay()
        {
            Paint("st_eve", 0f, 0f);
            moon = Glow(436f, 88f, 5.4f, new Color(.22f, .20f, .30f, 1f));
            beam = Paint("st_beam", 113f, 78f);
            beam.Image.material = PearlLights.Added;
            Paint("st_isle_eve", 96f, 196f);
            lamp = Glow(113f, 78f, .7f, new Color(.80f, .66f, .40f, 1f));
            glints = new Glints(this, 34, 340f, 560f, 198f, 300f, 12, new Color(.94f, .92f, 1f));
            (left, calm) = (SeaArt.Frames("ink_l_run"), SeaArt.Frames("ink_l"));
            for (int i = 0; i < 26; i++)
            {
                float start = Round + .1f + i * .12f;
                Vector2 at = Way(start);
                float size = at.y < Middle.y ? Behind : 1f;
                prints.Add((Paint("ink_print", 0f, 0f, size), Glow(at.x, at.y, size * .8f, new Color(.16f, .62f, .86f, 1f)), Glow(at.x, at.y, size * .26f, new Color(.62f, .96f, 1f, 1f)), start, at));
            }
            // The wave comes up from behind a line on the water, and he from behind the wave.
            var swell = PixelUi.Node(Stage, "Swell");
            swell.anchorMin = swell.anchorMax = swell.pivot = new Vector2(0f, 1f);
            swell.anchoredPosition = Vector2.zero;
            swell.sizeDelta = new Vector2(640f, Line);
            swell.gameObject.AddComponent<UnityEngine.UI.RectMask2D>();
            rider = Own("Ink", left, 0f, 0f, Behind, swell);
            wave = Paint("st_wave", 0f, 0f, 1f, swell);
            belt = Paint("st_belt", 0f, 0f);
            crown = Paint("st_spray", 0f, 0f);
            behind = Own("Ink", left, 0f, 0f, Behind);
            boat = Boat(1, true);
            boat.Water(false);
            beside = Own("Ink", SeaArt.Frames("ink_r_run"), 0f, 0f);
            halo = Glow(0f, 0f, 5.2f, new Color(.10f, .26f, .34f, 1f));
            ring = Paint("st_ring", 0f, 0f, 4f / 3f);
            large = Own("Ink", left, 0f, 0f, 5f / 3f);
            burst = Paint("st_spray", 0f, 0f, 4f / 3f);
            near = Paint("st_eve_near", 0f, 268f);
            Say(Stands - .5f, 10.7f, SeaPeople.Samut, SeaWords.OnlyPunctual);
            Piece(.1f, "tale_ink");
            Noise(.2f, "hoof_far", .5f);
            Noise(1f, "hoof_far", .8f);
            Noise(High, "splash", .7f, .8f);
            for (float at = Round; at < Gone; at += .5f) Noise(at, "hoof_bell", .7f);
            Noise(Gone + .6f, "splash", .7f, 1.1f);
            Noise(Stands + .1f, "ink_call", .8f);
        }

        /// <summary>Round the boat: from the right behind her, about her stern, and before her to the right again.</summary>
        private static Vector2 Way(float t)
        {
            float k = Mathf.Clamp01((t - Round) / (Gone - Round)), a = Mathf.PI * (.14f + 1.78f * k);
            return Middle + new Vector2(Mathf.Cos(a) * (Mathf.Cos(a) > 0f ? 330f : 250f), -Mathf.Sin(a) * (a < Mathf.PI ? 36f : 52f));
        }

        public override void Play(float t)
        {
            // The lighthouse looks round: from the side a beam that grows long, short, and long again on the other side.
            float turn = Mathf.Cos((t / 7f + .08f) * Mathf.PI * 2f), show = Soft(t, High - .2f, High + .5f) * (1f - Soft(t, Leaps, Leaps + .8f));
            beam.Tone = new Color(.62f, .56f, .40f, .75f);
            beam.At(113f, 78f);
            beam.Image.rectTransform.localScale = new Vector3(turn, .55f + .45f * Mathf.Abs(turn), 1f);
            lamp.Alpha = .55f + .45f * (1f - Mathf.Abs(turn));
            moon.Alpha = .8f + .08f * Wave(t, 5f) + .5f * show;
            glints.Play(t);
            // The wave, and who is on it.
            float grown = Soft(t, Grows, High) * (1f - Soft(t, Leaps + .1f, Leaps + 1f)), crest = Line + 134f * (1f - grown);
            wave.Shown = belt.Shown = grown > 0f;
            wave.At(452f, crest);
            belt.Frame(t * 6f).At(452f, Line);
            belt.Image.rectTransform.localScale = new Vector3(Mathf.Clamp01(.25f + grown * .8f), 1f, 1f);
            float up = Soft(t, Shows, High + .3f);
            rider.Shown = t < Leaps && up > 0f;
            rider.Show(t > High + .2f && calm.Length > 0 ? calm[(int)(t * 5f) % calm.Length] : left[(int)(t * 9f) % left.Length]);
            rider.At(Crest.x, crest - (Line - Crest.y) + 88f * (1f - up));
            Once(crown, 5, t, High - .1f, .8f, 452f, 156f);
            bool lap = t >= Leaps && t < Gone;
            Vector2 at = Way(t);
            if (t < Round)
            {
                float leap = Mathf.Clamp01((t - Leaps) / (Round - Leaps));
                at = Vector2.Lerp(Crest, at, leap) + Vector2.down * (110f * leap * (1f - leap));
            }
            bool far = at.y <= Middle.y || t < Round;
            behind.Shown = lap && far;
            behind.Frame(t < Round ? 2f + (t - Leaps) * 4f : t * 13f).At(at.x, at.y);
            beside.Shown = lap && !far;
            beside.Frame(t * 13f).At(at.x, at.y + 6f);
            foreach (var (mark, light, core, start, spot) in prints)
            {
                float k = (t - start) / 2.8f;
                mark.Shown = light.Shown = core.Shown = k is > 0f and < 1f;
                mark.Frame(Mathf.Clamp01(k) * 3.9f).At(spot.x, spot.y);
                light.Alpha = Mathf.Clamp01(1f - k);
                core.Alpha = Mathf.Clamp01(1f - k * 1.5f);
            }
            boat.Tone = new Color(.90f, .88f, 1f);
            boat.At(176f, 246f + 2f * Wave(t, 3.1f), t, 1f, 1.1f * Wave(t, 4.2f));
            // And then he stands there.
            float come = Mathf.Clamp01((t - Gone - .1f) / (Stands - Gone - .1f)), eased = 1f - Mathf.Pow(1f - come, 2f);
            large.Shown = halo.Shown = come > 0f;
            float x = Mathf.Lerp(860f, 486f, eased), y = 272f - 26f * Mathf.Abs(Mathf.Sin(eased * Mathf.PI * 1.5f)) * (1f - eased);
            large.Show(come < 1f || calm.Length == 0 ? left[(int)(t * 13f) % left.Length] : calm[(int)(t * 5f) % calm.Length]);
            large.At(x, y);
            ring.Shown = come >= 1f;
            ring.Frame(t * 4f).At(488f, 270f);
            halo.At(x, y - 84f);
            halo.Alpha = come * (.8f + .16f * Wave(t, 2.8f));
            Once(burst, 5, t, Stands - .25f, .75f, 452f, 282f);
            near.At(-40f - t * 11f, 270f + 2f * Wave(t, 3.4f));
        }
    }
}
