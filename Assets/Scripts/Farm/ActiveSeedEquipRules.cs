namespace FantasyMerchant.Farm
{
    /// <summary>C-1: pure rule — which bag items count as plantable seeds (CropData.csv registry).</summary>
    public static class ActiveSeedEquipRules
    {
        public static bool IsPlantableSeed(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            CropCatalog.EnsureLoaded();
            return CropCatalog.IsRegisteredPlantingItem(itemId.Trim());
        }
    }
}
