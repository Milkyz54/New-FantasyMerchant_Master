using FantasyMerchant.Environment;
using FantasyMerchant.Farm;

namespace FantasyMerchant.Fishing
{
    /// <summary>B-8b: winter frozen common lake spots (design: บางจุดน้ำแข็งตัว).</summary>
    public static class FishingSpotWinterHintRules
    {
        public const string FrozenHintEn = "Water is frozen — cannot fish";
        public const string CastHintEn = "Cast line";

        public static bool IsFrozenInWinter(FishRarity zoneRarity, SeasonType season)
        {
            return season == SeasonType.Winter && zoneRarity == FishRarity.Common;
        }

        public static bool IsSpotFrozen(FishingSpot spot, SeasonType season)
        {
            return spot != null && IsFrozenInWinter(spot.ZoneRarity, season);
        }

        public static string ResolveCastHintLabel(FishRarity zoneRarity, SeasonType season)
        {
            return IsFrozenInWinter(zoneRarity, season) ? FrozenHintEn : CastHintEn;
        }

        public static SeasonType ResolveCurrentSeason()
        {
            DailyCycleSystem cycle = UnityEngine.Object.FindFirstObjectByType<DailyCycleSystem>(
                UnityEngine.FindObjectsInactive.Include);
            DailyCycleEnvironmentSnapshot.GetForDailyCycle(cycle, out SeasonType season, out _);
            return season;
        }
    }
}
