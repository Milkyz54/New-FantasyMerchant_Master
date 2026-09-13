using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>RO-style crafting workstation layout (§HS9b).</summary>
    public static class NpcCraftWorkstationLayoutRules
    {
        public static readonly Vector2 PanelSize = new Vector2(520f, 600f);
        public const int CanvasSortOrder = short.MaxValue - 16;

        public static readonly Color PanelBg = new Color(0.94f, 0.96f, 0.99f, 0.98f);
        public static readonly Color AccentBlue = new Color(0.22f, 0.48f, 0.82f, 1f);
        public static readonly Color ListRowBg = new Color(0.88f, 0.91f, 0.96f, 0.95f);
        public static readonly Color ListRowSelected = new Color(0.72f, 0.84f, 0.98f, 1f);
        public static readonly Color DetailPanelBg = new Color(0.98f, 0.99f, 1f, 1f);
        public static readonly Color ActionButton = new Color(0.2f, 0.52f, 0.88f, 1f);
        public static readonly Color ActionDisabled = new Color(0.65f, 0.68f, 0.72f, 0.9f);

        public const float DetailIconTopInset = 10f;
        public const float DetailIconSize = 80f;
        public const float DetailBannerHeight = 26f;
        public const float DetailGapAfterIcon = 12f;
        public const float DetailGapAfterBanner = 44f;
        public const float DetailCompareBlockHeight = 108f;
        public const float DetailEffectBottom = 162f;
        public const float DetailEffectHeight = 52f;
        public const float DetailHintBottom = 102f;
        public const float DetailActionBottom = 44f;
        public const float PanelStatusDetailOffsetX = 118f;
        public const float PanelStatusBottomInset = 8f;

        public static float DetailBannerTopY =>
            DetailIconTopInset + DetailIconSize + DetailGapAfterIcon;

        public static float DetailCompareTopY =>
            DetailBannerTopY + DetailBannerHeight + DetailGapAfterBanner;
    }
}
