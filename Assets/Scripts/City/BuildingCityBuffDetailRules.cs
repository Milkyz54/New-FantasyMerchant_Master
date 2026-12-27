using System.Collections.Generic;

namespace FantasyMerchant.City
{
    /// <summary>Human-readable city buff lines for building item detail (P2).</summary>
    public static class BuildingCityBuffDetailRules
    {
        public static bool TryFindBuffRow(string buildingId, out AmusementBuffRowJson row)
        {
            row = null;
            BuildingDataCatalog.EnsureLoaded();
            BuildingCityBuffRootJson root = BuildingDataCatalog.CityBuff;
            if (string.IsNullOrWhiteSpace(buildingId) || root?.perBuilding == null)
            {
                return false;
            }

            string id = buildingId.Trim();
            for (int i = 0; i < root.perBuilding.Length; i++)
            {
                AmusementBuffRowJson candidate = root.perBuilding[i];
                if (candidate != null && string.Equals(candidate.buildingId, id, System.StringComparison.OrdinalIgnoreCase))
                {
                    row = candidate;
                    return true;
                }
            }

            return false;
        }

        public static void AppendDetailLines(string buildingId, List<string> lines)
        {
            if (lines == null || !TryFindBuffRow(buildingId, out AmusementBuffRowJson row))
            {
                return;
            }

            BuildingCityBuffRootJson root = BuildingDataCatalog.CityBuff;
            if (root?.caps == null)
            {
                return;
            }

            bool anyPerCopy = AppendPerCopyLines(row, lines);
            if (!anyPerCopy)
            {
                return;
            }

            AppendCityCapSummary(root.caps, lines);
        }

        private static bool AppendPerCopyLines(AmusementBuffRowJson row, List<string> lines)
        {
            bool any = false;
            lines.Add("City buff (per placed copy):");

            if (row.happinessPerCopy > 0)
            {
                lines.Add($"  • Happiness +{row.happinessPerCopy}");
                any = true;
            }

            if (row.atkPercentPerCopy > 0)
            {
                lines.Add($"  • ATK +{row.atkPercentPerCopy}%");
                any = true;
            }

            if (row.defPercentPerCopy > 0)
            {
                lines.Add($"  • DEF +{row.defPercentPerCopy}%");
                any = true;
            }

            if (row.critPercentPerCopy > 0)
            {
                lines.Add($"  • Crit +{row.critPercentPerCopy}%");
                any = true;
            }

            if (row.staminaRegenFlatPerCopy > 0)
            {
                lines.Add($"  • Stamina regen +{row.staminaRegenFlatPerCopy}/hour");
                any = true;
            }

            if (row.staminaPercentPerCopy > 0)
            {
                lines.Add($"  • Stamina +{row.staminaPercentPerCopy}%");
                any = true;
            }

            if (row.tourismPercentPerCopy > 0)
            {
                lines.Add($"  • Tourism +{row.tourismPercentPerCopy}%");
                any = true;
            }

            if (row.speedPercentPerCopy > 0)
            {
                lines.Add($"  • Move speed +{row.speedPercentPerCopy}%");
                any = true;
            }

            if (row.cooldownReducePercentPerCopy > 0)
            {
                lines.Add($"  • Hero swap cooldown -{row.cooldownReducePercentPerCopy}%");
                any = true;
            }

            if (row.allStatsPercentIfAny > 0)
            {
                int need = row.maxCopiesForAllStatsBonus > 0 ? row.maxCopiesForAllStatsBonus : 1;
                lines.Add($"  • ALL stats +{row.allStatsPercentIfAny}% ({need} placed)");
                any = true;
            }

            if (!any)
            {
                lines.RemoveAt(lines.Count - 1);
            }

            return any;
        }

        private static void AppendCityCapSummary(BuffCapsJson caps, List<string> lines)
        {
            lines.Add("City buff caps (all amusement stacks):");
            if (caps.happinessFlat > 0)
            {
                lines.Add($"  • Happiness +{caps.happinessFlat} max");
            }

            if (caps.atkPercent > 0)
            {
                lines.Add($"  • ATK +{caps.atkPercent}% max");
            }

            if (caps.defPercent > 0)
            {
                lines.Add($"  • DEF +{caps.defPercent}% max");
            }

            if (caps.critPercent > 0)
            {
                lines.Add($"  • Crit +{caps.critPercent}% max");
            }

            if (caps.staminaPercent > 0)
            {
                lines.Add($"  • Stamina +{caps.staminaPercent}% max");
            }

            if (caps.staminaRegenFlat > 0)
            {
                lines.Add($"  • Stamina regen +{caps.staminaRegenFlat}/hour max");
            }

            if (caps.tourismPercent > 0)
            {
                lines.Add($"  • Tourism +{caps.tourismPercent}% max");
            }

            if (caps.speedPercent > 0)
            {
                lines.Add($"  • Move speed +{caps.speedPercent}% max");
            }

            if (caps.cooldownReducePercent > 0)
            {
                lines.Add($"  • Swap cooldown -{caps.cooldownReducePercent}% max");
            }

            if (caps.allStatsPercent > 0)
            {
                lines.Add($"  • ALL stats +{caps.allStatsPercent}% max");
            }
        }
    }
}
