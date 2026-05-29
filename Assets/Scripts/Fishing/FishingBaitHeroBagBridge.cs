using FantasyMerchant.Farm;

namespace FantasyMerchant.Fishing
{
    /// <summary>Consume lake bait from active hero bag (§HS6c + §L10).</summary>
    public static class FishingBaitHeroBagBridge
    {
        public static int CountBait(string baitId)
        {
            return FarmPlotHeroBagBridge.CountItem(baitId);
        }

        public static bool TryRemoveBait(string baitId)
        {
            return FarmPlotHeroBagBridge.TryRemoveItem(baitId, 1);
        }
    }
}
