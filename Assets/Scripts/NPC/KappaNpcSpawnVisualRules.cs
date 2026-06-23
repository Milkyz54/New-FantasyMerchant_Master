using UnityEngine;

namespace FantasyMerchant.NPC
{
    /// <summary>§P5-E — Kappa placeholder has collider only; ensure visible sprite on spawn.</summary>
    public static class KappaNpcSpawnVisualRules
    {
        public static readonly Color KappaPurple = new Color(0.6f, 0f, 1f, 1f);
        public const int SortingOrderAboveWater = 6;

        public static void EnsureSpawnVisual(GameObject go)
        {
            if (go == null)
            {
                return;
            }

            SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
            if (sr == null)
            {
                sr = go.AddComponent<SpriteRenderer>();
            }

            if (sr.sprite == null)
            {
                sr.sprite = CreateSolidSprite(KappaPurple);
            }

            sr.color = Color.white;
            sr.sortingOrder = SortingOrderAboveWater;
            go.transform.localScale = new Vector3(1f, 1f, 1f);
        }

        private static Sprite CreateSolidSprite(Color color)
        {
            var tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            tex.SetPixel(0, 0, color);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
        }
    }
}
