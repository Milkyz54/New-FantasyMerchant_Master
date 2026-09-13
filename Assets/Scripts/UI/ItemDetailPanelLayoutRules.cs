using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Item detail popup layout — left side, tall panel (P2).</summary>
    public static class ItemDetailPanelLayoutRules
    {
        public static readonly Vector2 PanelSize = new Vector2(480f, 520f);
        public static readonly Vector2 AnchorMin = new Vector2(0f, 0.5f);
        public static readonly Vector2 AnchorMax = new Vector2(0f, 0.5f);
        public static readonly Vector2 Pivot = new Vector2(0f, 0.5f);
        public static readonly Vector2 AnchoredPosition = new Vector2(28f, 0f);
        public const float BodyFontSize = 17f;
    }
}
