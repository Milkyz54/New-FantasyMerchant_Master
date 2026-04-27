using FantasyMerchant.City;
using FantasyMerchant.Core;
using TMPro;
using UnityEngine;

namespace FantasyMerchant.UI
{
    public class BuildingInfoPanel : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI buildingIdText;
        [SerializeField] private TextMeshProUGUI requiredHeartText;
        [SerializeField] private TextMeshProUGUI upgradePreviewText;
        [SerializeField] private TextMeshProUGUI repairPreviewText;
        [SerializeField] private CityBuildingSystem citySystem;

        private string currentBuildingId;
        private string currentHeartId;
        [SerializeField] private TextMeshProUGUI statusText;

        private void OnEnable()
        {
            GamePhaseManager.OnPhaseChanged += HandlePhaseChanged;
            HandlePhaseChanged(GamePhaseManager.Current);
        }

        private void OnDisable()
        {
            GamePhaseManager.OnPhaseChanged -= HandlePhaseChanged;
        }

        public void Show(string buildingId, string requiredHeartId)
        {
            if (GamePhaseManager.Current < GamePhase.Phase2)
            {
                return;
            }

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

            RefreshCostPreview();
            gameObject.SetActive(true);
        }

        public void UnlockCurrent()
        {
            bool ok = citySystem != null && citySystem.Unlock(currentBuildingId, currentHeartId);
            SetStatus(ok
                ? $"Unlocked building: {currentBuildingId}"
                : $"Failed unlock: {currentBuildingId}");
            RefreshCostPreview();
        }

        public void UpgradeCurrentTier()
        {
            bool ok = citySystem != null && citySystem.UpgradeBuildingTier(currentBuildingId);
            int tier = citySystem != null ? citySystem.GetBuildingTier(currentBuildingId) : 0;
            SetStatus(ok
                ? $"Upgraded {currentBuildingId} to tier {tier}"
                : $"Failed tier upgrade: {currentBuildingId}");
            RefreshCostPreview();
        }

        public void RepairCurrentBuilding()
        {
            bool ok = citySystem != null && citySystem.TryRepairDamagedBuilding(currentBuildingId);
            SetStatus(ok
                ? $"Repaired building: {currentBuildingId}"
                : $"Failed repair: {currentBuildingId}");
            RefreshCostPreview();
        }

        private void RefreshCostPreview()
        {
            if (citySystem == null || string.IsNullOrWhiteSpace(currentBuildingId))
            {
                SetPreviewText(upgradePreviewText, "Next upgrade: N/A");
                SetPreviewText(repairPreviewText, "Repair cost: N/A");
                return;
            }

            if (citySystem.TryGetNextUpgradeCost(currentBuildingId, out int targetTier, out string upgradeHeartId, out int upgradeHeartAmount))
            {
                SetPreviewText(upgradePreviewText, $"Next upgrade (Tier {targetTier}): {upgradeHeartId} x{upgradeHeartAmount}");
            }
            else
            {
                SetPreviewText(upgradePreviewText, "Next upgrade: MAX tier or locked");
            }

            if (citySystem.TryGetRepairCost(currentBuildingId, out int goldCost, out string repairHeartId, out int repairHeartAmount))
            {
                string heartText = repairHeartAmount > 0 ? $", {repairHeartId} x{repairHeartAmount}" : string.Empty;
                SetPreviewText(repairPreviewText, $"Repair cost: Gold {goldCost}{heartText}");
            }
            else
            {
                SetPreviewText(repairPreviewText, "Repair cost: no damage");
            }
        }

        private static void SetPreviewText(TextMeshProUGUI label, string value)
        {
            if (label != null)
            {
                label.text = value;
            }
        }

        private void SetStatus(string message)
        {
            if (statusText != null)
            {
                statusText.text = message;
            }

            Debug.Log($"[BuildingInfoPanel] {message}");
        }

        private void HandlePhaseChanged(GamePhase phase)
        {
            gameObject.SetActive(phase >= GamePhase.Phase2);
        }
    }
}
