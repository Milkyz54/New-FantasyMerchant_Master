using System.Collections.Generic;
using System.Text;
using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;

namespace FantasyMerchant.UI
{
    /// <summary>Text lines for <see cref="ItemDetailPanel"/> (left-click item).</summary>
    public static class ItemDetailPanelUiRules
    {
        public static string FormatTitle(string itemId, int upgradeTier = -1)
        {
            if (upgradeTier < 0)
            {
                return ItemDetailPanelDisplayResolver.ResolveTitle(itemId);
            }

            return Equipment.EquipmentUpgradeRules.FormatDisplayName(
                ItemDetailPanelDisplayResolver.ResolveTitle(itemId),
                upgradeTier);
        }

        public static string FormatBody(string itemId, int quantity, int upgradeTier = -1)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return string.Empty;
            }

            var lines = new List<string>(8);
            ItemDetailPanelDisplayResolver.AppendDetailLines(itemId, lines, upgradeTier);
            ItemDetailPanelFarmToolDurabilityBridge.AppendWarningLines(itemId, lines);
            ItemDetailPanelBuildingBuffBridge.AppendCityBuffLines(itemId, lines);
            ItemDetailPanelFoodEffectBridge.AppendEffectLines(itemId, lines);
            if (lines.Count == 0)
            {
                lines.Add($"ID: {itemId.Trim()}");
            }

            if (quantity > 1)
            {
                lines.Add($"Quantity: x{quantity}");
            }

            if (lines.Count == 0)
            {
                return "No details.";
            }

            var sb = new StringBuilder();
            for (int i = 0; i < lines.Count; i++)
            {
                if (i > 0)
                {
                    sb.AppendLine();
                }

                sb.Append(lines[i]);
            }

            return sb.ToString();
        }
    }
}
