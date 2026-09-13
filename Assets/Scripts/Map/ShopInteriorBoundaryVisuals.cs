using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>Visible wall colliders around a shop interior play area.</summary>
    public static class ShopInteriorBoundaryVisuals
    {
        private const float WallThickness = 0.5f;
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

            float hw = Mathf.Max(0.5f, halfExtents.x);
            float hh = Mathf.Max(0.5f, halfExtents.y);
            float roomW = hw * 2f;
            float roomH = hh * 2f;

            GameObject boundaryRoot = new GameObject("InteriorBoundary");
            boundaryRoot.transform.SetParent(root, false);
            boundaryRoot.transform.localPosition = Vector3.zero;

            EnsureOutline(boundaryRoot.transform, roomW, roomH);

            float spanW = roomW + WallThickness * 2f;
            CreateWall(boundaryRoot.transform, "Wall_North",
                new Vector3(0f, hh + WallThickness * 0.5f, 0f),
                new Vector3(spanW, WallThickness, 1f));
            CreateWall(boundaryRoot.transform, "Wall_South",
                new Vector3(0f, -hh - WallThickness * 0.5f, 0f),
                new Vector3(spanW, WallThickness, 1f));
            CreateWall(boundaryRoot.transform, "Wall_East",
                new Vector3(hw + WallThickness * 0.5f, 0f, 0f),
                new Vector3(WallThickness, roomH, 1f));
            CreateWall(boundaryRoot.transform, "Wall_West",
                new Vector3(-hw - WallThickness * 0.5f, 0f, 0f),
                new Vector3(WallThickness, roomH, 1f));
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

        private static void CreateWall(Transform parent, string name, Vector3 localPos, Vector3 scale)
        {
            GameObject wall = new GameObject(name);
            wall.transform.SetParent(parent, false);
            wall.transform.localPosition = localPos;
            wall.transform.localScale = scale;

            SpriteRenderer sr = wall.AddComponent<SpriteRenderer>();
            sr.sprite = CreateWhiteSprite();
            sr.color = WallColor;
            sr.sortingOrder = WallSortingOrder;

            BoxCollider2D col = wall.AddComponent<BoxCollider2D>();
            col.isTrigger = false;
        }

        private static Sprite s_whiteSprite;

        private static Sprite CreateWhiteSprite()
        {
            if (s_whiteSprite != null)
            {
                return s_whiteSprite;
            }

            Texture2D tex = Texture2D.whiteTexture;
            s_whiteSprite = Sprite.Create(
                tex,
                new Rect(0f, 0f, tex.width, tex.height),
                new Vector2(0.5f, 0.5f),
                64f);
            return s_whiteSprite;
        }
    }
}
