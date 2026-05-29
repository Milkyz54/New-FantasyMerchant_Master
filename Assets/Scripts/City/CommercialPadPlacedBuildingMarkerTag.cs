using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>World marker for player-placed commercial-pad buildings (click + store-to-bag).</summary>
    public sealed class CommercialPadPlacedBuildingMarkerTag : MonoBehaviour
    {
        [SerializeField] private string buildingId = string.Empty;
        [SerializeField] private string instanceGuid = string.Empty;

        public string BuildingId => buildingId;
        public string InstanceGuid => instanceGuid;

        public void Configure(string id, string guid)
        {
            buildingId = id?.Trim() ?? string.Empty;
            instanceGuid = guid?.Trim() ?? string.Empty;
        }
    }
}
