using System.Text;
using FantasyMerchant.Hero;

namespace FantasyMerchant.Economy
{
    /// <summary>English effect lines for food craft detail (§FC).</summary>
    public static class FoodCraftBuffEffectEnglishBridge
    {
        public static bool TryBuildFromOutputItem(string outputItemId, out string summary)
        {
            summary = null;
            if (FoodBuffRuntimeBridge.TryFormatEffectSummaryEnglish(outputItemId, out string buffLine))
            {
                summary = buffLine;
                return true;
            }

            if (!string.IsNullOrWhiteSpace(outputItemId) &&
                ItemDatabase.TryGetItem(outputItemId.Trim(), out ItemDbEntry entry) &&
                entry != null)
            {
                string instant = BuildInstantEnglish(entry);
                if (!string.IsNullOrWhiteSpace(instant))
                {
                    summary = instant;
                    return true;
                }
            }

            return false;
        }

        private static string BuildInstantEnglish(ItemDbEntry entry)
        {
            var parts = new StringBuilder();
            if (entry.hpBonus > 0)
            {
                parts.Append("Restore HP +").Append(entry.hpBonus).Append(" instantly");
            }

            if (entry.staminaBonus > 0)
            {
                if (parts.Length > 0)
                {
                    parts.Append(" · ");
                }

                parts.Append("Restore Stamina +").Append(entry.staminaBonus).Append(" instantly");
            }

            return parts.ToString();
        }
    }
}
