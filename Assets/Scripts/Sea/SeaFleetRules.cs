using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Sea
{
    /// <summary>
    /// The rules of the Overdue Fleet (round 7C): on which days it is out, how it shoots, what counts as a hit, and where it may not follow.
    /// It only answers and keeps nothing, so every rule can be tested without a scene.
    /// </summary>
    public static class SeaFleetRules
    {
        /// <summary>Boat days in a hundred on which the fleet is out, and on which it finds whoever sails into Red Margin Waters, where it is at home.</summary>
        public const int Chance = 25, ChanceAtTheirs = 60;
        /// <summary>In their own waters time runs this much faster for them.</summary>
        public const float Hurry = 3f;
        /// <summary>They close early enough for everybody to be home for supper.</summary>
        public const float Closes = 21f;

        /// <summary>Seconds of music before the hunt, of the hunt itself, and from a red ring on the water to the ball in it.</summary>
        public const float Warning = 8f, Hunt = 20f, RingSeconds = 1.2f;
        /// <summary>While they are near, the boat answers the wheel much faster than usual.</summary>
        public const float Ramp = .5f;
        /// <summary>When each of the five balls is on its way. The first one always falls beside the boat.</summary>
        public static readonly float[] Shots = { 2f, 5.6f, 9.2f, 12.8f, 16.4f };
        /// <summary>So long after one ball the next may follow at the earliest: when an island lay between them, those that are late still come one by one.</summary>
        public const float Reload = 2.4f;
        /// <summary>How far from a gun a ring can be.</summary>
        public const float Range = 32f;

        // Half the size of the water that counts; the painted ring is a little larger. And half the hull that can be hit in it.
        private const float RingWide = 2.2f, RingDeep = 1.1f, HullLong = 3.4f, HullDeep = .3f, Lead = .7f;
        private static readonly Vector2 Error = new(1.8f, 1f);

        /// <summary>The boat's middle on the water, from the boat's own point.</summary>
        public static readonly Vector2 Waterline = new(0f, -1.35f);

        /// <summary>The light of Lantern Rock reaches so far from its shore, and The Narrows begin here.</summary>
        public const float Light = 10f, NarrowsFrom = -56f, NarrowsHalf = 9f;

        /// <summary>Whether they are out on this day. Never on the first trip of a game. The day and the save decide it, so loading asks no new dice.</summary>
        public static bool Comes(int seed, int day, int trips, bool theirWaters) => trips > 1 && SeaRules.Dice(seed, day, 5) < (theirWaters ? ChanceAtTheirs : Chance);

        /// <summary>How long after the boat is out they come, in seconds: another moment every day.</summary>
        public static float After(int seed, int day) => 75f + SeaRules.Dice(seed, day, 7) * 1.2f;

        public static bool TheirWaters(Vector2 boat) =>
            Mathf.Abs(boat.x - SeaMap.RedMargin.x) <= SeaMap.RedMarginHalf.x && Mathf.Abs(boat.y - SeaMap.RedMargin.y) <= SeaMap.RedMarginHalf.y;

        /// <summary>Whether the next ball may be on its way, so many seconds into the hunt and with the one before it sent at <paramref name="last"/>.</summary>
        public static bool Due(int fired, float since, float last) => fired < Shots.Length && since >= Shots[fired] && since >= last + Reload;

        /// <summary>Where a ball is sent: near to where the boat will be if it goes on as it does. <paramref name="dice"/> gives 0 to 1. The first one of all goes past the bow.</summary>
        public static Vector2 Aim(Vector2 boat, Vector2 going, int shot, System.Func<float> dice)
        {
            Vector2 there = boat + Waterline + going * (RingSeconds * Lead);
            float x = dice() * 2f - 1f, y = dice() * 2f - 1f;
            return shot == 0 ? there + new Vector2(x < 0f ? -7.4f : 7.4f, -2.6f) : there + Vector2.Scale(Error, new Vector2(x, y));
        }

        /// <summary>Whether a ball that comes down in the middle of this ring hits the boat.</summary>
        public static bool Hits(Vector2 ring, Vector2 boat)
        {
            var off = ring - boat - Waterline;
            float x = Mathf.Max(0f, Mathf.Abs(off.x) - HullLong) / RingWide, y = Mathf.Max(0f, Mathf.Abs(off.y) - HullDeep) / RingDeep;
            return x * x + y * y < 1f;
        }

        /// <summary>How far it is to the light of Lantern Rock; 0 in it.</summary>
        public static float ToLight(Vector2 boat)
        {
            var rock = SeaMap.Isles[0];
            var off = boat - rock.Middle;
            return Mathf.Max(0f, new Vector2(Mathf.Max(0f, Mathf.Abs(off.x) - rock.Half.x), Mathf.Max(0f, Mathf.Abs(off.y) - rock.Half.y)).magnitude - Light);
        }

        /// <summary>How far it is to The Narrows; 0 in them.</summary>
        public static float ToNarrows(Vector2 boat) => new Vector2(Mathf.Max(0f, boat.x - NarrowsFrom), Mathf.Max(0f, Mathf.Abs(boat.y - SeaMap.Narrows.y) - NarrowsHalf)).magnitude;

        /// <summary>A different district: they stop at once.</summary>
        public static bool Safe(Vector2 boat) => ToLight(boat) <= 0f || ToNarrows(boat) <= 0f;

        /// <summary>Points on the water where another district begins, one every few units: all round the light of Lantern Rock, and across The Narrows.</summary>
        public static IEnumerable<Vector2> Border(float every = 2.1f)
        {
            var (middle, half) = (SeaMap.Isles[0].Middle, SeaMap.Isles[0].Half);
            foreach (int to in new[] { 1, -1 })
            {
                for (float x = every * .5f - half.x; x < half.x; x += every) yield return middle + new Vector2(x, to * (half.y + Light));
                for (float y = every * .5f - half.y; y < half.y; y += every) yield return middle + new Vector2(to * (half.x + Light), y);
                foreach (int side in new[] { 1, -1 })
                    for (float a = every / Light * .5f; a < Mathf.PI * .5f; a += every / Light)
                        yield return middle + new Vector2(side * (half.x + Mathf.Cos(a) * Light), to * (half.y + Mathf.Sin(a) * Light));
            }
            for (float y = every * .5f - NarrowsHalf; y < NarrowsHalf; y += every) yield return new Vector2(NarrowsFrom, SeaMap.Narrows.y + y);
        }

        /// <summary>The nearer of the two places, and which way it is.</summary>
        public static (bool light, Vector2 way) Refuge(Vector2 boat)
        {
            bool light = ToLight(boat) < ToNarrows(boat);
            Vector2 to = light ? SeaMap.Isles[0].Middle : new Vector2(NarrowsFrom - 4f, SeaMap.Narrows.y);
            return (light, (to - boat).normalized);
        }
    }
}
