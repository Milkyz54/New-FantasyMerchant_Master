namespace FantasyMerchant.Economy
{
    /// <summary>First pad placement per buildingId → Merchant EXP (MP4).</summary>
    public static class MerchantExpBuildingPlaceBridge
    {
        public static void OnBuildingPlaced(string buildingId)
        {
            if (!MerchantExpMilestoneStore.TryMarkFirstPlace(buildingId))
            {
                return;
            }

            MerchantExpGrantBridge.TryGrant(MerchantExpRules.FirstBuildingPlaceExp, "building_place:" + buildingId);
        }
    }
}
