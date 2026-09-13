using UnityEngine;

namespace FantasyMerchant.House
{
    /// <summary>Places a visible home wardrobe marker in the procedural house interior (§HS9).</summary>
    public static class HouseInteriorDefaultWardrobeBootstrap
    {
        public static void EnsureDefaultWardrobe(Transform interiorRoot, HouseInteriorLayoutEntry layout)
        {
            if (interiorRoot == null || layout == null)
            {
                return;
            }

            if (interiorRoot.Find("HomeWardrobe") != null)
            {
                return;
            }

            float x = -layout.bedLocalX;
            float y = layout.bedLocalY + 1.8f;
            GameObject wardrobe = new GameObject("HomeWardrobe");
            wardrobe.transform.SetParent(interiorRoot, false);
            wardrobe.transform.localPosition = new Vector3(x, y, 0f);
            BoxCollider2D col = wardrobe.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(1.8f, 1.2f);
            SpriteRenderer sr = wardrobe.AddComponent<SpriteRenderer>();
            sr.sprite = CreateMarkerSprite();
            sr.sortingOrder = 12;
            sr.color = new Color(0.72f, 0.45f, 0.95f, 1f);
            CreateWorldLabel(wardrobe.transform, "WARDROBE  (E)", new Vector3(0f, 1.1f, 0f));
            HouseWardrobeInteraction interact = wardrobe.AddComponent<HouseWardrobeInteraction>();
            interact.Configure("WARD_01");
        }

        private static Sprite CreateMarkerSprite()
        {
            Texture2D tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            Color32[] px = new Color32[16];
            for (int i = 0; i < px.Length; i++)
            {
                px[i] = new Color32(255, 255, 255, 255);
            }

            tex.SetPixels32(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
        }

        private static void CreateWorldLabel(Transform parent, string text, Vector3 localOffset)
        {
            GameObject labelGo = new GameObject("Label");
            labelGo.transform.SetParent(parent, false);
            labelGo.transform.localPosition = localOffset;
            TextMesh tm = labelGo.AddComponent<TextMesh>();
            tm.text = text;
            tm.fontSize = 32;
            tm.characterSize = 0.08f;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.color = Color.white;
        }
    }
}
