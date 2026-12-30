using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.Sea
{
    /// <summary>
    /// The numbers of The Long Blue (round 7A): when the Maybe Tuesday comes, what the sky does to the water, and how a boat moves.
    /// It only answers and keeps nothing, so every rule can be tested without a scene.
    /// </summary>
    public static class SeaRules
    {
        public const string BoatName = "Maybe Tuesday";
        public const int FirstDay = 12, Fare = 100, Chance = 70;
        public const int BoardFrom = 8, BoardUntil = 18, WarnHour = 21, HomeHour = 22;

        /// <summary>Units a second, seconds until full speed, and seconds the boat glides on after the keys are let go.</summary>
        public const float Speed = 5f, RampSeconds = 1.5f, DriftSeconds = 2f;

        public const int SunsetFrom = 17, SunsetUntil = 19;
        public const float SpinSeconds = 2f, StormWarning = 30f;

        /// <summary>Whether the boat is at Amberlake on this day. The day and the save's own number decide it, so loading asks no new dice.</summary>
        public static bool Comes(int seed, int day) => day >= FirstDay && Dice(seed, day, 1) < Chance;

        /// <summary>The Isle With No Name is not there on some days.</summary>
        public static bool NoNameThere(int seed, int day) => Dice(seed, day, 2) < 60;

        /// <summary>Samut and Ink come by on one boat day in five, once, in these hours.</summary>
        public const int InkChance = 20, InkFrom = 10, InkUntil = 19;

        public static bool InkComes(int seed, int day) => Comes(seed, day) && Dice(seed, day, 4) < InkChance;

        /// <summary>How long after the boat is out they come, in seconds: another moment every day.</summary>
        public static float InkAfter(int seed, int day) => 34f + Dice(seed, day, 6) * .6f;

        public static bool CanBoard(int hour) => hour >= BoardFrom && hour < BoardUntil;

        /// <summary>1 flat, 2 the boat rocks, 3 rough, 4 high.</summary>
        public static int Waves(SkyKind sky) => sky switch
        {
            SkyKind.HeavyRain or SkyKind.Storm => 4,
            SkyKind.Rain or SkyKind.Cool => 3,
            SkyKind.Cloudy or SkyKind.Drizzle or SkyKind.Cold or SkyKind.LightSnow or SkyKind.HeavySnow => 2,
            _ => 1,
        };

        /// <summary>How much of the boat's speed the wind pushes it sideways.</summary>
        public static float Push(int waves) => waves switch { >= 4 => .25f, 3 => .15f, 2 => .08f, _ => 0f };

        /// <summary>In great heat the air stands still.</summary>
        public static float Pace(SkyKind sky) => sky == SkyKind.Hot ? .85f : 1f;

        /// <summary>What the town sends down the river shows in the water: it is clear up to a carbon of 50, murky up to 100, and dull above that.</summary>
        public static Color Murk(int carbon) => carbon <= 50 ? Color.white : carbon <= 100 ? new Color(.88f, .89f, .76f) : new Color(.76f, .77f, .66f);

        public static bool Foggy(SkyKind sky) => sky is SkyKind.ThinFog or SkyKind.ThickFog;

        /// <summary>A sky in which the sun can be seen going down.</summary>
        public static bool Clear(SkyKind sky) => sky is SkyKind.Sunny or SkyKind.Hot;

        public static bool Sunset(SkyKind sky, float hour) => Clear(sky) && hour >= SunsetFrom && hour < SunsetUntil;

        /// <summary>0 to 1 and back between five and seven: how golden the water is.</summary>
        public static float Gold(SkyKind sky, float hour) =>
            Clear(sky) ? Mathf.Clamp01(Mathf.Min(Mathf.InverseLerp(16.4f, 17.6f, hour), Mathf.InverseLerp(19.4f, 18.6f, hour))) : 0f;

        /// <summary>Where the wind blows to today, one of eight ways.</summary>
        public static Vector2 Wind(int seed, int day)
        {
            float turn = Dice(seed, day, 3) * 8 / 100 * Mathf.PI * .25f;
            return new Vector2(Mathf.Round(Mathf.Cos(turn) * 1000f) / 1000f, Mathf.Round(Mathf.Sin(turn) * 1000f) / 1000f);
        }

        /// <summary>Which of the eight ways that is, counted from the right against the clock.</summary>
        public static int Eighth(Vector2 way) => Mathf.RoundToInt(Mathf.Repeat(Mathf.Atan2(way.y, way.x), Mathf.PI * 2f) / (Mathf.PI * .25f)) % 8;

        /// <summary>The boat's own way through the water after this much time: it gathers speed slowly and glides on when nobody steers.</summary>
        public static Vector2 Sail(Vector2 now, Vector2 wish, float top, float seconds, float ramp = RampSeconds)
        {
            if (wish.sqrMagnitude > 1f) wish.Normalize();
            float change = (wish == Vector2.zero ? Speed / DriftSeconds : Speed / ramp) * seconds;
            return Vector2.MoveTowards(now, wish * top, change);
        }

        /// <summary>A great wave is taken well with the bow to it. Anything else lets the wheel spin.</summary>
        public static bool BowToWave(Vector2 heading, Vector2 waveGoes) => heading.sqrMagnitude > .01f && Vector2.Dot(heading.normalized, -waveGoes.normalized) > .5f;

        // 0 to 99, well mixed, as in WeatherSkyRules, and without touching the game's own dice.
        internal static int Dice(int seed, int day, int what)
        {
            unchecked
            {
                uint h = (uint)seed * 2246822519u ^ (uint)day * 2654435761u ^ (uint)what * 3266489917u;
                h ^= h >> 16;
                h *= 0x85EBCA6Bu;
                h ^= h >> 13;
                h *= 0xC2B2AE35u;
                h ^= h >> 16;
                return (int)(h % 100u);
            }
        }
    }
}
