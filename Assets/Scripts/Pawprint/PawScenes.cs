using System.Collections.Generic;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.World;
using UnityEngine;
using Random = System.Random;

namespace FantasyMerchant.Pawprint
{
    /// <summary>The told scenes of the harbor, on the same stage as those of the sea: prints that come out of the water, the fog that opens, eight bells and nine posts, the stamp in the hand, and the names that come back.</summary>
    public static class PawScenes
    {
        public const string Prints = "paw_prints", Sight = "paw_sight", Bells = "paw_bells", Stamp = "paw_stamp", Names = "paw_names";
        public static readonly string[] All = { Prints, Sight, Bells, Stamp, Names };

        public static PearlScene Of(string id) => id switch { Prints => new PrintsScene(), Sight => new SightScene(), Bells => new BellsScene(), Stamp => new StampScene(), Names => new NamesScene(), _ => PawSeat.Of(id) };

        private static readonly Dictionary<string, Sprite> sheets = new();

        /// <summary>One of the large pictures that only a scene has.</summary>
        internal static Sprite Sheet(string name)
        {
            if (sheets.TryGetValue(name, out var known) && known) return known;
            var texture = Resources.Load<Texture2D>("PixelArt/" + name);
            return texture ? sheets[name] = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0f, 1f), WorldArt.PixelsPerUnit, 0, SpriteMeshType.FullRect) : null;
        }
    }

    internal abstract class PawTold : PearlScene
    {
        protected Actor Back(string name) => Own(name, new[] { PawScenes.Sheet(name) }, 0f, 0f);
        protected Actor Paint(string id, float x, float y, float size = 1f) => Own(id, PawArt.Frames(id) is { Length: > 0 } frames ? frames : new[] { PawArt.Get(id) }, x, y, size);
        protected static readonly Color Lantern = new(.46f, .28f, .12f, 1f);

        /// <summary>A bank of fog: it lies over the picture rather than being added to it.</summary>
        protected Actor Fog(float x, float y, float size) => Own("Fog", new[] { PearlLights.Pool }, x, y, size);

        /// <summary>Small stars that fly up from one place and go out.</summary>
        protected sealed class Burst
        {
            private readonly List<(Actor One, float Turn, float Far)> all = new();
            private readonly float at;

            public Burst(PawTold scene, float at, int count, int seed)
            {
                this.at = at;
                var dice = new Random(seed);
                for (int i = 0; i < count; i++) all.Add((scene.Paint("pp_spark", 0f, 0f), Mathf.PI * (.1f + .8f * (i + (float)dice.NextDouble() * .6f) / count), 22f + 26f * (float)dice.NextDouble()));
            }

            public void Play(float t, float x, float y)
            {
                float k = Mathf.Clamp01((t - at) / 1.1f), way = 1f - (1f - k) * (1f - k);
                foreach (var (one, turn, far) in all)
                {
                    one.Shown = k is > 0f and < 1f;
                    one.Alpha = 1f - k * k;
                    one.Frame(t * 8f + turn).At(x + Mathf.Cos(turn) * far * way, y - Mathf.Sin(turn) * far * way + 14f * k * k);
                }
            }
        }
    }

    /// <summary>Eight seconds: one wet print after the other comes up the pier, and nobody is there who makes them.</summary>
    internal sealed class PrintsScene : PawTold
    {
        private readonly List<Actor> prints = new();
        private readonly List<Actor> mist = new();
        private Actor boat, lamp;
        public override float Seconds => 8f;

        protected override void Lay()
        {
            Back("Paw_Scene0");
            boat = Paint("pp_boat", 700f, 176f);
            lamp = Glow(0f, 0f, 1.6f, Color.clear);
            for (int i = 0; i < 7; i++)
            {
                prints.Add(Paint("pu_print", 150f + i * 47f, 292f - i * 13f + i % 2 * 12f));
                Noise(1.2f + i * .7f, "paw_step", .7f, 1f + i % 2 * .08f);
            }
            for (int i = 0; i < 6; i++) mist.Add(Glow(i * 130f, 150f + i % 3 * 30f, 3.2f, new Color(.20f, .20f, .28f, 1f)));
            Noise(.1f, "paw_water", .6f);
            Noise(6.6f, "paw_creak", .9f);
        }

        public override void Play(float t)
        {
            for (int i = 0; i < prints.Count; i++) prints[i].Alpha = Soft(t, 1.1f + i * .7f, 1.4f + i * .7f);
            for (int i = 0; i < mist.Count; i++) mist[i].At(Mathf.Repeat(i * 130f + t * 9f, 780f) - 70f, 150f + i % 3 * 30f);
            // Somewhere out there a lamp is coming nearer.
            float near = Soft(t, 3f, 8f), x = 640f - 86f * near, y = 176f + Mathf.Sin(t * 1.7f) * 1.6f;
            boat.Flip = true;
            boat.Alpha = near * .85f;
            boat.Frame(t * 1.6f).At(x, y);
            lamp.Tone = Lantern * near;
            lamp.At(x - 26f, y - 26f);
        }
    }

    /// <summary>Eleven seconds and a half, once: the fog opens, and there lies the moon of the harbor with all its lamps.</summary>
    internal sealed class SightScene : PawTold
    {
        private const float Deep = 120f, High = 34f;
        private static readonly Vector2[] Lamps = { new(118f, 318f), new(186f, 322f), new(244f, 322f), new(304f, 322f), new(362f, 322f), new(442f, 322f), new(500f, 322f), new(560f, 322f), new(156f, 268f), new(218f, 262f), new(346f, 268f), new(446f, 270f), new(500f, 236f), new(312f, 196f) };
        private Actor back, boat, lamp, shine, moon;
        private readonly List<Actor> lights = new(), drops = new(), stars = new();
        private readonly List<(Actor One, float X, float Y, float Side)> fog = new();
        public override float Seconds => 11.5f;
        public override bool Hard => true;

        protected override void Lay()
        {
            back = Back("Paw_Scene4");
            moon = Glow(0f, 0f, 3.4f, Color.clear);
            foreach (var _ in Lamps) lights.Add(Glow(0f, 0f, 1.5f, Color.clear));
            for (int i = 0; i < 6; i++) drops.Add(Glow(0f, 0f, .45f, Color.clear));
            for (int i = 0; i < 7; i++) stars.Add(Paint("pp_spark", 0f, 0f));
            shine = Glow(0f, 0f, 2.6f, Color.clear);
            boat = Paint("pp_boatback", 320f, 330f, 2f);
            lamp = Glow(320f, 250f, 2f, Color.clear);
            var dice = new Random(4);
            for (int i = 0; i < 26; i++)
            {
                float x = 20f + i % 7 * 100f + 40f * (float)dice.NextDouble(), y = 70f + i / 7 * 74f + 30f * (float)dice.NextDouble();
                fog.Add((Fog(x, y, 4.6f + 2f * (float)dice.NextDouble()), x, y, x < 320f ? -1f : 1f));
            }
            Piece(.1f, "paw_sight");
            Noise(.2f, "paw_oars", .7f);
            Noise(2.4f, "paw_oars", .6f, 1.05f);
            Noise(4.6f, "paw_oars", .45f, .96f);
            Title = (6.9f, 11.2f, PawWords.Harbor, 338f);
        }

        public override void Play(float t)
        {
            float up = -Mathf.Round(Mathf.Lerp(Deep, High, Soft(t, 3.2f, 10.4f)));
            back.At(0f, up);
            moon.Tone = new Color(.30f, .24f, .12f, 1f) * Soft(t, 4f, 7f) * (1f + .08f * Mathf.Sin(t * 1.3f));
            moon.At(118f, 92f + up);
            for (int i = 0; i < lights.Count; i++)
            {
                // From the quay upwards, one window after the other.
                float from = 3.4f + i * .22f;
                lights[i].Tone = Lantern * (Soft(t, from, from + .5f) * (.85f + .15f * Mathf.Sin(t * 3f + i * 1.9f)));
                lights[i].At(Lamps[i].x, Lamps[i].y + up);
            }
            for (int i = 0; i < drops.Count; i++)
            {
                float k = Mathf.Repeat(t * .42f + i / 6f, 1f);
                drops[i].Tone = new Color(.34f, .42f, .46f, 1f) * (Soft(t, 3f, 5f) * Mathf.Sin(k * Mathf.PI));
                drops[i].At(398f + Mathf.Sin(i * 2.4f) * 2f, 124f + 224f * k * k + up);
            }
            shine.Tone = new Color(.20f, .26f, .30f, 1f) * (Soft(t, 3f, 5f) * (.8f + .2f * Mathf.Sin(t * 7f)));
            shine.At(398f, 350f + up);
            for (int i = 0; i < stars.Count; i++)
            {
                float age = Mathf.Repeat(t * .6f + i * .37f, 1f);
                stars[i].Alpha = Soft(t, 5.5f, 6.5f) * Mathf.Sin(age * Mathf.PI);
                stars[i].Frame(t * 6f + i).At(150f + i * 58f, 150f + 46f * Mathf.Sin(i * 2.1f) - age * 10f + up * .5f);
            }
            float sway = Mathf.Sin(t * 1.4f) * 3f, low = 330f + 34f * Soft(t, 5f, 10.4f);
            boat.Turn = Mathf.Sin(t * 1.1f) * 1.2f;
            boat.At(320f, low + sway);
            lamp.Tone = Lantern * (.75f + .1f * Mathf.Sin(t * 5f));
            lamp.At(320f, low - 74f + sway);
            foreach (var (one, x, y, side) in fog)
            {
                float open = Soft(t, 1.2f + Mathf.Abs(x - 320f) * .004f, 7f + y * .004f);
                one.Tone = new Color(.80f, .78f, .92f, .92f * (1f - open));
                one.At(x + side * open * 300f + Mathf.Sin(t * .5f + y) * 7f, y);
            }
        }
    }

    /// <summary>Ten seconds: whoever listens goes along the bells with them, eight from left to right. The ninth post only creaks.</summary>
    internal sealed class BellsScene : PawTold
    {
        private const float First = 120f, Gap = 105f, Wide = 1120f;
        private Actor back, ninth, kitten;
        private readonly List<Actor> posts = new(), glows = new();
        private readonly List<(Actor Near, Actor Far)> rings = new();
        private readonly List<Burst> sparks = new();
        public override float Seconds => 10f;

        private static float X(int i) => First + Gap * i;
        private static float Y(int i) => 288f - i * 2f;

        protected override void Lay()
        {
            back = Back("Paw_Scene1");
            for (int i = 0; i < 8; i++)
            {
                posts.Add(Paint("pp_post", 0f, 0f, 2f));
                glows.Add(Glow(0f, 0f, 2f, Color.clear));
                rings.Add((Paint("pp_ring", 0f, 0f), Paint("pp_ring", 0f, 0f)));
                sparks.Add(new Burst(this, .8f + i * .8f, 5, 30 + i));
                Noise(.8f + i * .8f, "paw_bell_" + (i + 1), .8f);
            }
            ninth = Paint("pp_post9", 0f, 0f, 2f);
            kitten = Paint("pc_" + PawPeople.Kitten, 0f, 0f, 1.6f);
            Noise(7.9f, "paw_creak", .9f);
            Say(8.2f, 9.9f, "", "[Eight.]");
        }

        public override void Play(float t)
        {
            float along = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(.8f, 7.8f, t)), look = Mathf.Lerp(X(0), X(8) + 60f, Mathf.Lerp(Mathf.InverseLerp(.8f, 7.4f, t), along, .5f));
            float cam = Mathf.Round(Mathf.Clamp(look - 320f, 0f, Wide - 640f));
            back.At(-cam, 0f);
            for (int i = 0; i < 8; i++)
            {
                float since = t - .8f - i * .8f, x = X(i) - cam, light = since > 0f ? Mathf.Exp(-since * 1.1f) : 0f;
                posts[i].Frame(since is > 0f and < 1.6f ? 1f + Mathf.Floor(since * 7f) % 2f : 0f).At(x, Y(i));
                glows[i].Tone = Lantern * (light * 1.4f);
                glows[i].At(x + 14f, Y(i) - 58f);
                Echo(rings[i].Near, since, x + 14f, Y(i) - 58f);
                Echo(rings[i].Far, since - .22f, x + 14f, Y(i) - 58f);
                sparks[i].Play(t, x + 14f, Y(i) - 62f);
            }
            ninth.Turn = t > 7.9f ? Mathf.Sin((t - 7.9f) * 9f) * 2.4f * Mathf.Exp(-(t - 7.9f) * 1.6f) : 0f;
            ninth.At(X(8) - cam, Y(8));
            kitten.Frame(t * .8f).At(X(8) + 58f - cam, Y(8) + 12f);
        }

        private static void Echo(Actor ring, float since, float x, float y)
        {
            ring.Shown = since is > 0f and < 1f;
            ring.Alpha = (1f - since) * .8f;
            ring.Size = .5f + since * 2.4f;
            ring.At(x, y);
        }
    }

    /// <summary>Nine seconds without music: the stamp of dark wood in the hero's hand, and all the eyes.</summary>
    internal sealed class StampScene : PawTold
    {
        private static readonly Vector2[] Dark = { new(58f, 214f), new(150f, 200f), new(118f, 246f), new(236f, 220f), new(412f, 206f), new(470f, 240f), new(520f, 196f), new(588f, 222f), new(176f, 262f) };
        private Actor hand, shine;
        private readonly List<Actor> lamps = new(), dust = new();
        private readonly List<(Actor Pair, float At)> eyes = new();
        public override float Seconds => 9f;

        protected override void Lay()
        {
            Back("Paw_Scene2");
            var dice = new Random(9);
            foreach (var at in Dark) eyes.Add((Paint("pu_eyes", at.x, at.y), (float)dice.NextDouble() * 5f));
            foreach (float x in new[] { 100f, 526f }) lamps.Add(Glow(x, x < 320f ? 118f : 130f, 2f, Color.clear));
            shine = Glow(320f, 290f, 3f, Color.clear);
            for (int i = 0; i < 9; i++) dust.Add(Paint("pp_spark", 0f, 0f));
            hand = Paint("pu_hand", 320f, 380f);
            Noise(.3f, "paw_water", .3f);
            Noise(3.2f, "paw_creak", .35f, 1.4f);
            Noise(2.6f, "paw_dew_truth", .3f, .5f);
        }

        public override void Play(float t)
        {
            hand.At(320f, 384f - 30f * Soft(t, .4f, 2.6f) + Mathf.Sin(t * 1.3f) * 1.4f);
            for (int i = 0; i < lamps.Count; i++) lamps[i].Tone = Lantern * (.8f + .16f * Mathf.Sin(t * 6f + i * 2f) * Mathf.Sin(t * 2.3f + i));
            shine.Tone = new Color(.34f, .22f, .34f, 1f) * (Soft(t, 1.6f, 4f) * (.8f + .2f * Mathf.Sin(t * 2f)));
            for (int i = 0; i < dust.Count; i++)
            {
                float k = Mathf.Repeat(t * .22f + i * .29f, 1f);
                dust[i].Alpha = Soft(t, 2.4f, 4f) * Mathf.Sin(k * Mathf.PI) * .8f;
                dust[i].Frame(t * 5f + i).At(250f + i * 18f + Mathf.Sin(t + i * 2f) * 6f, 300f - k * 120f);
            }
            foreach (var (pair, at) in eyes) pair.Shown = t > 1.4f + at * .3f && Mathf.Repeat(t + at, 3.7f) > .16f;
        }
    }

    /// <summary>Twelve seconds: the letters rise out of the ink and find everybody they belong to, and a ninth bell is heard.</summary>
    internal sealed class NamesScene : PawTold
    {
        private static readonly string[] Who = { PawPeople.Purl, PawPeople.Biscuit, PawPeople.Kettle, PawPeople.Tansy, PawPeople.Kitten, PawPeople.Smudge, PawPeople.Oar, PawPeople.Sal, PawPeople.Pepper };
        private readonly List<Actor> cats = new(), glad = new(), letters = new(), fish = new(), lamps = new();
        private readonly List<Burst> sparks = new();
        private Actor dawn;
        public override float Seconds => 12f;

        protected override void Lay()
        {
            Back("Paw_Scene3");
            dawn = Glow(320f, 90f, 5f, Color.clear);
            for (int i = 0; i < Who.Length; i++)
            {
                float x = 76f + i * 61f, y = 300f + (i % 2) * 16f;
                cats.Add(Paint("pc_" + Who[i], x, y, 1.5f));
                var happy = PawArt.Get("pc_" + Who[i] + "_glad");
                glad.Add(Own("Glad", new[] { happy }, x, y, 1.5f));
                letters.Add(Paint("pu_letter" + i % 4, x, 60f));
                Noise(2.4f + i * .75f, "paw_bell_" + (1 + i % 8), .6f);
            }
            for (int i = 0; i < 11; i++)
            {
                lamps.Add(Glow(0f, 0f, 1.1f, Color.clear));
                fish.Add(Paint("pp_wish", 0f, 0f, 1f));
            }
            for (int i = 0; i < Who.Length; i++) sparks.Add(new Burst(this, 2.4f + i * .75f, 6, 50 + i));
            Piece(.1f, "paw_names");
            Noise(9.6f, "paw_bell_9", 1f);
        }

        public override void Play(float t)
        {
            dawn.Tone = new Color(.34f, .26f, .20f, 1f) * Soft(t, 1f, 9f);
            for (int i = 0; i < cats.Count; i++)
            {
                float from = 1f + i * .75f, k = Soft(t, from, from + 1.4f), y = 300f + i % 2 * 16f;
                letters[i].Alpha = t < from ? 0f : 1f - Soft(t, from + 1.3f, from + 1.8f);
                letters[i].At(320f + (76f + i * 61f - 320f) * k, 150f + (y - 190f) * k - 60f * Mathf.Sin(k * Mathf.PI));
                bool has = t > from + 1.4f;
                cats[i].Shown = !has;
                glad[i].Shown = has;
                float hop = has ? Mathf.Abs(Mathf.Sin((t - from - 1.4f) * 5f)) * 9f * Mathf.Exp(-(t - from - 1.4f) * 1.2f) : 0f;
                glad[i].At(76f + i * 61f, y - hop);
                cats[i].Frame(t * .8f + i).At(76f + i * 61f, y);
                sparks[i].Play(t, 76f + i * 61f, y - 34f);
            }
            // With the ninth bell every fish lamp of the harbor goes up.
            for (int i = 0; i < fish.Count; i++)
            {
                float since = Mathf.Max(0f, t - 9.6f - i % 4 * .12f), up = since * (62f + 9f * (i * 5 % 7)), x = 40f + i * 56f + Mathf.Sin(since * 2f + i) * 9f, y = 330f - up;
                fish[i].Shown = lamps[i].Shown = since > 0f;
                fish[i].Frame(t * 4f + i).At(x, y);
                lamps[i].Tone = Lantern;
                lamps[i].At(x, y - 10f);
            }
        }
    }
}
