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

            if (!PixelUi.Sheet)
            {
                image.sprite = GetWhiteSprite();
            }
            else if (!image.TryGetComponent(out PixelUiLook _))
            {
                image.sprite = null;
                PixelUiLook.Put(image, PixelUi.Skin.Fill);
            }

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
            if (rt == null || rt.anchorMin.x < rt.anchorMax.x)
            {
                return;                                                                          // stretched over its track already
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

            // The fill alone says how full the bar is. Narrowing the rectangle as well showed half a bar as a quarter.
            rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, baseWidth);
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
