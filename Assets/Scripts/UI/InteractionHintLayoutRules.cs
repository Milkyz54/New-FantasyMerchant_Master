using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Layout for world interaction hints (Design §8 / §P1-B).</summary>
    public static class InteractionHintLayoutRules
    {
        public static readonly Vector2 PanelSize = new Vector2(360f, 96f);
        public static readonly Vector3 WorldOffset = new Vector3(0f, 1.65f, 0f);
        public const float BobAmplitude = 0.1f;
        public const float BobSpeed = 2.4f;
        public const int OverlayCanvasSortingOrder = short.MaxValue - 18;
        public const int KeyFontSize = 22;
        public const int LabelFontSize = 17;
    }
}
