using System;
using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using FantasyMerchant.Sea;
using UnityEngine;

namespace FantasyMerchant.Pearlmere
{
    /// <summary>The numbers of Pearlmere. It only answers and keeps nothing.</summary>
    public static class PearlRules
    {
        /// <summary>The stair takes people down from three to eight in the evening, and brings the last ones up at eleven.</summary>
        public const int OpensAt = 15, ClosesAt = 20, LastRide = 23, TravelMinutes = 60;

        /// <summary>A ride costs three seashells. The first one is free.</summary>
        public const int Fare = 3, Week = 7;

        public const int HushHour = 20, HushMinute = 59;
        public const string Shell = "shell", Oyster = "sea_oyster";

        /// <summary>What a Breath Pearl is made of; a King Pearl Oyster does it alone.</summary>
        public static readonly (string Id, int Count)[] BreathPearl = { ("Crystal", 2), ("starfish", 1), (Shell, 1) };

        public const int NoodlePrice = 40, NoodleStamina = 40, RainNoodleStamina = 55, LoafStamina = 35;

        public static bool Open(float hour) => hour >= OpensAt && hour < ClosesAt;

        /// <summary>Whether the tide holds the stair on this day: every evening until the story is told, afterwards on each seventh day.</summary>
        public static bool Tide(PearlLog log, int day) => !log.Told || day > log.toldDay && (day - log.toldDay) % Week == 0;

        public static int NextTide(PearlLog log, int day)
        {
            int next = day + 1;
            while (!Tide(log, next)) next++;
            return next;
        }

        // ---- Ottoline ---------------------------------------------------------------------------------------------------------------

        /// <summary>She pays half as much again for what grew in the sun, for ten of a kind, as long as her purse lasts. It is filled once in seven days.</summary>
        public const int MostOfAKind = 10;

        public static int Pays(int basePrice) => Mathf.CeilToInt(basePrice * 1.5f);

        /// <summary>More with the electricity of the city, and with a good name of it.</summary>
        public static int Purse(int power) => City.CityRepute.Pays(1000 + 500 * Mathf.Clamp(power, 0, 3));

        public static int TideOf(int day) => day / Week;

        /// <summary>The day on which her purse is full again and she takes ten of everything once more.</summary>
        public static int Refilled(int day) => (TideOf(day) + 1) * Week;

        // ---- the weather above ------------------------------------------------------------------------------------------------------

        /// <summary>How much light comes down.</summary>
        public static float Light(SkyKind sky) => sky switch
        {
            SkyKind.Sunny or SkyKind.Hot => 1f, SkyKind.Cloudy or SkyKind.Cool or SkyKind.Cold => .62f, SkyKind.Drizzle or SkyKind.LightSnow or SkyKind.ThinFog => .5f,
            SkyKind.Rain or SkyKind.HeavySnow or SkyKind.ThickFog => .34f, _ => .16f,
        };

        /// <summary>How fast the water goes through the streets: 1 on a still day.</summary>
        public static float Current(SkyKind sky) => sky switch { SkyKind.Storm => 2.2f, SkyKind.HeavyRain or SkyKind.Cool => 1.6f, SkyKind.Rain => 1.3f, SkyKind.Hot or SkyKind.Cold => .7f, _ => 1f };

        /// <summary>How many of six are out for a walk. Rain above brings nobody indoors; a storm does, and frost makes everybody sleepy.</summary>
        public static int Crowd(SkyKind sky, float hour) => (sky switch { SkyKind.Storm => 2, SkyKind.Cold or SkyKind.HeavySnow => 3, SkyKind.HeavyRain => 4, _ => 6 }) - (hour >= 21f ? 2 : 0);

        /// <summary>Rain feeds the kelp, so the bowl is fuller.</summary>
        public static int Noodles(SkyKind sky) => sky is SkyKind.Drizzle or SkyKind.Rain or SkyKind.HeavyRain or SkyKind.Storm ? RainNoodleStamina : NoodleStamina;

        // ---- the song ---------------------------------------------------------------------------------------------------------------

        /// <summary>The green part of the bar and the pace of the float, a little harder with every note.</summary>
        public static float Width(int note) => Mathf.Max(.15f, .27f - .02f * note);

        public static float Pace(int note) => .62f + .05f * note;
    }

