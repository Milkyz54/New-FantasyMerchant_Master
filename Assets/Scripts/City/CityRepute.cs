using System;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>
    /// What the towns beyond the city have heard of Amberlake (owner, 1 January 2027). Its happiness and its air decide what the traders of Plumhollow and
    /// Pearlmere pay for its goods, how much gold they bring, how many people are out of doors there and how clear the water is. The numbers are the bands
    /// of BuildingRules.json: happiness counts as it does for the passive income, the air has a column of its own. It only answers and keeps nothing.
    /// </summary>
    public static class CityRepute
    {
        /// <summary>The happiness the city's own pages show; a city without houses is neither happy nor unhappy.</summary>
        public static int Happiness => CityScoreManager.Instance ? Mathf.Clamp(Mathf.RoundToInt(CityScoreManager.Instance.GetLastSentimentScore()), 0, 100) : 50;

        public static int Carbon => CityScoreManager.Instance ? CityScoreManager.Instance.GetLastNetCarbon() : 0;

        /// <summary>What a price or a purse is multiplied with.</summary>
        public static float Factor => Mood(Happiness).Times * Air(Carbon).Times;

        private static BuildingRulesRootJson Rules
        {
            get
            {
                BuildingDataCatalog.EnsureLoaded();
                return BuildingDataCatalog.Rules;
            }
        }

        public static (string Name, float Times) Mood(int happiness)
        {
            foreach (var band in Rules?.sentimentBands ?? Array.Empty<SentimentBandJson>())
                if (band != null && happiness >= band.minInclusive && happiness <= band.maxInclusive && band.passiveIncomeMultiplier > 0f) return (band.label, band.passiveIncomeMultiplier);
            return (null, 1f);
        }

        public static (string Name, float Times) Air(int carbon)
        {
            foreach (var band in Rules?.carbonBands ?? Array.Empty<CarbonBandJson>())
                if (band != null && carbon >= band.minInclusive && carbon <= band.maxInclusive && band.traderPriceMultiplier > 0f) return (band.label, band.traderPriceMultiplier);
            return (null, 1f);
        }

        /// <summary>So much gold in the eyes of somebody who has heard of the city.</summary>
        public static int Pays(int gold) => Pays(gold, Factor);

        public static int Pays(int gold, float factor) => gold <= 0 ? gold : Mathf.Max(1, Mathf.RoundToInt(gold * factor));

        /// <summary>How many of so many people are out of doors: fewer when the city is unhappy, and fewer again when its air is foul.</summary>
        public static int Out(int most) => Out(most, Mood(Happiness).Times, Carbon);

        public static int Out(int most, float mood, int carbon)
        {
            if (mood < 1f) most = Mathf.CeilToInt(most * 2f / 3f);
            return carbon > 100 ? Mathf.CeilToInt(most * 2f / 3f) : most;
        }

        /// <summary>How much of the light comes through the water: all of it up to a carbon of 50, as at sea.</summary>
        public static float Clear(int carbon) => carbon <= 50 ? 1f : carbon <= 100 ? .7f : .45f;

        /// <summary>For the counters, e.g. "Amberlake, Happy +10%": whatever changes the prices, and nothing when nothing does.</summary>
        public static string News(string between) => News(Happiness, Carbon, between);

        public static string News(int happiness, int carbon, string between)
        {
            string words = GameLanguage.Say("Amberlake"), city = words;
            foreach (var (name, times) in new[] { Mood(happiness), Air(carbon) })
            {
                int percent = Mathf.RoundToInt((times - 1f) * 100f);
                if (percent != 0) words += between + GameLanguage.Say(name) + (percent > 0 ? " +" : " -") + Mathf.Abs(percent) + "%";
            }
            return words == city ? string.Empty : words;
        }
    }
}
