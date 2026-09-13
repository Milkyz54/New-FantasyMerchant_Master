using FantasyMerchant.Economy;

namespace FantasyMerchant.Farm
{
    /// <summary>§A-1 LMB dispatch eligibility — FishingRod uses [F] only (R-13).</summary>
    public static class FarmToolSystemDispatchRules
    {
        public static bool CanDispatchLmbForSubType(FarmToolSubType subType) =>
            subType != FarmToolSubType.None && subType != FarmToolSubType.FishingRod;
    }
}
