using FantasyMerchant.Environment;

namespace FantasyMerchant.Farm
{
    /// <summary>What one morning did to one tile's fungus.</summary>
    public enum WorldFarmTileFungusOutcome
    {
        None = 0,
        Infected = 1,
        Progressed = 2,
        CropKilled = 3
    }

    /// <summary>
    /// Season plan §9 on the hoe-tilled tiles. The fungus rules were only ever wired to the FP001 plot, which
    /// FarmEnhancement v1.3 took out of the shop ("ต้องขุดด้วยจอบเท่านั้น"), so no fungus could happen in a new
    /// game. Owner 2026-12-21: put it on the hoe tiles and sell the fungicide. Same numbers as the plot through
    /// <see cref="SeasonalFungusRules"/>: 30% (50% while any plot is sick) the morning after HeavyRain,
    /// days 3–4 half harvest, day 5 the crop dies.
    /// </summary>
    public static class WorldFarmTileFungusRules
    {
        /// <summary>
        /// One morning for one tile. A new infection needs the rainy season and a HeavyRain day before it; an
        /// infection already there keeps getting worse whatever the season, as §9.2 counts days, not seasons.
        /// </summary>
        public static WorldFarmTileFungusOutcome MorningTick(
            ref FungusSeverity severity,
            ref int daysSinceInfection,
            bool hasCrop,
            SeasonType season,
            WeatherType previousDayWeather,
            int infectionChancePercent,
            int roll0To99)
        {
            if (!hasCrop)
            {
                severity = FungusSeverity.None;
                daysSinceInfection = 0;
                return WorldFarmTileFungusOutcome.None;
            }

            if (severity != FungusSeverity.None)
            {
                daysSinceInfection++;
                severity = SeasonalFungusRules.GetSeverityForDays(daysSinceInfection);
                if (SeasonalFungusRules.ShouldKillCrop(severity))
                {
                    severity = FungusSeverity.None;
                    daysSinceInfection = 0;
                    return WorldFarmTileFungusOutcome.CropKilled;
                }

                return WorldFarmTileFungusOutcome.Progressed;
            }

            if (SeasonalFungusRules.IsRainySeasonFungusContext(season)
                && SeasonalFungusRules.WasHeavyRainDay(previousDayWeather)
                && SeasonalFungusRules.RollInfects(roll0To99, infectionChancePercent))
            {
                daysSinceInfection = 1;
                severity = FungusSeverity.Initial;
                return WorldFarmTileFungusOutcome.Infected;
            }

            return WorldFarmTileFungusOutcome.None;
        }

        /// <summary>The same tile on the same day always rolls the same, so a reload cannot re-roll a morning.</summary>
        public static int RollFor(int dayIndex, int cellX, int cellY)
        {
            unchecked
            {
                int hash = (dayIndex * 73856093) ^ (cellX * 19349663) ^ (cellY * 83492791);
                return (hash & 0x7fffffff) % 100;
            }
        }

        /// <summary>Only a growing crop takes the fungicide; a ripe one is simply harvested.</summary>
        public static bool CanTreat(WorldFarmTileState state, FungusSeverity severity)
        {
            return severity != FungusSeverity.None
                && (state == WorldFarmTileState.Seeded || state == WorldFarmTileState.Growing);
        }

        /// <summary>"Seed Shop, 20 G" — read from the fungicide's own ItemDB row, so the hints follow the data.</summary>
        public static string FungicideShopText()
        {
            FantasyMerchant.Economy.ItemDatabase.EnsureLoaded();
            if (!FantasyMerchant.Economy.ItemDatabase.TryGetItem(SeasonalFungusRules.FungicideItemId, out FantasyMerchant.Economy.ItemDbEntry e)
                || e == null || string.IsNullOrWhiteSpace(e.npcShopId))
            {
                return "shop";
            }

            string shop = System.Text.RegularExpressions.Regex.Replace(e.npcShopId.Trim(), "(?<=[a-z])(?=[A-Z])", " ");
            return e.npcBuyPrice > 0 ? shop + ", " + e.npcBuyPrice + " G" : shop;
        }

        public static string DescribeMorning(int infected, int killed)
        {
            if (infected <= 0 && killed <= 0)
            {
                return null;
            }

            string text = string.Empty;
            if (infected > 0)
            {
                text = infected == 1
                    ? "Fungus on 1 crop after the heavy rain! Treat it with Fungicide (" + FungicideShopText() + ")."
                    : $"Fungus on {infected} crops after the heavy rain! Treat them with Fungicide ({FungicideShopText()}).";
            }

            if (killed > 0)
            {
                string died = killed == 1 ? "1 crop died from fungus." : $"{killed} crops died from fungus.";
                text = text.Length == 0 ? died : text + " " + died;
            }

            return text;
        }
    }
}
