namespace FantasyMerchant.Economy
{
    /// <summary>First NPC building purchase → Merchant EXP (MP4).</summary>
    public static class MerchantExpBuildingBuyBridge
    {
        public static void OnBuildingPurchased(string buildingId)
        {
            if (!MerchantExpMilestoneStore.TryMarkFirstBuy(buildingId))
            {
                return;
            }

            MerchantExpGrantBridge.TryGrant(MerchantExpRules.FirstBuildingBuyExp, "building_buy:" + buildingId);
        }
    }
}
