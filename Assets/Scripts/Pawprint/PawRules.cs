using System;
using FantasyMerchant.Environment;
using FantasyMerchant.Sea;
using UnityEngine;

namespace FantasyMerchant.Pawprint
{
    /// <summary>What the air of the old town does to the fog of the harbor.</summary>
    public enum PawAir { Silver, Plain, Grey, Soot }

    /// <summary>The numbers of Pawprint Harbor. It only answers and keeps nothing.</summary>
    public static class PawRules
    {
        /// <summary>The prints are there from six, the boat from three in the afternoon until seven, and the last way back is at eleven.</summary>
        public const int PrintsAt = 6, BoatFrom = 15, BoatUntil = 19, LastRide = 23, TravelMinutes = 60;

        /// <summary>Gold for both ways. The first trip is free.</summary>
        public const int Fare = 100;

        public const int LongestWait = 20, RestAfter = 2, BreakChance = 10;
        public const int Rounds = 3, WrongUntilHelp = 3, CrossingsToSkip = 3;

        public const int BottleSize = 6, DewEachVisit = 3, KeptForStory = 2;
        public const int PointsEachKnot = 10, MostPoints = 50, StoryKnot = 3, GiftKnot = 5;
        public const int TokenValueEachVisit = 20, NapPrice = 4, BoxChance = 20, BoxEachSeason = 4;
        public const int BrothPrice = 45, BrothStamina = 40, SnackPrice = 20, SnacksEachVisit = 5, SnackPoints = 2;

        public static bool Open(float hour) => hour >= BoatFrom && hour < BoatUntil;

        /// <summary>Whether the boat comes on a day that is neither a rest nor a raid.</summary>
        public static bool BoatComes(bool foggy, int dryDays, bool broken, int roll) => foggy || dryDays >= LongestWait || broken && roll < BreakChance;

        public static int FareFor(PawLog log) => log.firstRideUsed ? Fare : 0;

        // ---- the air ----------------------------------------------------------------------------------------------------------------

        public static PawAir Air(int carbon) => carbon <= 0 ? PawAir.Silver : carbon <= 50 ? PawAir.Plain : carbon <= 100 ? PawAir.Grey : PawAir.Soot;

        /// <summary>The most tokens' worth of fish that Biscuit weighs in one visit.</summary>
        public static int Scale(PawAir air) => air switch { PawAir.Silver => 24, PawAir.Plain => 20, PawAir.Grey => 12, _ => 0 };

        public static bool KitchenOpen(PawAir air) => air < PawAir.Grey;
        public static bool ExchangeOpen(PawAir air) => air < PawAir.Soot;
        public static bool NapsOpen(PawAir air) => air < PawAir.Soot;

        /// <summary>How many cats without a name are about.</summary>
        public static int Strays(float hour, PawAir air)
        {
            int most = hour < 19f ? 8 : hour < 21f ? 12 : 6;
            return air switch { PawAir.Grey => Mathf.Min(most, 8), PawAir.Soot => Mathf.Min(most, 4), _ => most };
        }

        /// <summary>The four pictures of the moon, one after the other with every visit.</summary>
        public static int Moon(int crossings) => Mathf.Max(0, crossings - 1) % 4;

        // ---- dice -------------------------------------------------------------------------------------------------------------------

        // The sea's own dice, with numbers that nothing at sea uses.
        private const int BreakDie = 9101, BellDie = 9102, BoxDie = 9103, BonusDie = 9104;

        public static int BreakRoll(int seed, int day) => Percent(seed, day, BreakDie);
        public static int BoxRoll(int seed, int day) => Percent(seed, day, BoxDie);

        /// <summary>0 left, 1 straight on, 2 right.</summary>
        public static int Bell(int seed, int crossing, int round) => Roll(seed, crossing * Rounds + round, BellDie, 3);

        public static int Bonus(int seed, int crossing, int among) => Roll(seed, crossing, BonusDie, among);

        private static int Percent(int seed, int day, int what) => Roll(seed, day, what, 100);
        private static int Roll(int seed, int day, int what, int sides) => SeaRules.Dice(seed, day, what) % sides;
    }
}
