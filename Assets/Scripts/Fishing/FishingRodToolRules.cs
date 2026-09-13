using FantasyMerchant.Economy;

namespace FantasyMerchant.Fishing
{
    /// <summary>B-8a: common + rare fishing-rod ids for lake cast gate.</summary>
    public static class FishingRodToolRules
    {
        public const int CastDurabilityCost = 1;

        public static bool IsFishingRodItemId(string itemId) =>
            FarmFishingRodItemDbRules.IsFarmFishingRodItemId(itemId);

        public static bool IsFishingRodEquipped(string itemId) => IsFishingRodItemId(itemId);
    }
}
