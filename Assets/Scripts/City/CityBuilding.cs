using FantasyMerchant.Core;
using FantasyMerchant.Map;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.City
{
    public class CityBuilding : MonoBehaviour
    {
        [SerializeField] private string buildingId = "AMUSEMENT_PARK";

        public string BuildingId => buildingId;

        public void SetBuildingIdForRuntime(string id)
        {
            if (!string.IsNullOrWhiteSpace(id))
            {
                buildingId = id.Trim();
            }
        }
        [SerializeField] private string requiredHeartId = "HEART_T1";
        [SerializeField] private KeyCode interactKey = KeyCode.E;
        [SerializeField] private BuildingInfoPanel buildingInfoPanel;
        [SerializeField] private MapZoneManager zoneManager;
        [SerializeField] private ZoneType requiredZone = ZoneType.City;

        private void Update()
        {
            if (GamePhaseManager.Current < GamePhase.Phase2)
            {
                return;
            }

            if (!FantasyMerchant.UI.ShortcutKeys.Down(interactKey))
            {
                return;
            }

            if (zoneManager != null && zoneManager.CurrentZone != requiredZone)
            {
                return;
            }

            if (buildingInfoPanel == null)
            {
                return;
            }

            buildingInfoPanel.Show(buildingId, requiredHeartId);
            WindowReach.Keep(this, buildingInfoPanel.gameObject);
        }
    }
}
