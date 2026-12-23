using FantasyMerchant.Fishing;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>§L10 — ร้าน Noland + สะพานยื่นทะเล + จุดตกปลา (local ใต้ ForestRoot).</summary>
    public static class LakeZoneContentLayoutRules
    {
        public const string ShopRootName = "NolandShop";
        public const string BridgeRootName = "LakeFishingBridge";
        public const string FishingSpotsRootName = "LakeFishingSpots";

        public static readonly Vector3 NolandShopLocalPosition = new Vector3(-14f, 1f, 0f);
        public static readonly Vector3 NolandShopBuildingScale = new Vector3(9f, 5.5f, 1f);
        public static readonly Color NolandShopBuildingColor = new Color(0.55f, 0.42f, 0.28f, 1f);

        /// <summary>ประตูร้าน — กด E เข้า interior.</summary>
        public static readonly Vector3 NolandShopDoorLocalPosition = new Vector3(0.5f, -0.2f, 0f);

        public static readonly Vector3 BridgeRootLocalPosition = new Vector3(6f, -5f, 0f);
        public static readonly Vector3 BridgePlankScale = new Vector3(3.5f, 1.2f, 1f);
        public static readonly Color BridgePlankColor = new Color(0.45f, 0.32f, 0.18f, 1f);

        /// <summary>A straight walk out from the beach, and a deck three planks deep at its end. The picture is Doc/Dev/PixelArt/pier.py.</summary>
        public static readonly Vector3[] BridgePlankLocalOffsets =
        {
            new Vector3(0f, 0f, 0f),
            new Vector3(3.2f, 0f, 0f),
            new Vector3(6.4f, 0f, 0f),
            new Vector3(9.6f, 0f, 0f),
            new Vector3(12.8f, 1.2f, 0f),
            new Vector3(12.8f, 0f, 0f),
            new Vector3(12.8f, -1.2f, 0f),
        };

        /// <summary>Where the pier's picture begins, on the middle line of the walk.</summary>
        public static readonly Vector2 PierPictureLocal = new Vector2(-2.25f, 0f);

        /// <summary>จุดตกปลาบนปลายสะพาน (local ใต้ LakeFishingBridge).</summary>
        public static readonly Vector3 FishingSpotsRootLocalPosition = new Vector3(9.5f, -0.2f, 0f);
        public static readonly Vector3 FishingSpotCommonLocal = new Vector3(0.5f, 0.35f, 0f);
        public static readonly Vector3 FishingSpotRareLocal = new Vector3(2.8f, 0.1f, 0f);
        public static readonly Vector3 FishingSpotLegendaryLocal = new Vector3(5.2f, -0.15f, 0f);
        public static readonly Vector3 FishingSpotScale = new Vector3(2.2f, 2.2f, 1f);

        public static FishRarity RarityForSpotName(string spotName)
        {
            if (string.Equals(spotName, "FishingSpot_Legendary", System.StringComparison.Ordinal))
            {
                return FishRarity.Legendary;
            }

            if (string.Equals(spotName, "FishingSpot_Rare", System.StringComparison.Ordinal))
            {
                return FishRarity.Rare;
            }

            return FishRarity.Common;
        }
    }
}
