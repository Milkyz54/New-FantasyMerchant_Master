using System;
using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>
    /// The three R&D buildings (BuildingData §8) were sold for 10,000 / 25,000 / 100,000 gold and did nothing their
    /// card says. Placed, they now work: RD001 crops grow 50% faster for the 30 days its card gives it, RD002 doubles
    /// the chance of an Epic or Legendary hero from Zincrae (owner 2026-12-21), RD003 takes 40 off the city's carbon.
    /// </summary>
    public static class ResearchBuildingRules
    {
        public const string FertilizerId = "RD001";
        public const string HeroCrmId = "RD002";
        public const string SmokelessSteelId = "RD003";
        public const float FertilizerGrowthSpeed = 1.5f;
        public const int HeroCrmRareHeroWeight = 2;

        /// <summary>"30d" in secondaryEffect; "permanent" and everything else has no end.</summary>
        public static bool TryGetDurationDays(BuildingEntryJson def, out int days)
        {
            days = 0;
            string text = def?.secondaryEffect?.Trim();
            return !string.IsNullOrEmpty(text) && text.EndsWith("d", StringComparison.OrdinalIgnoreCase)
                && int.TryParse(text.Substring(0, text.Length - 1), out days) && days > 0;
        }

        public static bool IsActive(BuildingEntryJson def, int placedDay, int today)
        {
            return !TryGetDurationDays(def, out int days) || today - placedDay < days;
        }

        public static bool IsActiveNow(string buildingId)
        {
            BuildingSystem buildings = BuildingSystem.Instance;
            if (buildings == null || !BuildingDataCatalog.TryGetBuilding(buildingId, out BuildingEntryJson def))
            {
                return false;
            }

            int today = Today();
            foreach (BuildingSystem.PlacedBuilding p in buildings.GetPlacedBuildings())
            {
                if (p != null && !p.isDamaged && string.Equals(p.buildingId, buildingId, StringComparison.OrdinalIgnoreCase)
                    && IsActive(def, p.placedDay, today))
                {
                    return true;
                }
            }

            return false;
        }

        public static float FarmGrowthSpeedNow() => IsActiveNow(FertilizerId) ? FertilizerGrowthSpeed : 1f;

        public static int RareHeroWeightNow() => IsActiveNow(HeroCrmId) ? HeroCrmRareHeroWeight : 1;

        public static int Today()
        {
            DailyCycleSystem cycle = DailyCycleSystem.Instance;
            return cycle != null ? cycle.TotalDaysElapsed : 0;
        }
    }
}
