namespace FantasyMerchant.Farm
{
    /// <summary>
    /// FT-2b: pure rule for which items count as an equippable farm tool. Derived from the gather
    /// specs so a tool is equippable exactly when some node kind requires it (Axe / Shovel / Sickle /
    /// Hoe). Watering can and other tools are intentionally excluded.
    /// </summary>
    public static class FarmToolEquipRules
    {
        public static bool IsEquippableFarmTool(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            string trimmed = itemId.Trim();
            foreach (FarmGatherKind kind in System.Enum.GetValues(typeof(FarmGatherKind)))
            {
                string required = FarmGatherRules.GetSpec(kind).RequiredToolId;
                if (!string.IsNullOrWhiteSpace(required) &&
                    string.Equals(required, trimmed, System.StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
