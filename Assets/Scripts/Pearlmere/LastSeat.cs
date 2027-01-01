using System.Collections.Generic;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Pearlmere
{
    /// <summary>
    /// The page that closes The Empty Seat, after the first morning of either ending: a table, two loaves wrapped one by one, and between them the old
    /// map with two rings of charcoal. It says what the merchant has learned from every town, and it gives nothing and takes nothing.
    /// </summary>
    internal sealed class RingsScene : SeatScene
    {
        private const string Grandfather = "grandfather";
        private const float Rests = 2.6f;
        private const float MapX = 320f, MapY = 176f, Lean = -3f * Mathf.Deg2Rad;      // the map on the table (Doc/Dev/PixelArt/last_seat.py: MAP)

        /// <summary>The road on the map, from the edge to the house, counted from the middle of the map; the deep hole lies at its eighth point.</summary>
        private static readonly Vector2[] Road =
        {
            new(-122f, 74f), new(-96f, 66f), new(-72f, 50f), new(-52f, 40f), new(-30f, 34f), new(-10f, 20f), new(6f, 2f), new(28f, -14f), new(46f, -34f), new(52f, -56f), new(70f, -72f), new(80f, -76f),
        };
        private const int Hole = 7, First = 4;                                          // where the child was given the reins

        private Actor table, wagon, first, round, sheet, window;
        private readonly List<Actor> steam = new(), dust = new();
        private float night, ring, morning, paper, fold, last;

        public override float Seconds => base.Seconds + Rests;

        public RingsScene() : base(1.6f,
            (PearlWords.You, "This morning I bought two loaves. They came wrapped in one sheet."),
            (PearlWords.You, "I asked for two sheets, and was asked whom the other loaf was for."),
            (PearlWords.You, "I nearly said: for whoever is beside me. There was nobody."),
            (PearlWords.You, "When Grandfather still drove the wagon, there was a deep hole in the road before home."),
            (PearlWords.You, "I always told him to steer around it, and he always did."),
            (PearlWords.You, "Except on the day I was allowed to drive."),
            (PearlWords.You, "Grandfather, why did you not tell me there was a hole?"),
            (Grandfather, "I did tell you. Yesterday."),
            (PearlWords.You, "Yesterday you were driving."),
            (Grandfather, "So I was. Then I will tell you again tomorrow."),
            (PearlWords.You, "I was afraid that we would both forget. So that night I drew a ring on the map with charcoal."),
            (PearlWords.You, "In the morning there was another ring around mine. Beside it stood: “Ask the driver here.”"),
            (PearlWords.You, "I smoothed out the paper from the bread, wrote those words on it and folded it to put in my pocket."),
            ("cowrie", "Two loaves again tomorrow?"),
            (PearlWords.You, "Ask me again tomorrow.")) { }

        protected override void Lay()
        {
            (night, ring, morning) = (Lines[10].From, Lines[10].From + 3.5f, Lines[11].From);
            (paper, fold, last) = (Lines[12].From, Lines[12].To - .8f, Lines[14].To + .35f);
            table = Part("seatTable", 0f, 0f);
            round = Part("seatRound", 307f, 120f);
            first = Part("seatRing", 307f, 120f, 6);
            wagon = Part("seatInk", 0f, 0f, 8);
            window = Glow(214f, 150f, 5.2f, new Color(.20f, .14f, .07f, 1f));
            for (int i = 0; i < 12; i++) dust.Add(Part("air_dust0", 0f, 0f));
            for (int i = 0; i < 2; i++) steam.Add(Part("seatSteam", 0f, 0f, 4));
            sheet = Part("seatWrap", 0f, 0f, 3);
            Noise(.5f, "crust", .5f);
            for (float at = Lines[3].From + .4f; at < Lines[4].To - 1f; at += 2.1f) Noise(at, "seat_wheels", .6f);
            Noise(Lines[5].From + .3f, "seat_wheels", .7f, 1.12f);
            Noise(Lines[5].To - .3f, "seat_wood", 1f, .8f);
            Noise(ring, "seat_sand", .8f, 1.3f);
            Noise(paper - .1f, "seat_slide", .7f, 1.1f);
            Noise(paper + 1.6f, "seat_pen", .8f);
            foreach (float at in new[] { fold, last }) Noise(at, "paper", .9f, at == last ? .9f : 1f);     // the last thing one hears
        }

        public override void Play(float t)
        {
            // One night lies between the two rings. Nobody sees who comes to the table in it.
            float dark = Soft(t, night - .3f, night + 1f) * (1f - Soft(t, morning, morning + 1.3f)), black = Soft(t, morning - .7f, morning - .15f) * (1f - Soft(t, morning, morning + 1f));
            var light = Color.Lerp(Color.Lerp(Color.white, new Color(.44f, .48f, .78f), dark), new Color(.05f, .05f, .10f), black);
            table.Tone = light;
            window.Alpha = (.75f + .15f * Wave(t, 7f)) * (1f - dark);
            for (int i = 0; i < dust.Count; i++)
            {
                float k = Mathf.Repeat(i * .618f + t * .03f, 1f);
                dust[i].At(90f + 330f * k + 9f * Mathf.Sin(t * .5f + i), 60f + i * 19f + 7f * Mathf.Sin(t * .4f + i * 2f));
                dust[i].Tone = new Color(1f, .95f, .80f, Mathf.Clamp01(Mathf.Min(k, 1f - k) * 5f) * .55f * (1f - dark));
            }
            for (int i = 0; i < steam.Count; i++)
            {
                To(steam[i].Frame(t * 4f + i * 2f), i == 0 ? 40f : 486f, i == 0 ? 16f : 38f);
                steam[i].Tone = new Color(1f, 1f, 1f, .42f * (1f - dark) * (1f - Soft(t, 18f, 30f)));
            }

            Drive(t);
            float drawn = Mathf.Clamp01((t - ring) / 1.1f);
            first.Frame(Mathf.Min(5f, drawn * 6f)).Alpha = 1f - .6f * black;
            first.Shown = drawn > 0f;
            round.Shown = t >= morning - .1f;
            round.Alpha = 1f - .6f * black;

            float comes = Soft(t, paper - .1f, paper + .7f), goes = Soft(t, last + .7f, last + 1.7f);
            sheet.Frame(t < fold ? 0f : t < last ? 1f : 2f);
            sheet.Shown = comes > 0f && goes < 1f;
            To(sheet, 220f, Mathf.Round(Mathf.Lerp(340f, 182f, comes) + 170f * goes));
        }

        /// <summary>Twice along the road: he steers around the hole, the child drives into it.</summary>
        private void Drive(float t)
        {
            bool child = t >= Lines[5].From;
            float from = child ? Lines[5].From + .3f : Lines[3].From + .3f, to = child ? Lines[5].To - .3f : Lines[4].To - .3f, k = Mathf.Clamp01((t - from) / (to - from));
            float along = child ? Mathf.Lerp(First, Hole, k * k * (1.6f - .6f * k)) : (Road.Length - 1) * k, seen = child ? Mathf.Clamp01((t - Lines[5].From) * 4f) * (1f - Soft(t, night - .4f, night + .3f)) : Mathf.Clamp01(k * 9f) * Mathf.Clamp01((1f - k) * 9f);
            int i = Mathf.Min((int)along, Road.Length - 2);
            var at = Vector2.Lerp(Road[i], Road[i + 1], along - i);
            float aside = child ? 0f : 17f * Mathf.Exp(-Mathf.Pow((along - Hole) / .9f, 2f)), stuck = child ? Mathf.Clamp01((t - to) * 7f) : 0f, jolt = k is > 0f and < 1f && (int)(t * 6f) % 2 == 0 ? 1f : 0f;
            at += new Vector2(-aside * .55f, -aside * .85f + 3f * stuck);
            float x = MapX + at.x * Mathf.Cos(Lean) - at.y * Mathf.Sin(Lean), y = MapY + at.x * Mathf.Sin(Lean) + at.y * Mathf.Cos(Lean);
            wagon.Turn = -13f * stuck + (stuck >= 1f ? 4f * Mathf.Exp(-(t - to) * 3f) * Mathf.Sin((t - to) * 22f) : 0f);
            wagon.Shown = seen > 0f && (child ? t < night + .4f : t >= Lines[3].From);
            wagon.Frame((child ? 4f : 0f) + (k < 1f ? Mathf.Repeat(t * 7f, 4f) : 0f));
            wagon.At(x + 6f, y - 11f - jolt);
            wagon.Alpha = seen;
        }
    }
}
