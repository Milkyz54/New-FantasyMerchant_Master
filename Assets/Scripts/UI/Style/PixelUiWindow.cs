using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>The life of a window: it springs open, and two lanterns with a breathing glow hang at its upper corners.</summary>
    [DisallowMultipleComponent]
    public sealed class PixelUiWindow : MonoBehaviour
    {
        private const float Spring = .16f, LanternFrom = 520f;

        private readonly Image[] lamps = new Image[2], glows = new Image[2];
        private Vector3 rest = Vector3.one;
        private float age;
        private bool settled = true;

        public static void Hang(Image window)
        {
            if (!window.TryGetComponent(out PixelUiWindow _)) window.gameObject.AddComponent<PixelUiWindow>();
        }

        private void OnEnable()
        {
            if (settled) rest = transform.localScale;
            age = 0f;
            settled = false;
            transform.localScale = rest * .94f;
        }

        private void OnDisable()
        {
            transform.localScale = rest;
            settled = true;
        }

        private void Start()
        {
            if (((RectTransform)transform).rect.width < LanternFrom) return;
            for (int i = 0; i < 2; i++)
            {
                glows[i] = Ornament("LanternGlow" + i, "glow", i, 150f);
                lamps[i] = Ornament("Lantern" + i, "lantern-0", i, 0f);
            }
        }

        private Image Ornament(string id, string picture, int side, float size)
        {
            Sprite sprite = PixelUi.Picture(picture);
            if (!sprite) return null;
            Image image = PixelUi.Icon(transform, id, sprite);
            image.maskable = false;
            image.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            RectTransform rt = image.rectTransform;
            rt.anchorMin = rt.anchorMax = new Vector2(side, 1f);
            float dot = PixelUi.Dot(image.canvas);
            rt.sizeDelta = size > 0f ? Vector2.one * size : sprite.rect.size * dot;
            rt.anchoredPosition = new Vector2((side * 2 - 1) * (PixelUiLook.FrameOutside + 11f) * dot, -14f * dot);
            return image;
        }

        private void Update()
        {
            age += Mathf.Min(.05f, Time.unscaledDeltaTime);
            if (!settled)
            {
                float t = Mathf.Clamp01(age / Spring);
                transform.localScale = rest * (t >= 1f ? 1f : 1f + .06f * (Mathf.Sin(t * Mathf.PI * 1.35f) - (1f - t)));
                settled = t >= 1f;
            }
            if (!lamps[0]) return;
            Sprite flame = PixelUi.Picture("lantern-" + (int)(age * 5f) % 3);
            for (int i = 0; i < 2; i++)
            {
                lamps[i].sprite = flame;
                Color c = glows[i].color;
                c.a = .55f + .12f * Mathf.Sin(age * 2.1f + i * 1.7f) + .05f * Mathf.Sin(age * 7.3f + i);
                glows[i].color = c;
            }
        }
    }
}
