using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>Dedicated slot for Ape loan shop on the CityIndoor commercial pad (away from other doors).</summary>
    public static class LoanSharkShopLayoutRules
    {
        public const string ShopRootName = "ApeLoanShop_Runtime";

        /// <summary>Last slot of the bottom shop row, beside the central avenue.</summary>
        public static readonly Vector3 ShopLocalOnCommercial = new Vector3(-6f, -9.9f, 0f) - CityIndoorCommercialZoneLayoutRules.ZoneCenter;

        public static readonly Vector3 FacadeLocalScale = new Vector3(2f, 1.6f, 1f);
        public static readonly Vector3 InteriorFloorScale = new Vector3(10f, 7f, 1f);
        public static readonly Vector3 FacadeLabelLocalOffset = new Vector3(0f, 1.1f, 0f);
        public const float FacadeLabelCharacterSize = 0.05f;
        public const int FacadeLabelFontSize = 32;
    }
}
