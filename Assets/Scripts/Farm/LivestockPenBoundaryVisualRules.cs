using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>Visible fence tint on AF001 pen movement boundaries.</summary>
    public static class LivestockPenBoundaryVisualRules
    {
        private const string PenBoundaryRootName = "PenMovementBoundary";
        private static readonly Color FenceColor = new Color(0.58f, 0.38f, 0.18f, 0.9f);
        private static Texture2D _fenceWhite;

        public static void EnsurePenVisual(Transform penRoot)
        {
            if (penRoot == null)
            {
                return;
            }

            Transform boundary = penRoot.Find(PenBoundaryRootName);
            if (boundary == null)
            {
                return;
            }

            for (int i = 0; i < boundary.childCount; i++)
            {
                Transform wall = boundary.GetChild(i);
                if (wall == null || !wall.name.StartsWith("PenWall_", System.StringComparison.Ordinal))
                {
                    continue;
                }

                EnsureWallVisual(wall);
            }
        }

        private static void EnsureWallVisual(Transform wall)
        {
            SpriteRenderer sr = wall.GetComponent<SpriteRenderer>();
            if (sr == null)
            {
                sr = wall.gameObject.AddComponent<SpriteRenderer>();
            }

            if (sr.sprite == null)
            {
                sr.sprite = GetFenceSprite();
            }

            sr.color = FenceColor;
            sr.sortingOrder = 4;
        }

        private static Sprite GetFenceSprite()
        {
            if (_fenceWhite == null)
            {
                _fenceWhite = new Texture2D(1, 1, TextureFormat.RGBA32, false);
                _fenceWhite.SetPixel(0, 0, Color.white);
                _fenceWhite.Apply(false, false);
            }

            return Sprite.Create(_fenceWhite, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
        }
    }
}
