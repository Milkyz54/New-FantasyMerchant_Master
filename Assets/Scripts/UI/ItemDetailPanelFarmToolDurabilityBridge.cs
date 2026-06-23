using System.Collections.Generic;
using FantasyMerchant.Economy;
using FantasyMerchant.Farm;

namespace FantasyMerchant.UI
{
    /// <summary>§A-5: broken/low durability warnings on <see cref="ItemDetailPanel"/> for farm tools.</summary>
    public static class ItemDetailPanelFarmToolDurabilityBridge
    {
        public static void AppendWarningLines(string itemId, List<string> lines)
        {
            if (lines == null || string.IsNullOrWhiteSpace(itemId))
            {
                return;
            }

            ItemDatabase.EnsureLoaded();
            if (!ItemDatabase.TryGetItem(itemId, out ItemDbEntry entry) || entry == null)
            {
                return;
            }

            if (!string.Equals(entry.category?.Trim(), "tool", System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            string warning = FarmToolDurabilityRules.FormatDetailWarningLine(itemId);
            if (!string.IsNullOrWhiteSpace(warning))
            {
                lines.Add(warning);
            }
        }
    }
}
