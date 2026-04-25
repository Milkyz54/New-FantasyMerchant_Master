using FantasyMerchant.City;
using TMPro;
using UnityEngine;

namespace FantasyMerchant.UI
{
    public class BuildingInfoPanel : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI buildingIdText;
        [SerializeField] private TextMeshProUGUI requiredHeartText;
        [SerializeField] private CityBuildingSystem citySystem;

        private string currentBuildingId;
        private string currentHeartId;

        public void Show(string buildingId, string requiredHeartId)
        {
            currentBuildingId = buildingId;
            currentHeartId = requiredHeartId;
            if (buildingIdText != null)
            {
                buildingIdText.text = buildingId;
            }

            if (requiredHeartText != null)
            {
                requiredHeartText.text = requiredHeartId;
            }

            gameObject.SetActive(true);
        }

        public void UnlockCurrent()
        {
            citySystem?.Unlock(currentBuildingId, currentHeartId);
        }
    }
}
