using System.Collections.Generic;
using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>
    /// V9 §21.2 (C02, rev 63) — the single code path that damages buildings for overdue loan debt.
    /// Overdue &gt; 3 days (day 4 on): the Ape damages ONE random owned building per day that is not damaged yet.
    /// No tier loss ever; the player repairs it. Already damaged buildings are never hit again; when every
    /// eligible building is damaged nothing more happens. Runs at most once per game day (guard persisted
    /// on <see cref="CityBuildingSystem.LastApeSabotageDayIndex"/>). The walk-in animation is visual only.
    /// </summary>
    public static class LoanApeSabotageExecutor
    {
        public struct Result
        {
            public bool ran;
            /// <summary>Instance guid of the placed BuildingDB building damaged today (empty if none).</summary>
            public string damagedPlacedGuid;
            /// <summary>CityBuildingSystem (heart-unlocked) id damaged today (empty if none).</summary>
            public string damagedCityBuildingId;

            public int NewlyDamagedTotal =>
                (string.IsNullOrEmpty(damagedPlacedGuid) ? 0 : 1) + (string.IsNullOrEmpty(damagedCityBuildingId) ? 0 : 1);

            public bool HasEffect => NewlyDamagedTotal > 0;
        }

        /// <summary>What the last run broke, so that the walk-in goes to that very building. Not saved.</summary>
        public static Result Latest { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Forget() => Latest = default;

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

        /// <param name="rng">Optional deterministic RNG (tests). Null = UnityEngine.Random.</param>
        public static Result Execute(
            CityBuildingSystem city,
            BuildingSystem buildings,
            int overdueDays,
            int dayIndex,
            System.Random rng = null)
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

            result.ran = true;
            Latest = result;
            city?.MarkApeSabotageDay(dayIndex);

            List<string> placedCandidates = CollectPlacedCandidates(buildings);
            List<string> cityCandidates = city != null ? city.GetUndamagedUnlockedBuildingIds() : new List<string>();
            int total = placedCandidates.Count + cityCandidates.Count;
            if (total == 0)
            {
                Debug.Log($"[LoanSharkApe] overdue={overdueDays} day={dayIndex} — every eligible building already damaged.");
                return result;
            }

            int pick = rng != null ? rng.Next(total) : Random.Range(0, total);
            if (pick < placedCandidates.Count)
            {
                string guid = placedCandidates[pick];
                if (buildings.SetPlacedDamaged(guid, true))
                {
                    result.damagedPlacedGuid = guid;
                }
            }
            else
            {
                string id = city.ApplyApeSabotageToBuildingId(cityCandidates[pick - placedCandidates.Count]);
                result.damagedCityBuildingId = id ?? string.Empty;
            }

            Latest = result;
            Debug.Log(
                $"[LoanSharkApe] overdue={overdueDays} day={dayIndex} damagedPlaced='{result.damagedPlacedGuid}' " +
                $"damagedCity='{result.damagedCityBuildingId}' candidates={total}");
            return result;
        }

        private static List<string> CollectPlacedCandidates(BuildingSystem buildings)
        {
            var guids = new List<string>();
            if (buildings == null)
            {
                return guids;
            }

            IReadOnlyList<BuildingSystem.PlacedBuilding> placed = buildings.GetPlacedBuildings();
            for (int i = 0; i < placed.Count; i++)
            {
                BuildingSystem.PlacedBuilding p = placed[i];
                if (p == null || p.isDamaged || string.IsNullOrWhiteSpace(p.instanceGuid)
                    || !LoanApeSabotageTargetRules.IsEligibleBuildingDbTarget(p.buildingId))
                {
                    continue;
                }

                guids.Add(p.instanceGuid);
            }

            return guids;
        }
    }
}
