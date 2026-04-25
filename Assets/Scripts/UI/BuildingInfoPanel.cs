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
        [SerializeField] private TextMeshProUGUI statusText;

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
            bool ok = citySystem != null && citySystem.Unlock(currentBuildingId, currentHeartId);
            SetStatus(ok
                ? $"Unlocked building: {currentBuildingId}"
                : $"Failed unlock: {currentBuildingId}");
        }

        public void UpgradeCurrentTier()
        {
            bool ok = citySystem != null && citySystem.UpgradeBuildingTier(currentBuildingId);
            int tier = citySystem != null ? citySystem.GetBuildingTier(currentBuildingId) : 0;
            SetStatus(ok
                ? $"Upgraded {currentBuildingId} to tier {tier}"
                : $"Failed tier upgrade: {currentBuildingId}");
        }

        public void RepairCurrentBuilding()
        {
            bool ok = citySystem != null && citySystem.TryRepairDamagedBuilding(currentBuildingId);
            SetStatus(ok
                ? $"Repaired building: {currentBuildingId}"
                : $"Failed repair: {currentBuildingId}");
        }

        private void SetStatus(string message)
        {
            if (statusText != null)
            {
                statusText.text = message;
            }

            Debug.Log($"[BuildingInfoPanel] {message}");
        }
    }
}
