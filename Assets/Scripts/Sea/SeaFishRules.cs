using System;
using System.Collections.Generic;
using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.Sea
{
    /// <summary>
    /// What bites out at sea and how hard it pulls. The rod, the bait and the bar are the lake's own; the sky, the waves, the place and the hour decide
    /// the rest. It only answers, so every rule can be tested without a boat.
    /// </summary>
    public static class SeaFishRules
    {
        /// <summary>Of a hundred bites, in clean water under a quiet sky.</summary>
        public const float Uncommon = .27f, Rare = .11f, RareInDownpour = .14f, Special = .02f, RareAtMost = .30f;
        public const float SpecialClean = .024f, SpecialDirty = .014f, SpecialFoul = .010f, LitterDirty = .20f, LitterFoul = .40f;
        /// <summary>How often one may miss a rare one before it has had enough.</summary>
        public const int Patience = 3;

        public static float SpecialShare(int carbon) => carbon <= 0 ? SpecialClean : carbon <= 50 ? Special : carbon <= 100 ? SpecialDirty : SpecialFoul;

        public static float LitterShare(int carbon) => carbon <= 50 ? 0f : carbon <= 100 ? LitterDirty : LitterFoul;

        /// <summary>Bait, rod and skill bring more of the rare ones, never of the special ones.</summary>
        public static float RareShare(in SeaWater water, float bonus) => Mathf.Min(RareAtMost, (water.Downpour ? RareInDownpour : Rare) + Mathf.Max(0f, bonus) * .5f);

        /// <summary>
        /// Which fish takes the bait: first the dirt, then the kind of fish, then one of those that are about. A kind of which nobody is about here
        /// and now gives its place to the next one below. Ink's Favour asks before all of them, and no dirt gets in its way.
        /// </summary>
        public static SeaFish Pick(in SeaWater water, float bonus, Func<float> dice, float favour = 0f)
        {
            float special = SpecialShare(water.Carbon);
            if (favour > 0f)
            {
                if (dice() < Mathf.Max(special, favour)) return Strange(water, dice);
                special = 0f;
            }
            if (dice() < LitterShare(water.Carbon)) return SeaFish.Litter[Mathf.Min(SeaFish.Litter.Length - 1, (int)(dice() * SeaFish.Litter.Length))];
            float rare = RareShare(water, bonus), u = dice();
            var tier = u < special ? SeaTier.Special : u < special + rare ? SeaTier.Rare : u < special + rare + Uncommon ? SeaTier.Uncommon : SeaTier.Common;
            for (; ; tier--)
            {
                var about = About(water, tier);
                if (about.Count > 0) return about[Mathf.Min(about.Count - 1, (int)(dice() * about.Count))];
            }
        }

        /// <summary>
        /// One of the special ones for Ink's sake: of those that are about, or else one comes from far off. Only the receipt keeps to its seventh day.
        /// </summary>
        public static SeaFish Strange(in SeaWater water, Func<float> dice)
        {
            var some = About(water, SeaTier.Special);
            if (some.Count == 0) foreach (var one in SeaFish.All) if (one.Tier == SeaTier.Special && one.Art != "receipt") some.Add(one);
            return some[Mathf.Min(some.Count - 1, (int)(dice() * some.Count))];
        }

        public static List<SeaFish> About(in SeaWater water, SeaTier tier)
        {
            var about = new List<SeaFish>();
            foreach (var one in SeaFish.All) if (one.Tier == tier && one.Bites(water)) about.Add(one);
            return about;
        }

        /// <summary>How long it is, more often of middling size.</summary>
        public static int Size(SeaFish fish, Func<float> dice) => Mathf.RoundToInt(Mathf.Lerp(fish.Least, fish.Most, (dice() + dice()) * .5f));

        /// <summary>The lake's bar runs faster the higher the sea goes.</summary>
        public static float BarPace(int waves) => waves switch { >= 4 => 1.20f, 3 => 1.12f, 2 => 1.05f, _ => 1f };

        /// <summary>And in a rough sea the green part goes up and down with the boat, by this much of the bar.</summary>
        public static float BarSway(int waves) => waves switch { >= 4 => .075f, 3 => .04f, _ => 0f };

        /// <summary>Where the green part begins now: it rides the swell but never leaves the bar.</summary>
        public static float Green(float start, float width, int waves, float seconds) =>
            Mathf.Clamp(start + Mathf.Sin(seconds * (waves >= 4 ? 2.6f : 2f)) * BarSway(waves), 0f, Mathf.Max(0f, 1f - width));

        /// <summary>Fish bite sooner under rain and later in great heat, in fog and in the cold.</summary>
        public static float Wait(SkyKind sky) => sky switch
        {
            SkyKind.Hot => 1.35f,
            SkyKind.HeavySnow or SkyKind.Cold => 1.25f,
            SkyKind.ThickFog or SkyKind.LightSnow => 1.15f,
            SkyKind.Cloudy => .95f,
            SkyKind.Drizzle => .85f,
            SkyKind.Rain => .78f,
            SkyKind.HeavyRain or SkyKind.Storm => .70f,
            _ => 1f,
        };

        /// <summary>One line for the board: what this sky does to the fishing.</summary>
        public static string Tells(SkyKind sky) => sky switch
        {
            SkyKind.Hot => SeaWords.FishHot,
            SkyKind.Sunny => SeaWords.FishSunny,
            SkyKind.Cloudy => SeaWords.FishCloudy,
            SkyKind.Drizzle or SkyKind.Rain => SeaWords.FishRain,
            SkyKind.HeavyRain => SeaWords.FishDownpour,
            SkyKind.Storm => SeaWords.FishStorm,
            SkyKind.ThinFog or SkyKind.ThickFog => SeaWords.FishFog,
            SkyKind.Cool => SeaWords.FishWind,
            _ => SeaWords.FishCold,
        };

        /// <summary>The seventh day, counted for every save from a day of its own.</summary>
        public static bool SeventhDay(int seed, int day) => ((day + (seed & 0xffff)) % 7) == 0;
    }
}
