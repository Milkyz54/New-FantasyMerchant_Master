using System.Collections.Generic;
using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.Sea
{
    /// <summary>
    /// What Tully tells at Amberlake (round 7C): one story a day, ten in all, one of which is true; and on the mornings on which the boat comes some news about
    /// a fish. The whole beach believes it, so Noland pays a tenth more for five of them on that day, out of the same purse as always.
    /// </summary>
    public static class SeaNews
    {
        public const int Stories = 10, AtMost = 5, Percent = 10;

        /// <summary>The story of this day. In ten days each of the ten is told once; the next ten days have another order.</summary>
        public static int Story(int seed, int day)
        {
            int round = day / Stories;
            var order = new int[Stories];
            for (int i = 0; i < Stories; i++) order[i] = i;
            for (int i = Stories - 1; i > 0; i--)
            {
                int k = SeaRules.Dice(seed, round * 31 + i, 9) * (i + 1) / 100;
                (order[i], order[k]) = (order[k], order[i]);
            }
            return order[day % Stories];
        }

        private static (int seed, int day, SeaFish fish) known;

        /// <summary>The fish everybody wants today: one of the plainer ones, and one that bites somewhere out there under this day's sky. Null on days without a boat.</summary>
        public static SeaFish Fish(SeaLog log, int day)
        {
            if (!log.Comes(day)) return null;
            if (known.fish == null || known.seed != log.seed || known.day != day) known = (log.seed, day, Fish(log.seed, day, SeaForecast.On(day - 1), SeaForecast.SeasonOn(day - 1)));
            return known.fish;
        }

        public static SeaFish Fish(int seed, int day, SkyKind sky, SeasonType season)
        {
            var some = new List<SeaFish>();
            foreach (var one in SeaFish.All)
            {
                if (one.Tier > SeaTier.Uncommon) continue;
                bool bites = false;
                for (int hour = SeaRules.BoardFrom; hour < SeaRules.HomeHour && !bites; hour++) bites = one.Awake(new SeaWater { Sky = sky, Season = season, Hour = hour });
                if (bites) some.Add(one);
            }
            return some[SeaRules.Dice(seed, day, 8) * some.Count / 100];
        }

        /// <summary>The words the news comes in; the fish's name goes into them.</summary>
        public static string Words(SeaLog log, int day) => string.Format(SeaWords.News[SeaRules.Dice(log.seed, day, 10) * SeaWords.News.Length / 100], Fish(log, day).Name);

        /// <summary>For how many more of them he pays Tully's price today.</summary>
        public static int Left(SeaLog log, int day) => Mathf.Max(0, AtMost - (log.newsDay == day ? log.newsSold : 0));

        public static bool Dear(SeaFish fish, SeaLog log, int day) => fish != null && fish.Tier <= SeaTier.Uncommon && Left(log, day) > 0 && Fish(log, day) == fish;

        public static int More(int price) => Mathf.Max(price + 1, Mathf.RoundToInt(price * (100 + Percent) / 100f));

        /// <summary>What Noland pays for the next one of this kind on this day.</summary>
        public static int Price(SeaFish fish, SeaLog log, int day) => Dear(fish, log, day) ? More(fish.Price) : fish.Price;

        /// <summary>One was sold at that price.</summary>
        public static void Sold(SeaLog log, int day)
        {
            if (log.newsDay != day) (log.newsDay, log.newsSold) = (day, 0);
            log.newsSold++;
        }
    }
}
