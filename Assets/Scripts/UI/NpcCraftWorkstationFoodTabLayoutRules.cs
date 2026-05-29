using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Food-tab workstation layout — taller panel, footer clear of list (§FC).</summary>
    public static class NpcCraftWorkstationFoodTabLayoutRules
    {
        public static readonly Vector2 PanelSize = new Vector2(760f, 720f);
        public const float FooterHeight = 56f;
        public const float ListWidth = 248f;
        public const float DetailWidth = 400f;
        public const float ListOffsetX = -178f;
        public const float DetailOffsetX = 178f;
        public static readonly Vector2 CloseButtonPosition = new Vector2(198f, 0f);
        public static readonly Vector2 CloseButtonSize = new Vector2(160f, 36f);
        public const float ListContentYOffset = 48f;
        public const float ListRowHeight = 40f;
        public const int ListRowFontSize = 15;

        public static float GetBodySplitHeight() => PanelSize.y - 188f - FooterHeight;
    }
}
