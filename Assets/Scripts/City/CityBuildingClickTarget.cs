using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>Marker for mouse durability inspect — does not change physics colliders.</summary>
    [DisallowMultipleComponent]
    public sealed class CityBuildingClickTarget : MonoBehaviour
    {
        [SerializeField] private string buildingId = "CITY_MARKET_HALL";

        public string BuildingId => buildingId;

        public void Configure(string id)
        {
            if (!string.IsNullOrWhiteSpace(id))
            {
                buildingId = id.Trim();
            }
        }
    }
}
