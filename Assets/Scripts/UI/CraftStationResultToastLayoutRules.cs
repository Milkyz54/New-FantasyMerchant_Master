using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Screen-top toast for craft / refine / repair (§WC-B).</summary>
    public static class CraftStationResultToastLayoutRules
    {
        public static readonly Vector2 ToastSize = new Vector2(480f, 52f);
        public static readonly Vector2 ScreenCenterOffset = new Vector2(0f, 120f);
        public static readonly Vector2 ScreenOffsetFromTop = new Vector2(0f, -248f);
        public const int FontSize = 16;
        public const int OverlayCanvasSortingOrder = short.MaxValue - 1;
    }
}
