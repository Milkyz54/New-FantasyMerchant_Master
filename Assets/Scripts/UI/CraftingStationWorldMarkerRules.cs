using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Visible craft-station marker matches hero placeholder size (§P1-C manual).</summary>
    public static class CraftingStationWorldMarkerRules
    {
        public const float PixelsPerUnit = 1f;
        public const int SortingOrder = 10;
        public static readonly Color MarkerColor = new Color(1f, 0.55f, 0.1f, 1f);
        public static readonly Vector2 ColliderSize = new Vector2(1.6f, 1.6f);

        public static bool NeedsMarkerRefresh(SpriteRenderer renderer)
        {
            if (renderer == null)
            {
                return true;
            }

            if (renderer.sprite == null)
            {
                return true;
            }

            return renderer.sprite.pixelsPerUnit > 10f
                || renderer.bounds.size.x < 0.75f;
        }
    }
}
