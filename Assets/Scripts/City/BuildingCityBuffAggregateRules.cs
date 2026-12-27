using System;
using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>Sum placed-building copies into capped city buff totals (P2 data + AM007–010).</summary>
    public static class BuildingCityBuffAggregateRules
    {
        public static bool TryCompute(
            BuildingCityBuffRootJson buffRoot,
            Func<string, int> getCountForBuildingId,
            out BuildingCityBuffTotals totals)
        {
            totals = default;
            if (buffRoot?.caps == null || buffRoot.perBuilding == null || getCountForBuildingId == null)
            {
                return false;
            }

            int happiness = 0;
            int atk = 0;
            int def = 0;
            int crit = 0;
            int stamina = 0;
            int themeAll = 0;
            int tourism = 0;
            int speed = 0;
            int cooldownReduce = 0;

            for (int i = 0; i < buffRoot.perBuilding.Length; i++)
            {
                AmusementBuffRowJson row = buffRoot.perBuilding[i];
                if (row == null || string.IsNullOrWhiteSpace(row.buildingId))
                {
                    continue;
                }

                int c = Mathf.Max(0, getCountForBuildingId(row.buildingId));
                if (c <= 0)
                {
                    continue;
                }

                happiness += row.happinessPerCopy * c;
                atk += row.atkPercentPerCopy * c;
                def += row.defPercentPerCopy * c;
                crit += row.critPercentPerCopy * c;
                stamina += row.staminaPercentPerCopy * c;
                tourism += row.tourismPercentPerCopy * c;
                speed += row.speedPercentPerCopy * c;
                cooldownReduce += row.cooldownReducePercentPerCopy * c;

                if (row.allStatsPercentIfAny > 0)
                {
                    int capCopies = Mathf.Max(1, row.maxCopiesForAllStatsBonus);
                    if (c >= capCopies)
                    {
                        themeAll = Mathf.Max(themeAll, row.allStatsPercentIfAny);
                    }
                }
            }

            BuffCapsJson caps = buffRoot.caps;
            totals = new BuildingCityBuffTotals
            {
                HappinessFlat = Mathf.Min(happiness, caps.happinessFlat),
                AtkPercent = Mathf.Min(atk, caps.atkPercent),
                DefPercent = Mathf.Min(def, caps.defPercent),
                CritPercent = Mathf.Min(crit, caps.critPercent),
                StaminaPercent = Mathf.Min(stamina, caps.staminaPercent),
                AllStatsPercent = Mathf.Min(themeAll, caps.allStatsPercent),
                TourismPercent = Mathf.Min(tourism, caps.tourismPercent),
                SpeedPercent = Mathf.Min(speed, caps.speedPercent),
                CooldownReducePercent = Mathf.Min(cooldownReduce, caps.cooldownReducePercent)
            };
            return true;
        }
    }
}
