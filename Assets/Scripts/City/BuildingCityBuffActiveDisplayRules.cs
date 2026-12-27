using System.Collections.Generic;
using System.Text;

namespace FantasyMerchant.City
{
    /// <summary>Active city amusement buff text for Q panel and dashboard (P2).</summary>
    public static class BuildingCityBuffActiveDisplayRules
    {
        public static bool HasAnyActiveBuff()
        {
            return BuildingCityBuffP2RuntimeStore.AtkPercent > 0
                || BuildingCityBuffP2RuntimeStore.DefPercent > 0
                || BuildingCityBuffP2RuntimeStore.CritPercent > 0
                || BuildingCityBuffP2RuntimeStore.StaminaPercent > 0
                || BuildingCityBuffP2RuntimeStore.AllStatsPercent > 0
                || BuildingCityBuffP2RuntimeStore.TourismPercent > 0
                || BuildingCityBuffP2RuntimeStore.SpeedPercent > 0
                || BuildingCityBuffP2RuntimeStore.CooldownReducePercent > 0
                || BuildingCityBuffP2RuntimeStore.HappinessFlat > 0;
        }

        public static string BuildHeroSpecialBuffBlock()
        {
            if (!HasAnyActiveBuff())
            {
                return string.Empty;
            }

            var lines = new List<string>(8) { "★ City buffs (amusement placed)" };
            AppendHeroCombatLines(lines);
            AppendHeroUtilityLines(lines);
            return JoinLines(lines);
        }

        public static string BuildDashboardBlock()
        {
            if (!HasAnyActiveBuff())
            {
                return "City buffs: none (place amusement buildings)";
            }

            var lines = new List<string>(6) { "City buffs (active):" };
            if (BuildingCityBuffP2RuntimeStore.HappinessFlat > 0)
            {
                lines.Add($"  Sentiment +{BuildingCityBuffP2RuntimeStore.HappinessFlat} from buildings");
            }

            if (BuildingCityBuffP2RuntimeStore.TourismPercent > 0)
            {
                lines.Add($"  Tourism visitors x{BuildingCityBuffTourismBridge.GetTourismMultiplier():0.##}");
            }

            AppendHeroCombatLines(lines, "  ");
            if (BuildingCityBuffP2RuntimeStore.SpeedPercent > 0)
            {
                lines.Add($"  Hero move speed +{BuildingCityBuffP2RuntimeStore.SpeedPercent}%");
            }

            if (BuildingCityBuffP2RuntimeStore.CooldownReducePercent > 0)
            {
                lines.Add($"  Hero swap CD -{BuildingCityBuffP2RuntimeStore.CooldownReducePercent}%");
            }

            return JoinLines(lines);
        }

        private static void AppendHeroCombatLines(List<string> lines, string prefix = "")
        {
            if (BuildingCityBuffP2RuntimeStore.AtkPercent > 0)
            {
                lines.Add($"{prefix}ATK +{BuildingCityBuffP2RuntimeStore.AtkPercent}%");
            }

            if (BuildingCityBuffP2RuntimeStore.DefPercent > 0)
            {
                lines.Add($"{prefix}DEF +{BuildingCityBuffP2RuntimeStore.DefPercent}%");
            }

            if (BuildingCityBuffP2RuntimeStore.CritPercent > 0)
            {
                lines.Add($"{prefix}Crit +{BuildingCityBuffP2RuntimeStore.CritPercent}%");
            }

            if (BuildingCityBuffP2RuntimeStore.StaminaPercent > 0)
            {
                lines.Add($"{prefix}Stamina +{BuildingCityBuffP2RuntimeStore.StaminaPercent}%");
            }

            if (BuildingCityBuffP2RuntimeStore.AllStatsPercent > 0)
            {
                lines.Add($"{prefix}ALL stats +{BuildingCityBuffP2RuntimeStore.AllStatsPercent}%");
            }
        }

        private static void AppendHeroUtilityLines(List<string> lines)
        {
            if (BuildingCityBuffP2RuntimeStore.SpeedPercent > 0)
            {
                lines.Add($"Move speed +{BuildingCityBuffP2RuntimeStore.SpeedPercent}%");
            }

            if (BuildingCityBuffP2RuntimeStore.CooldownReducePercent > 0)
            {
                lines.Add($"Swap cooldown -{BuildingCityBuffP2RuntimeStore.CooldownReducePercent}%");
            }
        }

        private static string JoinLines(List<string> lines)
        {
            if (lines == null || lines.Count == 0)
            {
                return string.Empty;
            }

            var sb = new StringBuilder();
            for (int i = 0; i < lines.Count; i++)
            {
                if (i > 0)
                {
                    sb.AppendLine();
                }

                sb.Append(lines[i]);
            }

            return sb.ToString();
        }
    }
}
