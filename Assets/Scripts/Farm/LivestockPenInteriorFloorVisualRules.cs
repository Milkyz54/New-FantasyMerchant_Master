using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>Visible interior floor + inset border on placed AF001 pens (overworld).</summary>
    public static class LivestockPenInteriorFloorVisualRules
    {
        private const string InteriorVisualRootName = "PenInteriorVisual";
        private const string FloorChildName = "PenInteriorFloor";
        private const string BorderChildName = "PenInteriorBorder";
        private static readonly Color FloorColor = new Color(0.72f, 0.58f, 0.34f, 0.38f);
        private static readonly Color BorderColor = new Color(0.45f, 0.28f, 0.12f, 0.95f);
        private static Texture2D _white;

        public static void EnsureInteriorVisual(Transform penRoot)
        {
            if (penRoot == null || !TryGetLocalHalfExtents(penRoot, out float halfW, out float halfH))
            {
                return;
            }

            Transform root = penRoot.Find(InteriorVisualRootName);
            if (root == null)
            {
                GameObject go = new GameObject(InteriorVisualRootName);
                go.transform.SetParent(penRoot, false);
                go.transform.localPosition = Vector3.zero;
                root = go.transform;
            }

            EnsureFloorTile(root, halfW, halfH);
            EnsureInsetBorder(root, halfW, halfH);
        }

        private static void EnsureFloorTile(Transform root, float halfW, float halfH)
        {
            Transform floor = root.Find(FloorChildName);
            if (floor == null)
            {
                floor = new GameObject(FloorChildName).transform;
                floor.SetParent(root, false);
            }

            float inset = 0.12f;
            float innerW = Mathf.Max(0.2f, halfW * 2f - inset * 2f);
            float innerH = Mathf.Max(0.2f, halfH * 2f - inset * 2f);
            floor.localPosition = Vector3.zero;
            floor.localScale = new Vector3(innerW, innerH, 1f);

            SpriteRenderer sr = floor.GetComponent<SpriteRenderer>();
            if (sr == null)
            {
                sr = floor.gameObject.AddComponent<SpriteRenderer>();
            }

            sr.sprite = GetWhiteSprite();
            sr.color = FloorColor;
            sr.sortingOrder = 3;
        }

        private static void EnsureInsetBorder(Transform root, float halfW, float halfH)
        {
            Transform border = root.Find(BorderChildName);
            if (border == null)
            {
                border = new GameObject(BorderChildName).transform;
                border.SetParent(root, false);
            }

            border.localPosition = Vector3.zero;
            float thickness = 0.1f;
            float spanW = halfW * 2f;
            float spanH = halfH * 2f;
            EnsureBorderEdge(border, "Edge_N", new Vector3(0f, halfH - thickness * 0.5f, 0f), new Vector3(spanW, thickness, 1f));
            EnsureBorderEdge(border, "Edge_S", new Vector3(0f, -halfH + thickness * 0.5f, 0f), new Vector3(spanW, thickness, 1f));
            EnsureBorderEdge(border, "Edge_E", new Vector3(halfW - thickness * 0.5f, 0f, 0f), new Vector3(thickness, spanH, 1f));
            EnsureBorderEdge(border, "Edge_W", new Vector3(-halfW + thickness * 0.5f, 0f, 0f), new Vector3(thickness, spanH, 1f));
        }

        private static void EnsureBorderEdge(Transform parent, string name, Vector3 localPos, Vector3 localScale)
        {
            Transform edge = parent.Find(name);
            if (edge == null)
            {
                edge = new GameObject(name).transform;
                edge.SetParent(parent, false);
            }

            edge.localPosition = localPos;
            edge.localScale = localScale;

            SpriteRenderer sr = edge.GetComponent<SpriteRenderer>();
            if (sr == null)
            {
                sr = edge.gameObject.AddComponent<SpriteRenderer>();
            }

            sr.sprite = GetWhiteSprite();
            sr.color = BorderColor;
            sr.sortingOrder = 5;
        }

        private static bool TryGetLocalHalfExtents(Transform penRoot, out float halfW, out float halfH)
        {
            halfW = 0f;
            halfH = 0f;
            SpriteRenderer sr = penRoot.GetComponent<SpriteRenderer>();
            if (sr != null && sr.sprite != null)
            {
                Bounds b = sr.bounds;
                float sx = Mathf.Max(Mathf.Abs(penRoot.lossyScale.x), 0.01f);
                float sy = Mathf.Max(Mathf.Abs(penRoot.lossyScale.y), 0.01f);
                halfW = b.extents.x / sx;
                halfH = b.extents.y / sy;
                return halfW > 0.15f && halfH > 0.15f;
            }

            halfW = Mathf.Clamp(Mathf.Abs(penRoot.localScale.x) * 0.42f, 0.35f, 2.8f);
            halfH = Mathf.Clamp(Mathf.Abs(penRoot.localScale.y) * 0.36f, 0.28f, 2.4f);
            return true;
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
