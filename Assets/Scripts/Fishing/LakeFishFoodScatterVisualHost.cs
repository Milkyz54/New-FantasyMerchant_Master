using UnityEngine;

namespace FantasyMerchant.Fishing
{
    /// <summary>§L10.5 — เอฟเฟกต์เม็ดอาหารปลาโปรยลงน้ำ (ชั่วคราว).</summary>
    internal sealed class LakeFishFoodScatterVisualHost : MonoBehaviour
    {
        private Vector3 start;
        private Vector3 end;
        private float duration = 0.65f;
        private float elapsed;
        private SpriteRenderer spriteRenderer;

        public static void Play(Vector3 worldStart, Vector3 worldEnd, bool isSpecial)
        {
            GameObject go = new GameObject("LakeFishFoodPellet");
            LakeFishFoodScatterVisualHost host = go.AddComponent<LakeFishFoodScatterVisualHost>();
            host.start = worldStart;
            host.end = worldEnd;
            host.elapsed = 0f;
            host.spriteRenderer = go.AddComponent<SpriteRenderer>();
            host.spriteRenderer.sprite = WhiteSprite();
            host.spriteRenderer.sortingOrder = 9;
            host.spriteRenderer.color = isSpecial
                ? new Color(1f, 0.72f, 0.2f, 1f)
                : new Color(0.95f, 0.9f, 0.55f, 1f);
            go.transform.localScale = new Vector3(0.35f, 0.35f, 1f);
            go.transform.position = worldStart;
        }

        private void Update()
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            transform.position = Vector3.Lerp(start, end, t);
            if (t >= 1f)
            {
                Destroy(gameObject);
            }
        }

        private static Sprite s_sprite;

        private static Sprite WhiteSprite()
        {
            if (s_sprite != null)
            {
                return s_sprite;
            }

            Texture2D tex = Texture2D.whiteTexture;
            s_sprite = Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), new Vector2(0.5f, 0.5f), 64f);
            return s_sprite;
        }
    }
}
