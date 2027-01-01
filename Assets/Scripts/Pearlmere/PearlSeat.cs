using System.Collections.Generic;
using FantasyMerchant.Sounds;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Pearlmere
{
    /// <summary>
    /// The Empty Seat in Pearlmere: a shoal that turns beside the boat, the younger sister's chair, the dent in a pan, and the bakery on the first morning.
    /// They stand between scenes that were there before; they give nothing, decide nothing, and nothing of them is saved.
    /// </summary>
    public static class PearlSeat
    {
        public const string Shoal = "seat_shoal", Chair = "seat_chair", Pan = "seat_pan", Cold = "seat_cold", Warm = "seat_warm", Morning = "seat_morning", Promise = "promise", Rings = "seat_rings";
        public static readonly string[] All = { Shoal, Chair, Pan, Cold, Warm };

        private static PearlLog turned;

        internal static PearlScene Of(string id) => id switch
        {
            Shoal => new ShoalScene(), Chair => new ChairScene(), Pan => new PanScene(), Cold => new BakeryScene(false), Warm => new BakeryScene(true), Rings => new RingsScene(), _ => null,
        };

        /// <summary>The bakery after the gate was opened, or after she was asked to stay.</summary>
        public static string After(int chosen) => chosen == 1 ? Cold : Warm;

        /// <summary>On the way to the song that has not been heard yet, once for as long as this save is played.</summary>
        public static bool Turns(PearlLog log)
        {
            if (ReferenceEquals(turned, log) || PearlStory.Now(log)?.Id != PearlStory.Listen) return false;
            turned = log;
            return true;
        }
    }

    /// <summary>What these scenes have in common: pictures of the chapter by their upper left corner, and words that follow each other.</summary>
    internal abstract class SeatScene : PearlScene
    {
        private readonly float end;
        public override float Seconds => end;

        protected SeatScene(float quiet, params (string Who, string Words)[] says)
        {
            float t = quiet;
            foreach (var (who, words) in says)
            {
                float to = t + 1.7f + words.Length * .045f;
                Say(t, to, who, words);
                t = to + .15f;
            }
            end = t + .5f;
        }

        protected static Sprite[] Art(string art, int many = 0)
        {
            if (many == 0) return new[] { TaleArt.Get(art) };
            var frames = new Sprite[many];
            for (int i = 0; i < many; i++) frames[i] = TaleArt.Get(art + i);
            return frames;
        }

        protected Actor Part(string art, float left, float top, int many = 0)
        {
            var frames = Art(art, many);
            var one = Own(art, frames, 0f, 0f, frames[0] ? frames[0].pixelsPerUnit / WorldArt.PixelsPerUnit : 1f);
            return To(one, left, top);
        }

        protected static Actor To(Actor one, float left, float top)
        {
            var size = one.Image.sprite ? one.Image.sprite.rect.size : Vector2.zero;
            return one.At(left + size.x * .5f, top + size.y * .5f);
        }
    }

    /// <summary>Over the side of the boat. All the fish turn at once; the shadow of the boat goes on, and they do not turn back.</summary>
    internal sealed class ShoalScene : SeatScene
    {
        private const float Turned = 2.6f;
        private Actor sea, cast, side, foam;
        private readonly List<Actor> weeds = new();
        private readonly List<(Actor One, float X, float Y, float Beat)> fish = new();

        public ShoalScene() : base(4.6f, (PearlWords.You, "Just now the whole shoal turned at once. I thought it was our boat that stood in their light.")) { }

        protected override void Lay()
        {
            sea = Part("seatSea", 0f, 0f);
            weeds.Add(Part("seatWeed", 0f, 0f));
            weeds.Add(Part("seatWeed", 0f, 0f));
            weeds[1].Flip = true;
            for (int i = 0; i < 34; i++)
            {
                float a = Mathf.Repeat(i * .7549f, 1f), b = Mathf.Repeat(i * .5698f, 1f);
                fish.Add((Part("seatFish", 0f, 0f, 4), 150f + i % 9 * 42f + 28f * a, 62f + i / 9 * 42f + 24f * b, i * 1.7f));
            }
            cast = Part("seatCast", 0f, 0f);
            foam = Part("seatFoam", 0f, 0f, 4);
            side = Part("seatSide", 0f, 0f);
            Noise(.2f, "seat_hull", 1f);
            Noise(Turned, "bubbles", .35f, 1.3f);
            Noise(5.2f, "seat_hull", .6f, .92f);
        }

        public override void Play(float t)
        {
            float swell = Mathf.Round(2f * Wave(t, 4.4f)), drift = t * 5f, gone = Soft(t, 2.9f, 7.4f);
            To(sea, -80f + drift, -24f);
            To(weeds[0], 10f + drift, 168f);
            To(weeds[1], 432f + drift, 148f);
            To(cast, -60f - 430f * gone, 26f + swell);
            To(foam.Frame(t * 5f), -30f, 236f + swell);
            To(side, -30f, 244f + swell);
            foreach (var (one, x, y, beat) in fish)
            {
                // Each of them needs a moment to come about, but none waits for the other.
                float mine = Turned + .05f * Mathf.Sin(beat), round = Mathf.Clamp01((t - mine) / .28f), before = Mathf.Min(t, mine), after = Mathf.Max(0f, t - mine);
                one.Flip = round < .5f;
                one.Turn = (round < .5f ? 26f : -26f) * Mathf.Sin(round * Mathf.PI);
                one.Frame(t * 7f + beat).At(x + 34f - before * 15f + after * 9f, y + 3f * Mathf.Sin(t * 1.3f + beat));
            }
        }
    }

    /// <summary>Nerissa's chair by the window. One hand has dusted it every day; now it stops and waits.</summary>
    internal sealed class ChairScene : SeatScene
    {
        private Actor hand, sun;
        private readonly List<Actor> dust = new();

        public ChairScene() : base(1.6f,
            ("nerissa", "Since when has it been standing by the window?"),
            ("maelis", "Since the day the light there was good enough to read by."),
            ("nerissa", "I read at night now."),
            ("maelis", "Then… where would you like me to move it?"),
            ("nerissa", "Sit down first. I will tell you where I have been.")) { }

        protected override void Lay()
        {
            Part("seatChair", 0f, 0f);
            sun = Glow(440f, 106f, 4.4f, new Color(.30f, .27f, .20f, 1f));
            for (int i = 0; i < 16; i++) dust.Add(Part("air_dust0", 0f, 0f));
            hand = Part("seatSister", 0f, 136f);
            SoundHost.Hush(.4f, 3f);
        }

        public override void Play(float t)
        {
            // Two strokes of the cloth, and no more.
            To(hand, -5f + 5f * Mathf.Cos(Mathf.Min(t, 1.2f) / .6f * Mathf.PI * 2f), 136f);
            sun.Alpha = .72f + .12f * Wave(t, 6f);
            for (int i = 0; i < dust.Count; i++)
            {
                float k = Mathf.Repeat(i * .618f + t * .035f, 1f);
                dust[i].At(430f - 300f * k + 8f * Mathf.Sin(t * .7f + i), 110f + 170f * k + (i % 5 - 2) * 13f + 5f * Mathf.Sin(t * .5f + i * 2f));
                dust[i].Tone = new Color(1f, .96f, .80f, Mathf.Clamp01(Mathf.Min(k, 1f - k) * 4f) * .7f);
            }
        }
    }

    /// <summary>The pan on Brine's scales, in a town without blue. The colour comes back from the dent outwards, and the dent is where it was.</summary>
    internal sealed class PanScene : SeatScene
    {
        private Actor blue, shine;

        public PanScene() : base(3.4f, (PearlWords.You, "The blue is back, and what I looked for first was the dent. I wanted to be sure it was the same pan.")) { }

        protected override void Lay()
        {
            Part("seatScale", 0f, 0f);
            blue = Part("seatPan", 116f, 100f);
            if (PearlLights.Dawn is { } dawn && blue.Image.sprite)
            {
                var part = blue.Image.sprite.rect;
                var own = new Material(dawn);
                own.SetVector("_Area", new Vector4(part.x, part.y, part.width, part.height));
                own.SetVector("_From", new Vector4(215f, 86f));             // the dent
                own.SetFloat("_Reach", -60f);
                blue.Image.material = own;
            }
            shine = Glow(331f, 234f, .5f, new Color(.30f, .46f, .80f, 1f));
            for (int i = 0; i < 3; i++) Noise(1f + i * .62f, "pearl_note", .55f, .8f + .2f * i);
        }

        public override void Play(float t)
        {
            float k = Soft(t, .9f, 3.6f);
            if (blue.Image.material.HasProperty("_Reach")) Reach(blue, -60f + 560f * k);
            else blue.Alpha = k;
            shine.Size = .5f + 4.6f * k;
            shine.Alpha = .8f * Mathf.Clamp01(Mathf.Min(k * 8f, (1f - k) * 2.2f));
        }
    }

    /// <summary>The old bakery, seen from the same corner on the first morning of either ending. Mother Cowrie is only heard: the bread is what one looks at.</summary>
    internal sealed class BakeryScene : SeatScene
    {
        private readonly bool warm;
        private Actor room, cloth, fire, glow;
        private readonly List<Actor> flour = new();

        public BakeryScene(bool warm) : base(1.7f, warm
            ? new[] { ("cowrie", "The bread came out a little crooked today."), (PearlWords.You, "Is the oven leaning?"), ("cowrie", "The whole street is. She turned over last night. I was so glad that I forgot to turn the loaves.") }
            : new[] { ("cowrie", "Shut the door, would you? The wind reaches all the way to the oven."), (PearlWords.You, "And whoever is still outside?"), ("cowrie", "I have hung up a bell. When I hear it, I will come and open.") }) => this.warm = warm;

        protected override void Lay()
        {
            room = Part(warm ? "seatWarm" : "seatCold", 0f, 0f);
            glow = Glow(114f, 236f, warm ? 4.4f : 2f, warm ? new Color(.42f, .24f, .10f, 1f) : new Color(.34f, .14f, .06f, 1f));
            fire = Part(warm ? "seatFire" : "seatEmber", 54f, 178f, 4);
            for (int i = 0; i < 14; i++) flour.Add(Part("air_dust0", 0f, 0f));
            cloth = warm ? Part("seatClothStill", 194f, 78f) : Part("seatCloth", 194f, 78f, 4);
            Noise(.7f, warm ? "seat_timber" : "seat_draught", 1f);
            if (!warm) Noise(6.4f, "seat_draught", .6f, .94f);
        }

        public override void Play(float t)
        {
            // Where she still sleeps below, the shop goes down a little and comes up again; the bars hide its edges.
            float down = warm ? Mathf.Round(2f * Mathf.Sin(Mathf.Clamp01((t - .7f) / 2.1f) * Mathf.PI)) : 0f;
            To(room, 0f, down);
            To(fire.Frame(t * (warm ? 7f : 4f)), 54f, 178f + down);
            To(warm ? cloth : cloth.Frame(t * 6f), 194f, 78f + down);
            glow.At(114f, 236f + down);
            glow.Alpha = (warm ? .74f : .5f) + .16f * Mathf.PerlinNoise(t * 3f, 2f);
            for (int i = 0; i < flour.Count; i++)
            {
                float k = Mathf.Repeat(i * .618f + t * (warm ? .04f : .16f), 1f);
                if (warm) flour[i].At(120f + i * 31f + 7f * Mathf.Sin(t * .6f + i), 280f - 190f * k);
                else flour[i].At(390f - 330f * k, 150f + i * 9f + 16f * Mathf.Sin(k * 5f + i));
                flour[i].Tone = new Color(1f, .97f, .88f, Mathf.Clamp01(Mathf.Min(k, 1f - k) * 5f) * (warm ? .45f : .65f));
            }
        }
    }
}