    /// <summary>What a save remembers of Pearlmere. It lies inside the log of the sea.</summary>
    [Serializable]
    public sealed class PearlLog
    {
        /// <summary>The step of the story one is at. Empty before the first song.</summary>
        public string at = "";
        /// <summary>The day on which the last round ended; the next one begins on a later day.</summary>
        public int restDay;
        public int trips;
        public bool inside, byBoat;
        public int met, clues, paid, back, misses;
        /// <summary>0 not told yet, 1 the gate was opened, 2 the lullaby was sung.</summary>
        public int ending;
        public int toldDay;
        /// <summary>The present of the ending went to the house. Older saves do not know; the tale looks into the house then.</summary>
        public bool given;
        public int noodleDay, loafDay;
        /// <summary>A King Pearl Oyster was given to the Queen. He sits in her hall, and the stair takes no shells from whoever brought him.</summary>
        public bool king;
        /// <summary>What Ottoline has taken in this tide.</summary>
        public int tide, spent;
        public string[] soldIds = Array.Empty<string>();
        public int[] soldCounts = Array.Empty<int>();

        public bool Told => ending > 0;

        public PearlLog Copy()
        {
            var copy = (PearlLog)MemberwiseClone();
            copy.at ??= "";
            copy.soldIds = (string[])(soldIds ?? Array.Empty<string>()).Clone();
            copy.soldCounts = (int[])(soldCounts ?? Array.Empty<int>()).Clone();
            return copy;
        }

        public bool Has(PearlClue clue) => (clues & 1 << (int)clue) != 0;

        public void Find(PearlClue clue) => clues |= 1 << (int)clue;

        /// <summary>The page has taken it, and nobody has bought it back.</summary>
        public bool Missing(PearlDebt what) => (paid & 1 << (int)what) != 0 && (back & 1 << (int)what) == 0;

        public void Take(PearlDebt what) => paid |= 1 << (int)what;

        public void BuyBack(PearlDebt what) => back |= 1 << (int)what;

        public bool Met(string who) => PearlWords.Index(who) is >= 0 and var i && (met & 1 << i) != 0;

        public void Meet(string who)
        {
            if (PearlWords.Index(who) is >= 0 and var i) met |= 1 << i;
        }

        // ---- the counter ----

        private void Turn(int day)
        {
            if (tide == PearlRules.TideOf(day)) return;
            tide = PearlRules.TideOf(day);
            spent = 0;
            soldIds = Array.Empty<string>();
            soldCounts = Array.Empty<int>();
        }

        public int Sold(string id, int day)
        {
            Turn(day);
            int i = Array.IndexOf(soldIds, id);
            return i < 0 || i >= soldCounts.Length ? 0 : soldCounts[i];
        }

        public int Left(int day, int power)
        {
            Turn(day);
            return Mathf.Max(0, PearlRules.Purse(power) - spent);
        }

        /// <summary>How many more of these Ottoline takes: ten of a kind, for as long as her gold lasts.</summary>
        public int Takes(string id, int price, int day, int power) => price <= 0 ? 0 : Mathf.Max(0, Mathf.Min(PearlRules.MostOfAKind - Sold(id, day), Left(day, power) / price));

        public void Sell(string id, int price, int day)
        {
            Turn(day);
            spent += price;
            int i = Array.IndexOf(soldIds, id);
            if (i < 0)
            {
                i = soldIds.Length;
                Array.Resize(ref soldIds, i + 1);
                Array.Resize(ref soldCounts, i + 1);
                soldIds[i] = id;
            }
            soldCounts[i]++;
        }
    }

    public enum PearlClue { Receipt, Page, SalesBook, Painting, Line }

    /// <summary>What the page has taken for the sleep.</summary>
    public enum PearlDebt { Laughter, Blue, Name }

    /// <summary>Moves the game's own clock on, with every hour that strikes on the way.</summary>
    public static class PearlClock
    {
        public static void Forward(int minutes)
        {
            var clock = UnityEngine.Object.FindFirstObjectByType<GameClock>();
            if (!clock || minutes <= 0) return;
            var source = UnityEngine.Object.FindFirstObjectByType<TimeSystem>(FindObjectsInactive.Include);
            int target = Mathf.Min(clock.Hour * 60 + clock.Minute + minutes, 24 * 60 - 1);
            for (int i = 0; i < 24 && source && clock.IsFollowing(source) && clock.Hour < target / 60; i++) source.AdvanceHour();
            int rest = target - clock.Hour * 60 - clock.Minute;
            if (rest > 0) clock.AdvanceMinutes(rest);
        }

        /// <summary>To this time of the same day; nothing when it is past.</summary>
        public static void Until(int hour, int minute)
        {
            var clock = UnityEngine.Object.FindFirstObjectByType<GameClock>();
            if (clock) Forward(hour * 60 + minute - clock.Hour * 60 - clock.Minute);
        }
    }
}
