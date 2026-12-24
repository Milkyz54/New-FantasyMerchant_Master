using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>Visible barn interior pen floor + border (Barn scene).</summary>
    public static class BarnInteriorPenVisualRules
    {
        public const float DoorWidth = 2.4f;
        private const string VisualRootName = "BarnPenInteriorVisual";
        private static readonly Color FloorColor = new Color(0.72f, 0.58f, 0.34f, 0.55f);
        private static readonly Color BorderColor = new Color(0.45f, 0.28f, 0.12f, 0.95f);
        private static Texture2D _white;

        public static void EnsurePenVisual(Transform barnRoot, float halfWidth, float halfHeight)
        {
            if (barnRoot == null || halfWidth <= 0.01f || halfHeight <= 0.01f)
            {
                return;
            }

            Transform root = barnRoot.Find(VisualRootName);
            if (root == null)
            {
                GameObject go = new GameObject(VisualRootName);
                go.transform.SetParent(barnRoot, false);
                go.transform.localPosition = Vector3.zero;
                root = go.transform;
            }

            float floorW = halfWidth * 2f - 0.35f;
            float floorH = halfHeight * 2f - 0.35f;
            EnsureQuad(root, "BarnPenFloorVisual", Vector3.zero, new Vector3(floorW, floorH, 1f), FloorColor, 1);

            float thickness = 0.22f;
            EnsureQuad(root, "BarnPenBorder_N", new Vector3(0f, halfHeight - thickness * 0.5f, 0f),
                new Vector3(halfWidth * 2f, thickness, 1f), BorderColor, 2);
            EnsureQuad(root, "BarnPenBorder_S", new Vector3(0f, -halfHeight + thickness * 0.5f, 0f),
                new Vector3(halfWidth * 2f, thickness, 1f), BorderColor, 2);
            EnsureQuad(root, "BarnPenBorder_E", new Vector3(halfWidth - thickness * 0.5f, 0f, 0f),
                new Vector3(thickness, halfHeight * 2f, 1f), BorderColor, 2);
            EnsureQuad(root, "BarnPenBorder_W", new Vector3(-halfWidth + thickness * 0.5f, 0f, 0f),
                new Vector3(thickness, halfHeight * 2f, 1f), BorderColor, 2);

            foreach (Rect wall in Walls(halfWidth, halfHeight)) EnsureWall(root, wall);
        }

        /// <summary>The walls nobody walks through: all round, with the way out in the middle of the south side and nothing beyond it.</summary>
        public static Rect[] Walls(float halfWidth, float halfHeight)
        {
            const float deep = .8f;
            float door = DoorWidth * .5f;
            return new[]
            {
                new Rect(-halfWidth - deep, halfHeight - .22f, (halfWidth + deep) * 2f, deep),
                new Rect(-halfWidth - deep, -halfHeight - deep, deep, halfHeight * 2f + deep),
                new Rect(halfWidth, -halfHeight - deep, deep, halfHeight * 2f + deep),
                new Rect(-halfWidth, -halfHeight - .5f, halfWidth - door, .4f),
                new Rect(door, -halfHeight - .5f, halfWidth - door, .4f),
                new Rect(-door - .4f, -halfHeight - .9f, DoorWidth + .8f, .4f),
            };
        }

        private static void EnsureWall(Transform root, Rect wall)
        {
            string name = $"BarnWall_{wall.center.x:0.#}_{wall.center.y:0.#}";
            if (root.Find(name)) return;
            var go = new GameObject(name);
            go.transform.SetParent(root, false);
            go.transform.localPosition = wall.center;
            FantasyMerchant.World.WorldArt.Block(go, wall.size, Vector2.zero);
        }

        private static void EnsureQuad(
            Transform parent,
            string name,
            Vector3 localPos,
            Vector3 localScale,
            Color color,
            int sortingOrder)
        {
            Transform t = parent.Find(name);
            if (t == null)
            {
                t = new GameObject(name).transform;
                t.SetParent(parent, false);
            }

            t.localPosition = localPos;
            t.localScale = localScale;

            SpriteRenderer sr = t.GetComponent<SpriteRenderer>();
            if (sr == null)
            {
                sr = t.gameObject.AddComponent<SpriteRenderer>();
            }

            sr.sprite = GetWhiteSprite();
            sr.color = color;
            sr.sortingOrder = sortingOrder;
        }

        private static Sprite GetWhiteSprite()
        {
            if (_white == null)
            {
                _white = new Texture2D(1, 1, TextureFormat.RGBA32, false);
                _white.SetPixel(0, 0, Color.white);
                _white.Apply(false, false);
            }

            return Sprite.Create(_white, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
        }
    }
}
