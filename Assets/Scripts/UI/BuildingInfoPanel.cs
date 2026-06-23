using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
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
        [SerializeField] private TextMeshProUGUI synergyPreviewText;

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
                buildingIdText.text = BuildingDataCatalog.GetBuildingDisplayName(buildingId);
            }

            if (requiredHeartText != null)
            {
                requiredHeartText.text = ItemDatabase.GetItemDisplayName(requiredHeartId);
            }

            RefreshCostPreview();
            RefreshSynergyPreview();
            gameObject.SetActive(true);
        }

        public void UnlockCurrent()
        {
            bool ok = citySystem != null && citySystem.Unlock(currentBuildingId, currentHeartId);
            string dn = BuildingDataCatalog.GetBuildingDisplayName(currentBuildingId);
            SetStatus(ok
                ? $"Unlocked building: {dn}"
                : $"Failed unlock: {dn}");
            RefreshCostPreview();
        }

        public void UpgradeCurrentTier()
        {
            bool ok = citySystem != null && citySystem.UpgradeBuildingTier(currentBuildingId);
            int tier = citySystem != null ? citySystem.GetBuildingTier(currentBuildingId) : 0;
            string dn = BuildingDataCatalog.GetBuildingDisplayName(currentBuildingId);
            SetStatus(ok
                ? $"Upgraded {dn} to tier {tier}"
                : $"Failed tier upgrade: {dn}");
            RefreshCostPreview();
        }

        public void RepairCurrentBuilding()
        {
            bool ok = citySystem != null && citySystem.TryRepairDamagedBuilding(currentBuildingId);
            string dn = BuildingDataCatalog.GetBuildingDisplayName(currentBuildingId);
            SetStatus(ok
                ? $"Repaired building: {dn}"
                : $"Failed repair: {dn}");
            RefreshCostPreview();
        }

        private void RefreshSynergyPreview()
        {
            if (synergyPreviewText == null || string.IsNullOrWhiteSpace(currentBuildingId))
            {
                return;
            }

            synergyPreviewText.text = BuildingInfoPanelSynergyTabFormatBridge.FormatSection(currentBuildingId, string.Empty);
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
                string heartLabel = ItemDatabase.GetItemDisplayName(upgradeHeartId);
                SetPreviewText(upgradePreviewText, $"Next upgrade (Tier {targetTier}): {heartLabel} x{upgradeHeartAmount}");
            }
            else
            {
                SetPreviewText(upgradePreviewText, "Next upgrade: MAX tier or locked");
            }

            if (citySystem.TryGetRepairCost(currentBuildingId, out int goldCost, out string repairHeartId, out int repairHeartAmount))
            {
                string heartText = repairHeartAmount > 0
                    ? $", {ItemDatabase.GetItemDisplayName(repairHeartId)} x{repairHeartAmount}"
                    : string.Empty;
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
