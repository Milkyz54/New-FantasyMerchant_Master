using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>Visible wall colliders around a shop interior play area.</summary>
    public static class ShopInteriorBoundaryVisuals
    {
        private const float WallThickness = ShopInteriorWallLayoutRules.DefaultWallThickness;
        private const int WallSortingOrder = 3;

        private static readonly Color WallColor = new Color(0.26f, 0.22f, 0.18f, 1f);
        private static readonly Color OutlineColor = new Color(0.18f, 0.16f, 0.13f, 1f);

        public static void EnsureVisibleWalls(Transform root, Vector2 halfExtents)
        {
            if (root == null)
            {
                return;
            }

            if (root.Find("InteriorBoundary") != null)
            {
                return;
            }

            Vector2 h = ShopInteriorWallLayoutRules.ClampHalfExtents(halfExtents);
            float roomW = h.x * 2f;
            float roomH = h.y * 2f;

            GameObject boundaryRoot = new GameObject("InteriorBoundary");
            boundaryRoot.transform.SetParent(root, false);
            boundaryRoot.transform.localPosition = Vector3.zero;

            EnsureOutline(boundaryRoot.transform, roomW, roomH);

            // Positions and spans come from the rules, which derive them from the same half-extents the
            // play area and the PatrolZone use, so the three cannot drift apart.
            ShopInteriorWallRect[] walls = ShopInteriorWallLayoutRules.BuildWalls(halfExtents, WallThickness);
            for (int i = 0; i < walls.Length; i++)
            {
                CreateWall(boundaryRoot.transform, walls[i]);
            }
        }

        private static void EnsureOutline(Transform parent, float roomW, float roomH)
        {
            GameObject outline = new GameObject("FloorOutline");
            outline.transform.SetParent(parent, false);
            outline.transform.localPosition = Vector3.zero;
            outline.transform.localScale = new Vector3(roomW + 0.35f, roomH + 0.35f, 1f);
            SpriteRenderer sr = outline.AddComponent<SpriteRenderer>();
            sr.sprite = CreateWhiteSprite();
            sr.color = OutlineColor;
            sr.sortingOrder = 1;
        }

        private static void CreateWall(Transform parent, ShopInteriorWallRect rect)
        {
            GameObject wall = new GameObject(rect.Name);
            wall.transform.SetParent(parent, false);
            wall.transform.localPosition = new Vector3(rect.LocalCenter.x, rect.LocalCenter.y, 0f);

            // The sprite is exactly one unit (UnitWhiteSpriteRules), so localScale IS the world size.
            wall.transform.localScale = new Vector3(rect.LocalSize.x, rect.LocalSize.y, 1f);

            SpriteRenderer sr = wall.AddComponent<SpriteRenderer>();
            sr.sprite = CreateWhiteSprite();
            sr.color = WallColor;
            sr.sortingOrder = WallSortingOrder;

            BoxCollider2D col = wall.AddComponent<BoxCollider2D>();
            col.isTrigger = false;

            // Set explicitly instead of letting the collider auto-size from the sprite: that is how the
            // walls ended up ~0.75 x 0.03 while the sprite was still 0.0625 unit.
            col.size = Vector2.one;
        }

        private static Sprite s_whiteSprite;

        private static Sprite CreateWhiteSprite()
        {
            if (s_whiteSprite != null)
            {
                return s_whiteSprite;
            }

            // 64 ppu on the 4x4 whiteTexture made this 0.0625 unit, which the wall colliders inherited.
            s_whiteSprite = UnitWhiteSpriteRules.CreateUnitSprite(Texture2D.whiteTexture);
            return s_whiteSprite;
        }
    }
}
