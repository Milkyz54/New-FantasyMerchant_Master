namespace FantasyMerchant.Utilities
{
    /// <summary>Backfills inventory tokens when blueprint was unlocked before §U2 inventory grant existed.</summary>
    public static class UtilityBlueprintInventorySyncBridge
    {
        public static void SyncMissingTokens(UtilityBlueprintData data)
        {
            if (data?.entries == null)
            {
                return;
            }

            for (int i = 0; i < data.entries.Length; i++)
            {
                UtilityBlueprintEntry entry = data.entries[i];
                if (entry == null || string.IsNullOrWhiteSpace(entry.buildingCode))
                {
                    continue;
                }

                string code = entry.buildingCode.Trim();
                if (!UtilityBlueprintRegistry.IsUnlocked(code)
                    || UtilityBlueprintRegistry.IsBuilt(code))
                {
                    continue;
                }

                if (MikChangShopInventoryBridge.ResolveInventory()?.GetCount(code) > 0)
                {
                    continue;
                }

                MikChangShopInventoryBridge.GrantBlueprintToken(code);
            }
        }
    }
}
