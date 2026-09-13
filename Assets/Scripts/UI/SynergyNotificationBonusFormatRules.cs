using FantasyMerchant.City;

namespace FantasyMerchant.UI
{
    /// <summary>§P4-C — short bonus line for synergy activate popup (e.g. +20% ResidentSpending).</summary>
    public static class SynergyNotificationBonusFormatRules
    {
        public static string FormatShortLine(BuildingSynergyPairJson pair)
        {
            if (pair == null)
            {
                return string.Empty;
            }

            return BuildingInfoPanelSynergyTabEnglishCopyRules.FormatBonusSummary(pair);
        }
    }
}
