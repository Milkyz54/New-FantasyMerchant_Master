using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Utilities
{
    /// <summary>Small shop-row icons for MikChang blueprint lines (§U2 UI).</summary>
    public static class UtilityBlueprintShopUiSprites
    {
        public static Sprite GetIcon(string buildingCode)
        {
            return ShopPlaceholderSprites.GetOrCreate(
                string.IsNullOrWhiteSpace(buildingCode) ? "UT" : buildingCode.Trim(),
                64);
        }
    }
}
