using FantasyMerchant.City;
using FantasyMerchant.Utilities;
using TMPro;

namespace FantasyMerchant.UI
{
    public static class EconomyDashboardUtilityTourismBridge
    {
        public static void ApplyTourismLine(TextMeshProUGUI tourismText, int baseVisitors, bool isNight)
        {
            if (tourismText == null)
            {
                return;
            }

            if (isNight)
            {
                tourismText.text = "Tourism\n0 v (night)";
                return;
            }

            float transportScale = UtilityUbServicesAccessBridge.GetTourismMultiplier();
            float sanitationScale = 1f;
            UtilitiesManager manager = UtilitiesManager.Instance;
            if (manager?.Sanitation != null)
            {
                sanitationScale = manager.Sanitation.GetTourismMultiplier();
            }

            float buildingTourismScale = BuildingCityBuffTourismBridge.GetTourismMultiplier();
            int scaled = UnityEngine.Mathf.RoundToInt(
                baseVisitors * transportScale * sanitationScale * buildingTourismScale);
            TransportService transport = UtilityUbServicesAccessBridge.GetTransport();
            int transportTier = transport != null ? transport.Tier : 0;
            string tierHint = transportTier >= 1 ? $" · T{transportTier} ×{transportScale:0.##}" : string.Empty;
            tourismText.text = $"Tourism\n{scaled} v{tierHint}";
            tourismText.color = UnityEngine.Color.white;
        }
    }
}
