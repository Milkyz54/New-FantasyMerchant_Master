using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Top-down insets for Panel Q sections (§WC-B mockup v3).</summary>
    public static class EquipmentCharacterPanelSectionLayoutRules
    {
        public const float EquipZoneTopInset = 48f;
        public const float EquipZoneHeight = 360f;

        public const float BagHeaderTopInset = 412f;
        public static readonly Vector2 BagHeaderSize = new Vector2(460f, 22f);

        public const float BagScrollTopInset = 436f;
        public const float BagScrollHeight = 100f;

        public const float StatsTopInset = 542f;
        public static readonly Vector2 StatsLabelSize = new Vector2(460f, 28f);

        public const float FoodBuffTopInset = 574f;
        public static readonly Vector2 FoodBuffLabelSize = new Vector2(460f, 72f);

        public const float CityBuffTopInset = 650f;
        public static readonly Vector2 CityBuffLabelSize = new Vector2(460f, 88f);

        public const float DurabilityTopInset = 744f;
        public const float DurabilityHeight = 108f;

        public const float EquipHintTopInset = 888f;
        public static readonly Vector2 EquipHintSize = new Vector2(460f, 18f);

        public const float StatusTopInset = 912f;
        public static readonly Vector2 StatusLabelSize = new Vector2(460f, 18f);
    }
}
