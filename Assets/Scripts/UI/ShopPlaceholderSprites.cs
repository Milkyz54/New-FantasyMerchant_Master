using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.UI
{
    public static class ShopPlaceholderSprites
    {
        private static readonly int[] PastelRgb =
        {
            0xFFB7C5, 0xB5EAEA, 0xFFDAC1, 0xC7CEEA, 0xE2F0CB, 0xFFD1DC, 0xB4E7CE, 0xF6EAC2
        };

        /// <summary>The drawn picture of an item, building or piece of furniture; a plain blob only for what has not been drawn.</summary>
        public static Sprite GetOrCreate(string itemId, int sizePixels = 72)
        {
            if (WorldArtCatalog.Icon(itemId) is { } picture && WorldArt.Get(picture) is { } drawn) return drawn;

            int seed = string.IsNullOrEmpty(itemId) ? 0 : itemId.GetHashCode();
            Color fill = PastelFill(seed);
            Color outline = new Color(0.36f, 0.25f, 0.20f, 1f);
            Texture2D tex = BuildChibiBlob(sizePixels, fill, outline, seed);
            return Sprite.Create(
                tex,
                new Rect(0, 0, tex.width, tex.height),
                new Vector2(0.5f, 0.5f),
                100f);
        }

        private static Color PastelFill(int seed)
        {
            int idx = Mathf.Abs(seed) % PastelRgb.Length;
            int rgb = PastelRgb[idx];
            float r = ((rgb >> 16) & 255) / 255f;
            float g = ((rgb >> 8) & 255) / 255f;
            float b = (rgb & 255) / 255f;
            return new Color(r, g, b, 1f);
        }

        private static Texture2D BuildChibiBlob(int size, Color fill, Color outline, int seed)
        {
            int w = Mathf.Max(16, size);
            int h = Mathf.Max(16, size);
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            float cx = w * 0.5f;
            float cy = h * 0.48f;
            float radius = Mathf.Min(w, h) * 0.38f;
            float outlinePx = Mathf.Max(3f, Mathf.Min(w, h) * 0.06f);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = x - cx;
                    float dy = (y - cy) * 1.08f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    Color c = Color.clear;
                    if (d <= radius - outlinePx)
                    {
                        c = fill;
                    }
                    else if (d <= radius)
                    {
                        c = outline;
                    }

                    tex.SetPixel(x, y, c);
                }
            }

            float eyeR = radius * 0.12f;
            float eyeY = cy + radius * 0.08f;
            float spread = radius * 0.28f;
            PaintSoftCircle(tex, cx - spread, eyeY, eyeR, Color.white);
            PaintSoftCircle(tex, cx + spread, eyeY, eyeR, Color.white);
            float blushR = radius * 0.1f;
            PaintSoftCircle(tex, cx - spread * 1.4f, cy - radius * 0.15f, blushR, new Color(1f, 0.75f, 0.8f, 0.55f));
            PaintSoftCircle(tex, cx + spread * 1.4f, cy - radius * 0.15f, blushR, new Color(1f, 0.75f, 0.8f, 0.55f));
            tex.Apply();
            return tex;
        }

        private static void PaintSoftCircle(Texture2D tex, float cx, float cy, float r, Color col)
        {
            int x0 = Mathf.Max(0, Mathf.FloorToInt(cx - r - 1));
            int x1 = Mathf.Min(tex.width - 1, Mathf.CeilToInt(cx + r + 1));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(cy - r - 1));
            int y1 = Mathf.Min(tex.height - 1, Mathf.CeilToInt(cy + r + 1));
            for (int y = y0; y <= y1; y++)
            {
                for (int x = x0; x <= x1; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy));
                    if (d <= r)
                    {
                        Color prev = tex.GetPixel(x, y);
                        float a = col.a * Mathf.Clamp01(1f - (d / r));
                        tex.SetPixel(x, y, Color.Lerp(prev, new Color(col.r, col.g, col.b, 1f), a));
                    }
                }
            }
        }
    }
}
