#if UNITY_EDITOR
using System;
using FantasyMerchant.Hero;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// A likeness of the first leaf, the page of levels and rewards the game already has (<see cref="HeroDetailPanel"/>), with the two pennants on it and made-up
    /// levels. Only for the trial scene, to see both leaves together: the real page is not touched, and nothing here is asked of the game.
    /// </summary>
    public sealed class TrophyProgressMock : MonoBehaviour
    {
        private const float Wide = 736f, High = 440f, Margin = 6f;
        private static readonly Color Gilt = new(1f, .85f, .48f), Asleep = new(.36f, .32f, .40f);

        private Canvas rootCanvas;
        private RectTransform page;
        private float dot;
        private bool open;

        public event Action TrophiesAsked;
        public bool IsOpen => open;
        public Canvas Canvas => rootCanvas;

        public static TrophyProgressMock Make(Transform host)
        {
            var made = new GameObject("ProgressMock").AddComponent<TrophyProgressMock>();
            if (host) made.transform.SetParent(host, false);
            return made;
        }

        private void Awake()
        {
            rootCanvas = PixelUi.Overlay(transform, "ProgressMockCanvas", short.MaxValue - 13);
            rootCanvas.gameObject.SetActive(false);
        }

        public void Show(bool on)
        {
            open = on;
            rootCanvas.gameObject.SetActive(on);
            if (on) Build();
        }

        private float Dot()
        {
            float scale = Mathf.Max(.01f, rootCanvas.scaleFactor);
            Rect screen = rootCanvas.pixelRect;
            return Mathf.Min(PixelUi.Dot(rootCanvas), screen.width / scale / (Wide + Margin), screen.height / scale / (High + Margin));
        }

        private void Update()
        {
            if (open && !Mathf.Approximately(dot, Dot())) Build();
        }

        private void Build()
        {
            for (int i = rootCanvas.transform.childCount - 1; i >= 0; i--) Destroy(rootCanvas.transform.GetChild(i).gameObject);
            dot = Dot();
            PixelUi.Stretch(PixelUi.Box(rootCanvas.transform, "Dim", PixelUi.Dim).rectTransform);
            page = PixelUi.Node(rootCanvas.transform, "Page");
            page.anchorMin = page.anchorMax = page.pivot = new Vector2(.5f, .5f);
            page.sizeDelta = new Vector2(Wide, High) * dot;
            TrophyTabs.Hang(page, dot, false);
            Picture(page, "Burst", "burst-0", 40f, 54f);
            Picture(page, "Pedestal", "pedestal", 70f, 274f);
            Sprite drawn = HeroSwapPortraitSprites.GetPortrait(HeroProgressionRules.MerchantHeroId);
            if (drawn)
            {
                Image hero = PixelUi.Icon(page, "Hero", drawn);
                At(hero, 136f - drawn.rect.width * 1.5f, 292f - drawn.rect.height * 3f, drawn.rect.width * 3f, drawn.rect.height * 3f);
            }

            Picture(page, "Hall", "hall", 0f, 0f);
            TrophyTabs.Press(page, dot, false, () => TrophiesAsked?.Invoke());
            Words(page, HeroDetailPanel.Title, 228f, 21f, 280f, 28f, 20f, PixelUi.Cream, TextAnchor.MiddleCenter);
            Words(page, "9 of 16 rewards", 548f, 42f, 140f, 14f, 10f, Gilt, TextAnchor.MiddleRight);
            Medal("hero", 60f, 382f, 2);
            Flow(page, "flow-hero", 110f, 380f, .45f);
            Shelf("trade", 60f, .55f, 3, new[] { .2f, .5f, .8f }, new[] { "gift-gold", "gift-house", "gift-mansion" });
            Shelf("farm", 180f, .4f, 2, new[] { .25f, .6f, 1f }, new[] { "gift-crops", "gift-time", "gift-exp" });
            Shelf("fish", 300f, .2f, 1, new[] { .15f, .55f, 1f }, new[] { "gift-fish", "gift-exp", "gift-legend" });
        }

        private void Shelf(string kind, float top, float way, int medal, float[] at, string[] gifts)
        {
            Medal(kind, 324f, top + 54f, medal);
            Flow(page, "flow-" + kind, 378f, top + 51f, way);
            for (int i = 0; i < at.Length; i++)
            {
                float x = 378f + Mathf.Round(296f * at[i]) - 17f;
                bool on = at[i] <= way;
                Picture(page, "Badge", on ? "badge-on" : "badge-off", x, top + 38f);
                Picture(page, "Gift", gifts[i], x + 7f, top + 46f).color = on ? Color.white : Asleep;
                if (!on) Picture(page, "Lock", "lock", x + 20f, top + 59f);
            }
        }

        private void Medal(string kind, float x, float y, int medal)
        {
            Picture(page, "Seal", "seal-" + kind, x - 26f, y - 26f);
            Picture(page, "Setting", "medal-" + medal, x - 48f, y - 48f);
        }

        private void Flow(RectTransform on, string picture, float x, float y, float way)
        {
            Image flow = Picture(on, "Flow", picture, x, y);
            flow.type = Image.Type.Filled;
            flow.fillMethod = Image.FillMethod.Horizontal;
            flow.fillOrigin = (int)Image.OriginHorizontal.Left;
            flow.fillAmount = way;
        }

        private RectTransform At(Component node, float x, float y, float w, float h) => PixelUi.At(node, x * dot, y * dot, w * dot, h * dot);

        private Image Picture(RectTransform on, string name, string picture, float x, float y)
        {
            Sprite sprite = HonourPictures.Get(picture);
            Image image = PixelUi.Icon(on, name, sprite);
            image.preserveAspect = false;
            Vector2 size = sprite ? sprite.rect.size : Vector2.zero;
            At(image, x, y, size.x, size.y);
            return image;
        }

        private void Words(RectTransform on, string words, float x, float y, float w, float h, float size, Color color, TextAnchor align)
        {
            Text text = PixelUi.Label(on, "Words", words, Mathf.RoundToInt(size * dot), color, align);
            PixelUiInk.Shade(text);
            At(text, x, y, w, h);
        }
    }
}
#endif
