using FantasyMerchant.Equipment;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Refine tab hint copy — success % and risk warning (§WC-C).</summary>
    public static class NpcCraftWorkstationRefineDetailUxBridge
    {
        public static string BuildRefineHint(string itemId, int currentTier)
        {
            if (!EquipmentUpgradeRules.CanUpgrade(currentTier))
            {
                return "Already at max refine tier (+"
                    + EquipmentUpgradeDataV13Rules.GetMaxTier() + ").";
            }

            int cost = EquipmentUpgradeRules.GetUpgradeCostGold(itemId, currentTier);
            int nextTier = currentTier + 1;
            var lines = new System.Collections.Generic.List<string>
            {
                "Refine cost: " + cost + " G."
            };

            if (EquipmentUpgradeDataV13Rules.IsRiskTier(currentTier))
            {
                int pct = Mathf.RoundToInt(EquipmentUpgradeDataV13Rules.GetSuccessRate(currentTier) * 100f);
                lines.Add("RISK ZONE (+" + currentTier + " -> +" + nextTier + "): "
                    + pct + "% success.");
                lines.Add("On fail: tier -1 (regression).");
            }
            else
            {
                lines.Add("Safe zone (+" + currentTier + " -> +" + nextTier + "): 100% success.");
            }

            return string.Join("\n", lines);
        }
    }
}
