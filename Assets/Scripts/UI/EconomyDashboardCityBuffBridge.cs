using FantasyMerchant.City;
using TMPro;

namespace FantasyMerchant.UI
{
    /// <summary>Dashboard (L) — active city amusement buff summary (P2).</summary>
    public static class EconomyDashboardCityBuffBridge
    {
        public static void ApplyCityBuffBlock(TextMeshProUGUI cityBuffText)
        {
            if (cityBuffText == null)
            {
                return;
            }

            cityBuffText.text = BuildingCityBuffActiveDisplayRules.BuildDashboardBlock();
            cityBuffText.color = BuildingCityBuffActiveDisplayRules.HasAnyActiveBuff()
                ? new UnityEngine.Color(0.85f, 0.92f, 1f, 1f)
                : new UnityEngine.Color(0.65f, 0.7f, 0.75f, 1f);
        }
    }
}
