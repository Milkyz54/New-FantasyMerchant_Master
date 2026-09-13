using UnityEngine;

namespace FantasyMerchant.Utilities
{
    /// <summary>Marks a placed utility world marker for left-click upgrade panel (§U5).</summary>
    public sealed class UtilityPlacedBuildingMarkerTag : MonoBehaviour
    {
        [SerializeField] private string buildingCode = "UT001";

        public string BuildingCode => buildingCode;

        public void Configure(string code)
        {
            buildingCode = code?.Trim() ?? string.Empty;
        }
    }
}
