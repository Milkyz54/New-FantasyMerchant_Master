using UnityEngine;

namespace FantasyMerchant.Utilities
{
    /// <summary>Legacy marker holder — picking handled by <see cref="UtilityPlacedBuildingClickRouter"/>.</summary>
    public sealed class UtilityPlacedBuildingClickTarget : MonoBehaviour
    {
        [SerializeField] private string buildingCode = "UT001";

        public string BuildingCode => buildingCode;

        public void Configure(string code)
        {
            buildingCode = code?.Trim() ?? string.Empty;
            UtilityPlacedBuildingMarkerTag marker = GetComponent<UtilityPlacedBuildingMarkerTag>();
            if (marker == null)
            {
                marker = gameObject.AddComponent<UtilityPlacedBuildingMarkerTag>();
            }

            marker.Configure(buildingCode);
            BoxCollider2D box = GetComponent<BoxCollider2D>();
            if (box != null)
            {
                UtilityPlacedBuildingPointerRules.EnsurePickCollider(box);
            }
        }
    }
}
