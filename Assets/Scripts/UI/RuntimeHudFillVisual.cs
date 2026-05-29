using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Procedural HUD bar fill — sprite + width fallback (Image.Filled alone is unreliable without a sprite).</summary>
    public static class RuntimeHudFillVisual
    {
        private static Sprite s_whiteSprite;

        public static void ConfigureFillImage(Image image)
        {
            if (image == null)
            {
                return;
            }

            image.sprite = GetWhiteSprite();
            image.type = Image.Type.Filled;
            image.fillMethod = Image.FillMethod.Horizontal;
            image.fillOrigin = (int)Image.OriginHorizontal.Left;
            RectTransform rt = image.rectTransform;
            if (rt != null)
            {
                rt.pivot = new Vector2(0f, rt.pivot.y);
            }
        }

        public static void ApplyRatio(Image image, ref float baseWidth, float ratio)
        {
            if (image == null)
            {
                return;
            }

            ConfigureFillImage(image);
            float clamped = Mathf.Clamp01(ratio);
            image.fillAmount = clamped;

            RectTransform rt = image.rectTransform;
            if (rt == null)
            {
                return;
            }

            if (baseWidth <= 1f)
            {
                baseWidth = Mathf.Max(1f, Mathf.Abs(rt.rect.width));
                if (baseWidth <= 1f && rt.parent is RectTransform parent)
                {
                    baseWidth = Mathf.Max(1f, Mathf.Abs(parent.rect.width));
                }

                if (baseWidth <= 1f)
                {
                    baseWidth = 200f;
                }
            }

            rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, baseWidth * clamped);
        }

        private static Sprite GetWhiteSprite()
        {
            if (s_whiteSprite != null)
            {
                return s_whiteSprite;
            }

            Texture2D tex = Texture2D.whiteTexture;
            s_whiteSprite = Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), new Vector2(0f, 0.5f), 100f);
            return s_whiteSprite;
        }
    }
}
