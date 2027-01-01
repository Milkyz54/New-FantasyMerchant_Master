using System.Collections.Generic;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.Sounds;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Pawprint
{
    /// <summary>
    /// The Empty Seat in Pawprint Harbor: a shop that is paid with a lap, the cloth under a bowl, two pairs of feet over the edge of a crate, and what each of the
    /// four answers looks like from near by. They stand between talks that were there before; they give nothing, decide nothing, and nothing of them is saved.
    /// </summary>
    public static class PawSeat
    {
        public const string Shop = "paw_seat_shop", Cloth = "paw_seat_cloth", Crate = "paw_seat_crate", Paper = "paw_seat_paper", Lap = "paw_seat_lap", Joke = "paw_seat_joke", Bowl = "paw_seat_bowl";
        public static readonly string[] All = { Shop, Cloth, Crate, Paper, Lap, Joke, Bowl };

        private static PawLog paused;

        internal static PearlScene Of(string id) => id switch
        {
            Shop => new LapShopScene(), Cloth => new FoldScene(), Crate => new CrateScene(), Paper => new PaperScene(), Lap => new JournalScene(), Joke => new JokeScene(), Bowl => new BowlScene(), _ => null,
        };

        /// <summary>The question was put off tonight: Oar has something to tell on the way back.</summary>
        public static void PutOff(PawLog log) => paused = log;

        /// <summary>True once, for the first crossing home after that.</summary>
        public static bool Tells(PawLog log)
        {
            bool now = ReferenceEquals(paused, log) && log.at == "later";
            paused = null;
            return now;
        }
    }

    /// <summary>Pictures that lie on others and throw a shadow on them.</summary>
    internal abstract class PawSeatScene : SeatScene
    {
        private static readonly Color Dark = new(.12f, .05f, .18f, .42f);
        private readonly List<(Actor Shade, Actor One, float X, float Y)> shades = new();

        protected PawSeatScene(float quiet, params (string Who, string Words)[] says) : base(quiet, says) { }

        /// <summary>A layer with its shadow, which falls that far.</summary>
        protected Actor Lies(string art, float left, float top, float x, float y, int many = 0)
        {
            var shade = Part(art, left, top, many);
            shade.Tone = Dark;
            var one = Part(art, left, top, many);
            shades.Add((shade, one, x, y));
            return one;
        }

        /// <summary>The upper or the lower part of a picture once more, for what is to go behind it.</summary>
        protected Actor Strip(string art, int top, int high)
        {
            var whole = TaleArt.Get(art);
            if (!whole) return Part(art, 0f, 0f);
            var part = whole.rect;
            var strip = Sprite.Create(whole.texture, new Rect(part.x, part.yMax - top - high, part.width, high), Vector2.one * .5f, whole.pixelsPerUnit, 0, SpriteMeshType.FullRect);
            return To(Own(art, new[] { strip }, 0f, 0f, whole.pixelsPerUnit / WorldArt.PixelsPerUnit), 0f, top);
        }

        /// <summary>What rises from the great pot behind the window.</summary>
        protected sealed class PotSteam
        {
            private readonly List<Actor> clouds = new();
            private readonly float x, y;

            public PotSteam(PawSeatScene scene, float x, float y)
            {
                (this.x, this.y) = (x, y);
                for (int i = 0; i < 5; i++) clouds.Add(scene.Glow(x, y, .5f, Color.clear));
            }

            public void Play(float t)
            {
                for (int i = 0; i < clouds.Count; i++)
                {
                    float k = Mathf.Repeat(t * .22f + i / (float)clouds.Count, 1f);
                    clouds[i].At(x - 14f + i * 7f + 6f * Mathf.Sin(t * .9f + i * 2f), y - 58f * k);
                    clouds[i].Size = .35f + .5f * k;
                    clouds[i].Tone = new Color(.34f, .24f, .14f, 1f) * Mathf.Clamp01(Mathf.Min(k * 5f, (1f - k) * 1.6f));
                }
            }
        }

        protected static void Move(Actor one, float left, float top) => To(one, Mathf.Round(left), Mathf.Round(top));

        public sealed override void Play(float t)
        {
            Tell(t);
            foreach (var (shade, one, x, y) in shades)
            {
                shade.Image.sprite = one.Image.sprite;
                shade.Image.enabled = one.Image.enabled;
                shade.Image.rectTransform.anchoredPosition = one.Image.rectTransform.anchoredPosition + new Vector2(x, -y);
            }
        }

        protected abstract void Tell(float t);
    }

    /// <summary>What two scenes on the lap of the hero have in common: the street before the smallest shop, the hero's own trousers or skirt, and somebody who leans on them.</summary>
    internal abstract class OnTheLap : PawSeatScene
    {
        protected Actor Kitten;

        protected OnTheLap(params (string Who, string Words)[] says) : base(2.0f, says) { }

        protected override void Lay()
        {
            Part("pawLap", 0f, 0f);
            var look = MerchantLook.Current;
            Lies(look.Lady ? "pawSkirt" : "pawKnees", 0f, 0f, -6f, 5f).Tone = Worn(MerchantLook.Swatch(MerchantLook.Dye.Trousers, look.Trousers));
        }

        /// <summary>The picture is painted in greys, so the colour that is laid over it has to be a little lighter than the cloth is meant to be.</summary>
        internal static Color Worn(Color cloth)
        {
            float most = Mathf.Max(cloth.r, cloth.g, cloth.b, .01f), up = Mathf.Min(1.32f, 1f / most);
            return new Color(cloth.r * up, cloth.g * up, cloth.b * up, 1f);
        }
    }

    /// <summary>The kitten sells the seat beside him and is asleep on his customer before anybody has paid.</summary>
    internal sealed class LapShopScene : OnTheLap
    {
        private float opens, shuts;

        public LapShopScene() : base(
            (PearlWords.You, "If this were my shop, the customers would all have got up and left."),
            (PearlWords.You, "Here the one who sells fell asleep first, and now I am the one who does not dare to get up."),
            (PawPeople.Kitten, "Don’t move."),
            (PearlWords.You, "Oh. You are awake?"),
            (PawPeople.Kitten, "The shop is asleep. Its owner is still watching the money."),
            (PearlWords.You, "I have only just learned that I am the money.")) { }

        protected override void Lay()
        {
            base.Lay();
            (opens, shuts) = (Lines[2].From - .25f, Lines[5].From + .4f);
            Kitten = Lies("pawKitten", 246f, 88f, -5f, 6f, 4);
            for (float t = .5f; t < opens - 1f; t += 2.4f) Noise(t, "seat_breath", .9f);
            Noise(shuts + .6f, "seat_breath", .8f);
        }

        protected override void Tell(float t) => Kitten.Frame(t < .9f || t >= opens && t < shuts ? 2f : Breath(t));

        internal static float Breath(float t) => Mathf.Repeat(t, 2.4f) is > .5f and < 1.5f ? 1f : 0f;
    }

    /// <summary>The stamp has been put into the journal, the journal lies on the lap, and there is not much of the lap left.</summary>
    internal sealed class JournalScene : OnTheLap
    {
        private Actor book;

        public JournalScene() : base((PearlWords.You, "I put the journal on my lap. The owner of the shop squeezed in beside me, and I had to move it a little further.")) { }

        protected override void Lay()
        {
            base.Lay();
            book = Lies("pawBook", 142f, 160f, -4f, 6f);
            Kitten = Lies("pawKitten", 246f, 88f, -5f, 6f, 4);
            Noise(.3f, "seat_book", 1f);
            Noise(1.9f, "seat_cloth", .7f, 1.1f);
        }

        protected override void Tell(float t)
        {
            float k = Soft(t, 1.6f, 2.6f);
            Move(Kitten.Frame(t < 5.2f ? 3f : LapShopScene.Breath(t)), 246f + 46f * (1f - k), 88f);
            Move(book, 142f - 30f * Soft(t, 1.9f, 2.8f), 160f + 6f * Soft(t, 1.9f, 2.8f));
        }
    }

    /// <summary>At the height of the table: the cloth with a corner that would not go in, and the paw of Kettle, which waits with the bowl.</summary>
    internal sealed class FoldScene : PawSeatScene
    {
        private Actor cloth, bowl, arm;
        private PotSteam steam;

        public FoldScene() : base(2.6f, (PearlWords.You, "How many folds make it right?"), (PawPeople.Kettle, "Yesterday it was three."), (PearlWords.You, "And today?"), (PawPeople.Kettle, "Wait until he has put his paws down.")) { }

        protected override void Lay()
        {
            Part("pawTable", 0f, 0f);
            steam = new PotSteam(this, 486f, 176f);
            cloth = Lies("pawCloth", 78f, 144f, 0f, 3f);
            bowl = Lies("pawBowl0", 372f, 138f, 5f, 3f);
            arm = Lies("pawKettle", 338f, -8f, -4f, 7f);
            Noise(.3f, "seat_cloth", 1f);
        }

        protected override void Tell(float t)
        {
            Move(cloth, 92f - 14f * Soft(t, .3f, 1.3f), 144f);
            // She brings the bowl, and a hand's breadth before the cloth she stops.
            float near = 150f * (1f - Soft(t, .9f, 2.3f)), waits = t > 2.4f ? Mathf.Round(.6f * Wave(t, 3.2f)) : 0f;
            Move(bowl, 372f + near, 138f + waits);
            Move(arm, 338f + near, -8f + waits);
            steam.Play(t);
        }
    }

    /// <summary>In the dream, on the crate under the ninth bell. Two sit there, and one of them has a leg that has gone to sleep.</summary>
    internal sealed class CrateScene : PawSeatScene
    {
        private Actor toes, boots, moon;
        private float moves, laughs;

        public CrateScene() : base(1.6f,
            (PawPeople.Small, "I used to think that if somebody got up first, the boat would not come back."),
            (PearlWords.You, "May I move a little?"),
            (PawPeople.Small, "Are you leaving?"),
            (PearlWords.You, "No. My leg has gone to sleep."),
            (PawPeople.Small, "…So has mine.")) { }

        protected override void Lay()
        {
            Part("pawPerch", 0f, 0f);
            moon = Glow(596f, 210f, 1.9f, new Color(.26f, .22f, .18f, 1f));
            toes = Lies("pawToes", 82f, 62f, 5f, 5f, 3);
            boots = Lies("pawBoots", 316f, 58f, 6f, 6f, 3);
            Strip("pawPerch", 0, 66);
            (moves, laughs) = (Lines[3].From, Lines[4].To - .5f);
            Noise(.2f, "paw_water", .4f);
            Noise(laughs, "seat_laugh", 1f);
        }

        protected override void Tell(float t)
        {
            boots.Frame(t < moves ? 0f : t < moves + 2.2f ? 1.5f + .9f * Mathf.Sin((t - moves) * 5f) : 1f);
            // Hers hang quietly until she has said it; then the toes move, first of one foot and then of the other.
            toes.Frame(t < Lines[4].From + .3f ? 0f : 1f + Mathf.Repeat((t - Lines[4].From) * 2.2f, 2f));
            moon.Alpha = .8f + .15f * Wave(t, 3.4f);
        }
    }

    /// <summary>One print has gone over its line. The paper is moved to where the foot is, and nobody is asked to move the foot.</summary>
    internal sealed class PaperScene : PawSeatScene
    {
        private Actor sheet, arm;
        private float goes;

        public PaperScene() : base(1.4f, (PawPeople.Tansy, "One of the prints has gone over the line."), (PearlWords.You, "Shall I get a cloth?"), (PawPeople.Tansy, "No need. I will move the paper to where his foot is.")) { }
        public override float Seconds => base.Seconds + 1.6f;

        protected override void Lay()
        {
            Part("pawQuay", 0f, 0f);
            sheet = Lies("pawSheet", 120f, 62f, 5f, 6f);
            arm = Lies("pawTansy", -70f, 142f, -4f, 8f);
            Lies("pawFoot", 452f, -67f, -6f, 9f);
            Noise(goes = Lines[2].To - .6f, "seat_slide", 1f);
        }

        protected override void Tell(float t)
        {
            float k = Soft(t, goes, goes + 1f), comes = Soft(t, .2f, 1.2f);
            Move(sheet, 120f + 34f * k, 62f);
            Move(arm, -70f - 60f * (1f - comes) + 34f * k, 142f + 24f * (1f - comes));
        }
    }

    /// <summary>On the way home on an evening without an answer. He rows facing the one he takes across, as always; only the bow is out of the fog.</summary>
    internal sealed class JokeScene : PawTold
    {
        private const float Stroke = 1.7f;
        private readonly List<(Actor One, float X, float Y)> fog = new();
        private Actor boat;
        public override float Seconds => 11.6f;

        public JokeScene()
        {
            Say(1.8f, 5.0f, PearlWords.You, "Shall I help you to find the way back?");
            Say(5.2f, 10.9f, PawPeople.Oar, "Looking at my face will do. I am going to tell you a joke, and I want to know whether it really is one.");
        }

        protected override void Lay()
        {
            Back("Paw_Crossing");                       // just as wide as the stage: it stands still, the boat and the fog move
            boat = Paint("pu_rower", 320f, 292f, 2f);
            var dice = new System.Random(6);
            for (int i = 0; i < 18; i++)
            {
                float x = 30f + i % 6 * 116f + 40f * (float)dice.NextDouble(), y = 112f + i / 6 * 74f + 26f * (float)dice.NextDouble();
                if (Mathf.Abs(x - 320f) < 150f && y > 150f) x += x < 320f ? -170f : 170f;
                fog.Add((Fog(x, y, 4.2f + 2f * (float)dice.NextDouble()), x, y));
            }
            Noise(Stroke * .5f, "paw_oars", .8f);
        }

        public override void Play(float t)
        {
            float pull = Mathf.Repeat(t / Stroke, 1f);
            boat.Frame(pull < .5f ? 0f : 1f).At(320f, 292f + Mathf.Round(2f * Mathf.Sin(t * 1.3f)));
            foreach (var (one, x, y) in fog)
            {
                one.At(x + 12f * Mathf.Sin(t * .22f + x), y);
                one.Tone = new Color(.74f, .74f, .88f, .52f);
            }
        }
    }

    /// <summary>Nothing is said here: the ear of the bowl goes from the left to the middle, and it is not Kettle who turns it.</summary>
    internal sealed class BowlScene : PawSeatScene
    {
        private Actor guest, bowl, left, right;
        private PotSteam steam;
        public BowlScene() : base(0f) { }
        public override float Seconds => 5.2f;

        protected override void Lay()
        {
            Part("pawTable", 0f, 0f);
            steam = new PotSteam(this, 486f, 176f);
            guest = Part("pawGuest", 130f, 0f, 3);
            Strip("pawTable", 232, 128);
            Lies("pawCloth", 60f, 144f, 0f, 3f);
            bowl = Lies("pawBowl", 150f, 100f, 0f, 3f, 3);
            left = Lies("pawMitt0", 154f, 130f, 2f, 3f);
            right = Lies("pawMitt1", 276f, 138f, -2f, 3f);
            Noise(1.3f, "seat_cloth", .7f, 1.12f);
        }

        protected override void Tell(float t)
        {
            float k = Soft(t, 1.2f, 2.3f), x = 150f + 14f * k;
            Move(bowl.Frame(k < .34f ? 0f : k < .8f ? 1f : 2f), x, 100f);
            Move(left, x + 4f + 10f * k, 130f + 8f * k);
            // The other paw comes when the bowl is almost where it should be.
            float too = Soft(t, 1.9f, 2.5f);
            right.Shown = too > .02f;
            Move(right, x + 112f + 18f * (1f - too), 138f + 30f * (1f - too));
            guest.Frame(t < 2.9f ? 0f : t < 3.9f ? 1f : 2f);
            steam.Play(t);
        }
    }
}
