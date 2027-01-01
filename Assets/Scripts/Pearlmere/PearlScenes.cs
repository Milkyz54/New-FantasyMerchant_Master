using System.Collections.Generic;
using FantasyMerchant.Hero;
using FantasyMerchant.Sea;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Pearlmere
{
    // The scenes themselves. x and y are dots of the stage from its upper left corner; the bars cover the uppermost 25 and the lowest 44 of them.

    /// <summary>Mermaid Shoal under the moon: she sings, and somebody at the rail sings the other part.</summary>
    internal sealed class SongScene : PearlScene
    {
        private Actor shoal, singer, rail, hero, light, warm;
        private readonly List<(Actor Note, float Start, bool Back)> notes = new();
        public override float Seconds => 11f;

        protected override void Lay()
        {
            Put("pv_eve", 320f, 360f);
            warm = Glow(452f, 96f, 5f, new Color(.30f, .24f, .16f, 1f));
            shoal = Put("pv_shoal", 430f, 268f);
            light = Glow(430f, 172f, 2.6f, new Color(.18f, .40f, .44f, 1f));
            singer = Put("mer_nerissa", 430f, 196f);
            singer.Flip = true;
            rail = Put("pv_rail", 0f, 322f);
            string back = "sunset_" + HeroStatsAndRingsRules.ActiveId;
            var near = SeaArt.Get(back);
            hero = near ? Own("Hero", new[] { near }, 120f, 312f) : Hero("_back", 120f, 312f, 2f);
            for (int i = 0; i < 12; i++) notes.Add((Put("i_note" + i % 3, 0f, 0f), .4f + i * .72f, i % 4 is 1 or 3 && i > 3));
            Say(5.6f, 10.4f, "nerissa", PearlWords.WhoTaught);
            Piece(.1f, "pearl_song");
        }

        public override void Play(float t)
        {
            float swell = Mathf.Round(Wave(t, 5.2f) * 2f);
            shoal.At(430f - t * .8f, 268f);
            singer.Frame(t * 5f).At(430f - t * .8f, 196f);
            rail.At(-6f + t * .7f, 322f + swell);
            hero.At(120f + t * .7f, 313f + swell);
            light.Alpha = .55f + .25f * Wave(t, 2.9f);
            light.At(430f - t * .8f, 172f);
            warm.Alpha = .8f + .1f * Wave(t, 4f);
            foreach (var (note, start, back) in notes)
            {
                float k = (t - start) / 3.1f;
                note.Shown = k is > 0f and < 1f;
                Vector2 a = new(412f, 168f), b = new(150f, 236f);
                if (back) (a, b) = (b, a);
                k = Mathf.Clamp01(k);
                note.At(Mathf.Lerp(a.x, b.x, k), Mathf.Lerp(a.y, b.y, k) - 74f * Mathf.Sin(k * Mathf.PI) + 5f * Mathf.Sin(k * 14f + start));
                note.Alpha = Mathf.Clamp01(Mathf.Min(k * 6f, (1f - k) * 5f));
            }
        }
    }

    /// <summary>Hand in hand from the evening down to the drowned street.</summary>
    internal sealed class DiveScene : PearlScene
    {
        private const float Down = 11f, Street = 11.6f;
        private Actor deep, far, she, hero, manta, turtle, street, sheWalks, heroWalks, lamp, halo;
        private Bubbles bubbles;
        private readonly List<School> schools = new();
        private School over;
        private readonly List<(Actor One, float X, float Y)> jellies = new();
        private UnityEngine.UI.Image dark;
        private readonly List<Actor> first = new(), second = new();
        public override float Seconds => 22.5f;

        internal static Sprite Deep()
        {
            var sheet = Resources.Load<Texture2D>("PixelArt/Pearl_Deep");
            return sheet ? Sprite.Create(sheet, new Rect(0, 0, sheet.width, sheet.height), new Vector2(0f, 1f), WorldArt.PixelsPerUnit, 0, SpriteMeshType.FullRect) : null;
        }

        protected override void Lay()
        {
            deep = Own("Deep", new[] { Deep() }, 0f, 0f);
            far = Put("pv_far_dim", 320f, 600f);
            manta = Put("s_manta", 700f, 0f);
            for (int i = 0; i < 5; i++) schools.Add(new School(this, i, 7 + i % 3, 180f + i * 50f, i % 2 == 0 ? -120f : 660f, i % 2 == 0 ? 46f : -52f, 11 + i));
            turtle = Put("s_turtle", -60f, 0f);
            for (int i = 0; i < 6; i++) jellies.Add((Put("s_jelly" + i % 3, 0f, 0f), 60f + i * 104f, 930f + i % 3 * 70f));
            halo = Glow(320f, 150f, 3f, new Color(.16f, .30f, .32f, 1f));
            she = Put("mer_nerissa", 296f, 160f);
            hero = Hero("", 340f, 164f);
            bubbles = new Bubbles(this, 44, 0f, 640f, 4);
            street = Put("pv_street", 0f, 360f);
            over = new School(this, 1, 9, 96f, -140f, 38f, 5);
            lamp = Glow(320f, 270f, 2.4f, new Color(.34f, .30f, .18f, 1f));
            sheWalks = Put("mer_nerissa", 0f, 0f);
            heroWalks = Hero("_walk", 0f, 0f);
            dark = Cover(Color.black);
            Say(1.4f, 5.6f, "", PearlWords.Breathe);
            Say(7f, 11f, "", PearlWords.Sleeping);
            Say(14.2f, 20.6f, "nerissa", PearlWords.Dust);
            Piece(.1f, "pearl_dive");
            Noise(.1f, "splash", .9f, .8f);
            Noise(1f, "bubbles", .8f);
            Noise(4.4f, "bubbles", .5f, .8f);
        }

        public override void Play(float t)
        {
            bool below = t >= Street;
            float sunk = Soft(t, .4f, Down) * 1080f;
            foreach (var one in new[] { deep, far, she, hero, manta, turtle, halo }) one.Shown = !below;
            foreach (var (one, _, _) in jellies) one.Shown = !below;
            foreach (var one in new[] { street, lamp, sheWalks, heroWalks }) one.Shown = below;
            if (!below)
            {
                deep.At(0f, -sunk);
                far.At(320f, 1080f + 344f - sunk);
                float bob = Wave(t, 3.1f) * 4f, k = Soft(t, 0f, 1.6f);
                she.Turn = 6f * Wave(t, 4.3f);
                hero.Turn = -5f * Wave(t, 3.7f, .2f);
                she.Frame(t * 7f).At(297f, Mathf.Lerp(40f, 176f, k) + bob);
                hero.At(339f, Mathf.Lerp(30f, 178f, k) + bob * .7f);
                halo.At(320f, 152f + bob);
                halo.Alpha = Soft(t, 5f, 9f);
                manta.Flip = true;
                manta.Frame(t * 4f).At(720f - (t - 3.4f) * 118f, 640f - sunk * .82f + 12f * Wave(t, 5f));
                turtle.Frame(t * 3f).At(-70f + (t - 5.6f) * 60f, 860f - sunk * .8f);
                for (int i = 0; i < jellies.Count; i++) jellies[i].One.Frame(t * 4f + i).At(jellies[i].X + 6f * Wave(t, 6f, i * .3f), jellies[i].Y - sunk * .86f + 8f * Wave(t, 3f, i * .2f));
            }
            for (int i = 0; i < schools.Count; i++) schools[i].Play(below ? -99f : t, i * 170f - sunk * .9f);
            bubbles.Play(t, below ? .6f : 2.4f);
            over.Play(below ? t - Street : -99f);
            if (below)
            {
                float s = t - Street, pan = Mathf.Lerp(0f, 300f, Soft(s, .2f, 10.6f));
                street.At(480f - pan, 360f);
                // Along the houses, slower where the bakery is.
                float way = 180f + 150f * Soft(s, 0f, 5f) + 60f * Soft(s, 8f, 11f);
                sheWalks.Turn = 3f * Wave(t, 3f);
                sheWalks.Frame(t * 6f).At(way + 46f, 300f + 3f * Wave(t, 2.3f));
                heroWalks.Frame(s is > 5f and < 8f ? 0f : t * 8f).At(way, 304f);
                lamp.At(way + 40f, 274f);
                lamp.Alpha = .8f + .1f * Wave(t, 2f);
            }
            float shade = Mathf.Min(1f, Mathf.Max(0f, 1f - Mathf.Abs(t - Street) / .7f));
            dark.color = new Color(.02f, .05f, .10f, shade);
        }
    }

    /// <summary>The Stair of Air, down or up: the same way, for those who know it.</summary>
    internal sealed class StairScene : PearlScene
    {
        private readonly bool down;
        private Actor deep, she, hero;
        private readonly List<Actor> air = new();
        private Bubbles bubbles;
        public override float Seconds => 3.6f;

        public StairScene(bool down) => this.down = down;

        protected override void Lay()
        {
            deep = Own("Deep", new[] { DiveScene.Deep() }, 0f, 0f);
            for (int i = 0; i < 4; i++) air.Add(Put("p_air", 320f, 0f));
            she = Put("mer_nerissa", 296f, 160f);
            hero = Hero("", 340f, 164f);
            bubbles = new Bubbles(this, 40, 60f, 580f, 9);
            Noise(.1f, "bubbles", .9f, down ? .9f : 1.15f);
            Noise(down ? .1f : 3f, "splash", .7f, .9f);
        }

        public override void Play(float t)
        {
            float k = Soft(t, 0f, Seconds), sunk = (down ? k : 1f - k) * 1080f, bob = Wave(t, 1.9f) * 4f;
            deep.At(0f, -sunk);
            for (int i = 0; i < air.Count; i++) air[i].Frame(t * 9f + i).At(320f, 210f + i * 170f - Mathf.Repeat(t * 130f, 170f));
            she.Turn = 5f * Wave(t, 2.7f);
            she.Frame(t * 8f).At(298f, 190f + bob);
            hero.At(340f, 192f - bob);
            bubbles.Play(t, down ? 5f : 2f);
        }
    }

    /// <summary>The Sea Gate opens after four hundred years, and the city behind it lights its windows, from the near ones to the palace.</summary>
    internal sealed class GateScene : PearlScene
    {
        private Actor night, day, farDim, farLit, palaceDim, palaceLit, midDim, midLit, nearDim, nearLit, shut, arch, open, beam, crown, she, hero, manta;
        private readonly List<School> schools = new();
        private readonly List<(Actor One, Actor Light, float X, float Start)> lanterns = new();
        private readonly List<Actor> shafts = new();
        private Bubbles bubbles;
        public override float Seconds => 20f;

        protected override void Lay()
        {
            night = Put("pv_night", 320f, 360f);
            day = Put("pv_water", 320f, 360f);
            for (int i = 0; i < 5; i++)
            {
                var ray = Own("Ray", new[] { PearlLights.Shaft }, 60f + i * 130f, 0f, 1.6f);
                ray.Image.material = PearlLights.Added;
                ray.Turn = 9f - i * 4f;
                shafts.Add(ray);
            }
            farDim = Put("pv_far_dim", 320f, 0f);
            farLit = Dawn("pv_far_lit", 320f, 0f, new Vector2(450f, 60f));
            schools.Add(new School(this, 0, 10, 92f, -180f, 40f, 21));
            palaceDim = Put("pv_palace_dim", 320f, 0f);
            crown = Glow(320f, 120f, 5.4f, new Color(.40f, .28f, .20f, 1f));
            palaceLit = Dawn("pv_palace_lit", 320f, 0f, new Vector2(200f, 0f));
            manta = Put("s_manta", 0f, 0f);
            schools.Add(new School(this, 2, 9, 150f, 700f, -46f, 22));
            midDim = Put("pv_mid_dim", 320f, 0f);
            midLit = Dawn("pv_mid_lit", 320f, 0f, new Vector2(500f, 20f));
            for (int i = 0; i < 9; i++)
            {
                var light = Glow(0f, 0f, 1.2f, new Color(.30f, .22f, .34f, 1f));
                lanterns.Add((Put("s_jelly" + i % 3, 0f, 0f), light, 44f + i * 69f + i * 29 % 17, 9.4f + i * 5 % 9 * .42f));
            }
            nearDim = Put("pv_near_dim", 320f, 0f);
            nearLit = Dawn("pv_near_lit", 320f, 0f, new Vector2(550f, 20f));
            schools.Add(new School(this, 4, 8, 210f, -160f, 58f, 23));
            beam = Glow(320f, 230f, 1f, new Color(.42f, .52f, .48f, 1f));
            shut = Put("h_gate", 320f, 318f);
            arch = Put("h_gate_arch", 320f, 318f);
            open = Put("h_gate_open", 320f, 318f);
            she = Put("mer_nerissa", 296f, 316f);
            hero = Hero("_back", 340f, 318f);
            bubbles = new Bubbles(this, 26, 0f, 640f, 6);
            Title = (12.4f, 19.6f, PearlWords.City, 196f);
            Say(13.6f, 19f, "puff", PearlWords.Announced);
            Piece(.1f, "pearl_gate");
            Noise(1.7f, "gate", 1f, .62f);
            Noise(2.3f, "gate", .8f, .5f);
            Noise(2.6f, "bubbles", .8f, .7f);
        }

        public override void Play(float t)
        {
            float into = Soft(t, 3f, 5.4f), rise = Soft(t, 10.2f, 17f);
            day.Alpha = .22f + .5f * Soft(t, 9f, 13f);
            for (int i = 0; i < shafts.Count; i++)
            {
                shafts[i].Tone = new Color(.34f, .62f, .60f, (.10f + .06f * Wave(t, 5f + i, i * .3f)) * Soft(t, 9.6f, 13f) * 3f);
                shafts[i].At(60f + i * 130f + 10f * Wave(t, 11f, i * .2f), -10f);
            }
            float deeper = 26f * (1f - into);           // before one is through, the city is a little farther away
            void Lay(Actor dim, Actor lit, float y, float lift) { dim.At(320f, y + deeper * lift + rise * 46f * lift); lit.At(320f, y + deeper * lift + rise * 46f * lift); }
            Lay(farDim, farLit, 296f, .55f);
            Lay(palaceDim, palaceLit, 306f, .9f);
            Lay(midDim, midLit, 322f, 1.2f);
            Lay(nearDim, nearLit, 372f, 1.8f);
            Reach(nearLit, -60f + 760f * Soft(t, 5f, 7.6f));
            Reach(midLit, -60f + 720f * Soft(t, 6.6f, 9f));
            Reach(farLit, -60f + 680f * Soft(t, 7.6f, 10f));
            Reach(palaceLit, -60f + 700f * Soft(t, 9f, 11.4f));
            crown.At(320f, 118f + rise * 40f);
            crown.Alpha = Soft(t, 10f, 12f) * (.85f + .1f * Wave(t, 3.4f));
            manta.Flip = true;
            manta.Frame(t * 4f).At(760f - (t - 10.5f) * 84f, 96f + 12f * Wave(t, 5f));
            schools[0].Play(t - 7f);
            schools[1].Play(t - 9.4f, 10f * Wave(t, 6f));
            schools[2].Play(t - 11f);
            foreach (var (one, light, x, start) in lanterns)
            {
                float k = Mathf.Max(0f, t - start), y = 400f - k * 27f;
                one.Frame(t * 4f + x).At(x + 7f * Mathf.Sin(t * .9f + x), y);
                light.At(x + 7f * Mathf.Sin(t * .9f + x), y - 8f);
                light.Alpha = Mathf.Clamp01(k);
            }
            bool isOpen = t > 2.2f;
            float size = 1f + 3.2f * into * into, gone = 1f - Soft(t, 4.4f, 5.3f), y0 = 318f + 230f * into * into;
            shut.Shown = !isOpen;
            foreach (var part in new[] { arch, open })
            {
                part.Shown = isOpen && gone > 0f;
                part.Size = size;
                part.At(320f, y0);
                part.Alpha = gone;
            }
            beam.Size = 1f + 6f * Soft(t, 2.2f, 4f);
            beam.Alpha = Soft(t, 2.2f, 3f) * (1f - Soft(t, 4f, 6f));
            beam.At(320f, 236f);
            // They go in through the gate, and are small in the street behind it afterwards.
            float walk = Soft(t, 2.6f, 4.4f), after = Soft(t, 5f, 6f);
            bool inside = t > 5f;
            she.Alpha = hero.Alpha = inside ? after : 1f - Soft(t, 4.1f, 4.5f);
            float feet = inside ? 312f + rise * 82f : 318f - 34f * walk;
            she.Frame(t * 6f).At(inside ? 300f : 296f + 6f * walk, feet - 2f + 2f * Wave(t, 2.6f));
            hero.Frame(!inside && walk is > 0f and < 1f ? t * 8f : 0f).At(inside ? 340f : 340f - 6f * walk, feet);
            bubbles.Play(t);
        }
    }

    /// <summary>What lies under the city opens one eye, and looks at whoever sang.</summary>
    internal sealed class EyeScene : PearlScene
    {
        private readonly List<Actor> eyes = new();
        private Actor light, lune, hero;
        private Bubbles bubbles;
        public override float Seconds => 12f;

        protected override void Lay()
        {
            for (int i = 0; i < 5; i++) eyes.Add(Put("pv_eye" + i, 320f, 360f));
            light = Glow(320f, 190f, 7f, new Color(.10f, .34f, .32f, 1f));
            lune = Put("mer_lune", 292f, 318f);
            hero = Hero("_back", 336f, 320f);
            bubbles = new Bubbles(this, 34, 0f, 640f, 31);
            Say(5f, 10.8f, "lune", PearlWords.ForYou);
            Piece(.1f, "pearl_eye");
            Noise(1.5f, "whale", .9f, .8f);
        }

        public override void Play(float t)
        {
            int n = t < 2f ? 0 : t < 2.6f ? 1 : t < 3.3f ? 2 : t < 4f ? 3 : t < 7.6f ? 4 : t < 7.75f ? 3 : t < 7.9f ? 1 : t < 8.1f ? 2 : t < 8.3f ? 3 : 4;
            float wake = Soft(t, .4f, 4f), shake = t is > 1.6f and < 3.4f ? Mathf.Round(Mathf.Sin(t * 46f)) * ReduceMotion.Shaking : 0f;
            for (int i = 0; i < eyes.Count; i++)
            {
                eyes[i].Shown = i == n;
                eyes[i].Tone = Color.Lerp(new Color(.30f, .38f, .52f), Color.white, wake);
                eyes[i].At(320f, 360f + shake);
            }
            light.Alpha = wake * (.75f + .2f * Wave(t, 4.6f));
            lune.Frame(t * 5f).At(290f, 316f + 2f * Wave(t, 2.8f));
            hero.At(336f, 319f);
            bubbles.Play(t, 1f + 2f * (1f - Soft(t, 3f, 6f)));
        }
    }

    /// <summary>The Queen's desk. The page writes, and nobody holds the pen.</summary>
    internal sealed class PageScene : PearlScene
    {
        private static readonly Color Dry = new(.16f, .18f, .34f), Wet = new(.10f, .10f, .42f);
        private Actor lamp, wet;
        private UnityEngine.UI.Image dusk;
        public override float Seconds => 11f;

        protected override void Lay()
        {
            Put("pv_desk", 320f, 360f);
            lamp = Glow(96f, 150f, 4.4f, new Color(.42f, .27f, .12f, 1f));
            wet = Glow(322f, 212f, 3f, new Color(.10f, .16f, .40f, 1f));
            dusk = Cover(Color.clear);
            Inks.Add((-9f, 99f, 322f, 100f, PearlWords.PaidLaughter, 52, Dry));
            Inks.Add((-9f, 99f, 322f, 150f, PearlWords.PaidBlue, 52, Dry));
            Inks.Add((2.4f, 5.5f, 322f, 212f, PearlWords.NextSister, 52, Wet));
            Say(6f, 10.4f, "maelis", PearlWords.DidNotWrite);
            Piece(.1f, "pearl_page");
            Noise(2.4f, "ink", 1f);
            Noise(3.7f, "ink", 1f, .92f);
        }

        public override void Play(float t)
        {
            lamp.Alpha = .9f + .12f * Mathf.PerlinNoise(t * 4f, 3f) - .25f * Soft(t, 2f, 5f);
            wet.Alpha = Soft(t, 2.4f, 5.4f) * (.7f + .3f * Wave(t, 2.2f));
            dusk.color = new Color(.02f, .04f, .16f, .38f * Soft(t, 1.4f, 5.4f));
        }
    }

    /// <summary>The night on which the lake stood up, as Noland saw it.</summary>
    internal sealed class RiseScene : PearlScene
    {
        private Actor lake, city, crown, noland, pier;
        private readonly List<(Actor One, float Y, float Beat)> fronts = new();
        private readonly List<(Actor One, float X, float Beat)> spray = new();
        private RectTransform above;
        public override float Seconds => 17f;
        private const float Line = 296f;

        protected override void Lay()
        {
            lake = Put("pv_lake", 320f, 360f);
            crown = Glow(330f, 210f, 9f, new Color(.30f, .30f, .26f, 1f));
            // Only what is above the water is seen of it.
            above = PixelUi.Node(Stage, "Above");
            PixelUi.At(above, 0f, 0f, PearlStage.Wide, Line);
            above.gameObject.AddComponent<UnityEngine.UI.RectMask2D>();
            city = Put("pv_rise", 330f, 640f, 1f, above);
            for (int i = 0; i < 46; i++) spray.Add((Put("s_bubble" + (i % 3 + 1), 0f, 0f), 40f + i * 12.8f, i * .37f));
            for (int i = 0; i < 3; i++) fronts.Add((Put("pv_front", 320f, 0f), 350f + i * 22f, i * 1.3f));
            pier = Put("pv_pier", 0f, 322f);
            noland = Own("Noland", WorldArt.Frames("npc_noland"), 150f, 266f);
            // Jun can stand on Amberlake's pier only on a day on which the road out of Plumhollow is open; on any other day Noland waits there alone.
            if (SeaSaveBridge.Owner && FantasyMerchant.Story.DebtSaveBridge.Current(SeaSaveBridge.Owner).Road.Open(SeaSaveBridge.Day))
            {
                Own("Jun", new[] { FantasyMerchant.Plumhollow.PlumArt.Get("hf_jun") }, 105f, 266f);
                Say(1f, 4.3f, "jun", "Listen. The whole lake is ringing.");
            }
            Say(5f, 9.8f, "caspian", "I built the roofs first. I was looking down.");
            Say(10f, 16f, "noland", PearlWords.Stood);
            Piece(.1f, "pearl_rise");
            Noise(1.8f, "crumble", .9f, .6f);
            Noise(3.4f, "splash", 1f, .5f);
            Noise(5.2f, "splash", 1f, .42f);
            Noise(6f, "whale", 1f, .7f);
        }

        public override void Play(float t)
        {
            float up = Soft(t, 3f, 9.4f), stir = Soft(t, 1.6f, 4f) * (1f - Soft(t, 8.6f, 11f));
            float shake = Mathf.Round(Mathf.Sin(t * 41f) * 1.6f * stir) * ReduceMotion.Shaking;
            lake.At(320f, 360f + shake * .5f);
            city.At(330f, Mathf.Lerp(640f, 322f, up) + shake);
            crown.Alpha = up * (.75f + .1f * Wave(t, 4f));
            crown.At(330f, Mathf.Lerp(330f, 170f, up));
            foreach (var (one, y, beat) in fronts)
                one.Frame(t * (1.6f + 3f * stir) + beat).At(320f, y - 16f * stir * (1f + .4f * Mathf.Sin(t * 3f + beat)) + 3f * Mathf.Sin(t * 1.4f + beat));
            foreach (var (one, x, beat) in spray)
            {
                float k = Mathf.Repeat(t * 1.3f + beat, 1f);
                one.At(x + 14f * Mathf.Sin(beat * 9f) * k, Line + 8f - 74f * Mathf.Sin(k * Mathf.PI) * (.5f + .5f * Mathf.Abs(Mathf.Sin(beat * 5f))));
                one.Alpha = stir * (1f - k * .5f);
            }
            pier.At(0f, 322f + shake);
            // He has seen a good deal of water, but this makes him jump.
            float hop = Mathf.Sin(Mathf.Clamp01((t - 4.2f) / .45f) * Mathf.PI) * 12f;
            noland.Frame(t * 2.2f).At(150f, 266f + shake - hop);
        }
    }

    /// <summary>The gate stands open and she goes home. The road behind her is made of light.</summary>
    internal sealed class HomeScene : PearlScene
    {
        private Actor city, whale, halo;
        private readonly List<(Actor One, float At, Vector2 Spot)> road = new();
        private readonly List<(Actor One, float Beat, float Y)> people = new();
        private readonly List<School> schools = new();
        private Bubbles bubbles;
        public override float Seconds => 18f;

        private static Vector2 Way(float t)
        {
            float k = Mathf.Clamp01((t - 1f) / 14f);
            return new Vector2(Mathf.Lerp(960f, -120f, k), 190f - 84f * Mathf.Sin(k * Mathf.PI * .8f) + 6f * Mathf.Sin(t * 1.1f));
        }

        protected override void Lay()
        {
            Put("pv_water", 320f, 360f);
            city = Put("pv_far_lit", 320f, 344f);
            for (int i = 0; i < 54; i++)
            {
                float at = 1.4f + i * .24f;
                Vector2 spot = Way(at) + new Vector2(120f, 10f + 22f * Mathf.Sin(i * 2.4f));
                var one = Glow(spot.x, spot.y, .45f + .35f * Mathf.Abs(Mathf.Sin(i * 1.7f)), i % 3 == 0 ? new Color(.62f, .52f, .26f, 1f) : new Color(.26f, .56f, .58f, 1f));
                road.Add((one, at, spot));
            }
            halo = Glow(0f, 0f, 6f, new Color(.16f, .30f, .30f, 1f));
            whale = Put("pv_fathom", 960f, 190f);
            for (int i = 0; i < 3; i++) schools.Add(new School(this, i + 1, 7, 90f + i * 44f, 700f + i * 60f, -56f, 41 + i));
            string[] crowd = { "murrow", "c1", "pip", "bibb", "cowrie", "maelis", "nerissa", "", "lune", "ottoline", "post", "c4", "galen" };
            for (int i = 0; i < crowd.Length; i++)
            {
                float x = 52f + i * 45f;
                people.Add((crowd[i].Length == 0 ? Hero("_back", x, 0f) : Put("mer_" + crowd[i], x, 0f), i * .7f, 318f + i % 2 * 5f));
            }
            bubbles = new Bubbles(this, 24, 0f, 640f, 8);
            Say(5f, 11f, "", PearlWords.DidNotLookBack);
            Piece(.1f, "pearl_home");
            Noise(.4f, "pearl_bell", 1f);
            Noise(3.4f, "whale", 1f);
            Noise(12f, "whale", .5f, .9f);
        }

        public override void Play(float t)
        {
            Vector2 at = Way(t);
            float far = Soft(t, 6f, 15f);
            whale.Size = 1f - .34f * far;
            whale.Turn = -3f + 5f * Mathf.Sin(t * .5f);
            whale.Frame(t * 3f).At(at.x, at.y);
            halo.At(at.x + 30f, at.y);
            halo.Alpha = .8f;
            foreach (var (one, start, spot) in road)
            {
                float k = Mathf.Clamp01((t - start) / 1.2f);
                one.Shown = k > 0f;
                one.At(spot.x, spot.y + 3f * Mathf.Sin(t * 1.3f + start));
                one.Alpha = k * (.75f + .25f * Mathf.Sin(t * 2.6f + start * 3f)) * (1f - .35f * Soft(t, start + 5f, start + 11f));
            }
            city.At(320f, 344f);
            for (int i = 0; i < schools.Count; i++) schools[i].Play(t - 2f - i * 1.4f, 8f * Wave(t, 5f, i * .3f));
            foreach (var (one, beat, y) in people)
            {
                one.Flip = t * 60f % 1200f < 500f ? false : one.Spot.x > at.x;
                one.Frame(t * 6f + beat).At(one.Spot.x, y - 6f * Mathf.Max(0f, Mathf.Sin(t * 3.4f + beat * 2f)) * Soft(t, 2f, 4f));
            }
            bubbles.Play(t);
        }
    }

    /// <summary>Everybody sings, and this time somebody has asked her.</summary>
    internal sealed class LullabyScene : PearlScene
    {
        private const float Below = 10.6f;
        private readonly List<Actor> eyes = new();
        private readonly List<(Actor One, float Beat, float Y)> people = new();
        private readonly List<(Actor One, float X, float Start)> notes = new();
        private readonly List<(Actor One, Actor Light, float X, float Start)> lanterns = new();
        private readonly List<Actor> town = new();
        private Actor crown, deep;
        private UnityEngine.UI.Image dark;
        public override float Seconds => 18f;

        protected override void Lay()
        {
            town.Add(Put("pv_night", 320f, 360f));
            town.Add(Put("pv_far_lit", 320f, 300f));
            crown = Glow(320f, 150f, 6f, new Color(.40f, .27f, .22f, 1f));
            town.Add(crown);
            town.Add(Put("pv_palace_lit", 320f, 312f));
            town.Add(Put("pv_mid_lit", 320f, 336f));
            for (int i = 0; i < 10; i++)
            {
                var light = Glow(0f, 0f, 1.1f, new Color(.34f, .22f, .32f, 1f));
                lanterns.Add((Put("s_jelly" + i % 3, 0f, 0f), light, 40f + i * 63f, i * 7 % 10 * .5f));
            }
            string[] back = { "c0", "c1", "c2", "c3", "murrow", "dulse", "c4", "c5", "galen", "ottoline" }, front = { "puff", "bibb", "pip", "cowrie", "nerissa", "", "maelis", "lune", "silk", "eelkid", "post" };
            for (int i = 0; i < back.Length; i++) people.Add((Put("mer_" + back[i], 68f + i * 56f, 0f), i * .9f, 294f));
            for (int i = 0; i < front.Length; i++) people.Add((front[i].Length == 0 ? Hero("", 46f + i * 55f, 0f) : Put("mer_" + front[i], 46f + i * 55f, 0f), i * .6f, 320f));
            for (int i = 0; i < 34; i++) notes.Add((Put("i_note" + i % 3, 0f, 0f), 40f + i * 37 % 560, .6f + i * .29f));
            for (int i = 0; i < 4; i++) eyes.Add(Put("pv_eye" + i, 320f, 360f));
            deep = Glow(320f, 190f, 7f, new Color(.12f, .26f, .30f, 1f));
            dark = Cover(Color.black);
            Say(2.6f, 8.8f, "", PearlWords.TenYears);
            Say(12.4f, 17f, "lune", PearlWords.SleepWell);
            Piece(.1f, "pearl_lull");
            Noise(13f, "whale", .6f, .7f);
        }

        public override void Play(float t)
        {
            bool under = t >= Below;
            foreach (var one in town) one.Shown = !under;
            foreach (var (one, beat, y) in people)
            {
                one.Shown = !under;
                one.Frame(t * 5f + beat).At(one.Spot.x, y - 2.5f + 2.5f * Mathf.Sin(t * 2.1f + beat * .4f));
            }
            crown.Alpha = .8f + .15f * Wave(t, 3.2f);
            foreach (var (one, light, x, start) in lanterns)
            {
                float y = 330f - Mathf.Max(0f, t - start) * 22f;
                one.Shown = light.Shown = !under;
                one.Frame(t * 4f + x).At(x + 6f * Mathf.Sin(t + x), y);
                light.At(x + 6f * Mathf.Sin(t + x), y - 8f);
            }
            foreach (var (one, x, start) in notes)
            {
                float k = Mathf.Repeat(t - start, 6f) / 5f;
                one.Shown = t > start && k < 1f;
                one.At(x + 10f * Mathf.Sin(k * 9f + x), 276f - 230f * k);
                one.Alpha = Mathf.Clamp01(Mathf.Min(k * 7f, (1f - k) * 3f)) * (under ? .7f : 1f);
            }
            int n = t < 13.4f ? 3 : t < 14f ? 2 : t < 14.7f ? 1 : 0;
            for (int i = 0; i < eyes.Count; i++)
            {
                eyes[i].Shown = under && i == n;
                eyes[i].Tone = Color.Lerp(Color.white, new Color(.44f, .52f, .66f), Soft(t, 13f, 16.5f));
            }
            deep.Shown = under;
            deep.Alpha = 1f - .8f * Soft(t, 13f, 16f);
            dark.color = new Color(.02f, .04f, .09f, Mathf.Clamp01(1f - Mathf.Abs(t - Below) / .9f));
        }
    }

    /// <summary>One loaf, please.</summary>
    internal sealed class LoafScene : PearlScene
    {
        private Actor street, warm, cowrie, she, hero, loaf, shine;
        private School school;
        private Bubbles bubbles;
        public override float Seconds => 15.5f;

        protected override void Lay()
        {
            street = Put("pv_street_lit", 480f - 240f, 360f);
            warm = Glow(316f, 250f, 4.6f, new Color(.40f, .26f, .12f, 1f));
            school = new School(this, 1, 9, 74f, -150f, 40f, 3);
            cowrie = Put("mer_cowrie", 352f, 304f);
            cowrie.Flip = true;
            she = Put("mer_nerissa", 286f, 308f);
            hero = Hero("_walk", 236f, 310f);
            shine = Glow(320f, 262f, .8f, new Color(.60f, .48f, .20f, 1f));
            loaf = Put("i_loaf", 336f, 280f);
            bubbles = new Bubbles(this, 18, 0f, 640f, 12);
            Say(.6f, 3.6f, "", PearlWords.LaterMorning);
            Say(4.2f, 8.4f, "nerissa", PearlWords.OneLoaf);
            Say(9.6f, 14.8f, "cowrie", PearlWords.Cracked);
            Piece(.1f, "pearl_loaf");
            Noise(9.2f, "crust", 1f);
        }

        public override void Play(float t)
        {
            float near = Soft(t, 0f, 3.4f), give = Soft(t, 6.6f, 8.2f), joy = Soft(t, 9.2f, 9.6f);
            street.At(240f + 30f * (1f - near), 360f);
            warm.At(316f + 30f * (1f - near), 250f);
            warm.Alpha = .85f + .1f * Mathf.PerlinNoise(t * 3f, 1f);
            school.Play(t);
            she.Frame(t * 5f).At(Mathf.Lerp(190f, 288f, near), 308f + 2f * Wave(t, 2.4f) - joy * 5f * Mathf.Abs(Mathf.Sin(t * 5f)));
            hero.Frame(near < 1f ? t * 8f : 0f).At(Mathf.Lerp(136f, 238f, near), 310f);
            cowrie.Frame(t * 5f).At(354f + 30f * (1f - near), 304f - joy * 7f * Mathf.Abs(Mathf.Sin(t * 6.4f)));
            float x = Mathf.Lerp(338f, 312f, give), y = 282f - 22f * Mathf.Sin(give * Mathf.PI) - joy * 8f;
            loaf.Shown = shine.Shown = t > 5.4f;
            loaf.Turn = joy * 10f * Mathf.Sin(t * 9f) * (1f - Soft(t, 10f, 11f));
            loaf.At(x, y);
            shine.At(x, y - 8f);
            shine.Size = .8f + 1.4f * joy;
            shine.Alpha = .5f + .4f * joy + .1f * Wave(t, 1.6f);
            bubbles.Play(t, .7f);
        }
    }
}
