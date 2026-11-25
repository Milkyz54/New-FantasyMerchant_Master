using System.Collections.Generic;
using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>
    /// V9 §21.2 (C02) — the single code path that damages buildings for overdue loan debt.
    /// Overdue &gt; 3 days (day 4): every placed BuildingDB building + every unlocked CityBuildingSystem building
    /// becomes damaged at once, without tier loss. Already damaged buildings are not hit again.
    /// Overdue ≥ 7: buildings that were already damaged before today lose one tier (minimum tier 1).
    /// Runs at most once per game day (guard persisted on CityBuildingSystem / save).
    /// </summary>
    public static class LoanApeSabotageExecutor
    {
        public const int TierDropFromOverdueDays = 7;

        public struct Result
        {
            public bool ran;
            public int newlyDamagedPlaced;
            public int newlyDamagedCity;
            public int tierDrops;

            public int NewlyDamagedTotal => newlyDamagedPlaced + newlyDamagedCity;
            public bool HasEffect => NewlyDamagedTotal > 0 || tierDrops > 0;
        }

        public static bool ShouldSabotage(int overdueDays)
        {
            return overdueDays > LoanDelinquencyActionRules.SabotageThresholdDays;
        }

        /// <summary>Resolves systems + current day and runs <see cref="Execute"/>.</summary>
        public static Result ExecuteForCurrentDay(CityBuildingSystem city, int overdueDays)
        {
            if (city == null)
            {
                city = Object.FindFirstObjectByType<CityBuildingSystem>(FindObjectsInactive.Include);
            }

            BuildingSystem buildings = BuildingSystem.Instance ??
                Object.FindFirstObjectByType<BuildingSystem>(FindObjectsInactive.Include);
            DailyCycleSystem cycle = DailyCycleSystem.Instance ??
                Object.FindFirstObjectByType<DailyCycleSystem>(FindObjectsInactive.Include);
            int dayIndex = cycle != null ? cycle.TotalDaysElapsed : -1;
            return Execute(city, buildings, overdueDays, dayIndex);
        }

        public static Result Execute(CityBuildingSystem city, BuildingSystem buildings, int overdueDays, int dayIndex)
        {
            Result result = default;
            if (!ShouldSabotage(overdueDays) || (city == null && buildings == null))
            {
                return result;
            }

            if (city != null && dayIndex >= 0 && city.LastApeSabotageDayIndex == dayIndex)
            {
                return result;
            }

            // Snapshot "already damaged before today" so a building damaged today never loses a tier the same day.
            List<string> previouslyDamagedPlaced = buildings != null ? buildings.GetDamagedPlacedGuids() : null;
            List<string> previouslyDamagedCity = city != null ? city.GetDamagedBuildingIds() : null;

            result.ran = true;
            if (buildings != null)
            {
                result.newlyDamagedPlaced = buildings.MarkAllPlacedDamaged().Count;
            }

            if (city != null)
            {
                result.newlyDamagedCity = city.ApplyApeSabotageToAllUnlocked().Count;
            }

            if (overdueDays >= TierDropFromOverdueDays)
            {
                if (buildings != null)
                {
                    result.tierDrops += buildings.DowngradeDamagedPlacedOneTier(previouslyDamagedPlaced);
                }

                if (city != null)
                {
                    result.tierDrops += city.DropTierForDamagedBuildings(previouslyDamagedCity);
                }
            }

            city?.MarkApeSabotageDay(dayIndex);
            Debug.Log(
                $"[LoanSharkApe] overdue={overdueDays} day={dayIndex} damagedPlaced+={result.newlyDamagedPlaced} " +
                $"damagedCity+={result.newlyDamagedCity} tierDrops={result.tierDrops}");
            return result;
        }
    }
}
