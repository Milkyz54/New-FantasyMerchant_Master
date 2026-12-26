using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// The page on which the player picks a language (owner 2026-12-27), reached from the settings and from the title screen. Every language is written in
    /// its own letters, so that whoever cannot read the one that is chosen finds back. A press holds at once and stays for the next time.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class LanguagePage : MonoBehaviour
    {
        public const string CanvasName = "LanguageCanvas", KeyName = "LanguageButton", Globe = "globe";
        private const int Order = short.MaxValue - 6, Rows = 5;
        private const float Wide = 760f, High = 640f, Side = 40f, Top = 100f, Between = 20f, RowHigh = 86f, KeyHigh = 72f;

        private static readonly PictureSheet pictures = new("PixelArt/Language");
        private static LanguagePage window;

        private readonly PixelUiLook[] keys = new PixelUiLook[GameLanguage.All.Length];
        private Canvas canvas;

        public static bool IsOpen => window && window.canvas.gameObject.activeSelf;

        /// <summary>The little globe that stands for the languages.</summary>
        public static Sprite Picture => pictures.Get(Globe);

        /// <summary>A button with the globe and the name of the chosen language, which opens the page.</summary>
        public static Button Key(Transform on)
        {
            Button key = PixelUi.Press(on, KeyName, string.Empty, PixelUi.Skin.Blue);
            Image globe = PixelUi.Icon(key.transform, "Globe", Picture);
            globe.rectTransform.anchorMin = globe.rectTransform.anchorMax = globe.rectTransform.pivot = new Vector2(0f, .5f);
            globe.rectTransform.anchoredPosition = new Vector2(14f, 3f);
            globe.rectTransform.sizeDelta = new Vector2(36f, 42f);
            Text label = key.GetComponentInChildren<Text>();
            PixelUi.Stretch(label.rectTransform, 52f, 2f, 12f, 8f);
            key.gameObject.AddComponent<LanguageName>().Label = label;
            key.onClick.AddListener(Open);
            return key;
        }

        public static void Open()
        {
            if (IsOpen) return;
            LanguageFonts.ForTheNames();
            if (!window)
            {
                var host = new GameObject(nameof(LanguagePage));
                DontDestroyOnLoad(host);
                window = host.AddComponent<LanguagePage>();
                window.Build();
            }
            MenuPause.Hold();
            window.canvas.gameObject.SetActive(true);
            window.Show();
        }

        public static void Close()
        {
            if (!IsOpen) return;
            window.canvas.gameObject.SetActive(false);
            PlayerPrefs.Save();
            MenuPause.Release();
        }

        private void OnDestroy()
        {
            if (canvas && canvas.gameObject.activeSelf) MenuPause.Release();
        }

        private void Build()
        {
            canvas = PixelUi.Overlay(transform, CanvasName, Order);
            canvas.gameObject.SetActive(false);
            PixelUi.Stretch(PixelUi.Box(canvas.transform, "Dim", PixelUi.Dim).rectTransform);
            Image sheet = PixelUi.Frame(canvas.transform, "Sheet", PixelUi.Skin.Window);
            RectTransform page = sheet.rectTransform;
            page.anchorMin = page.anchorMax = page.pivot = new Vector2(.5f, .5f);
            page.sizeDelta = new Vector2(Wide, High);
            PixelUiWindow.Hang(sheet);
            Image ribbon = PixelUi.Frame(page, "Ribbon", PixelUi.Skin.Ribbon);
            PixelUi.At(ribbon, 0f, 0f, Wide, 72f);
            Text title = PixelUi.Label(ribbon.transform, "Title", "Language", PixelUi.TitleText, PixelUi.Cream, TextAnchor.MiddleCenter);
            PixelUi.Stretch(title.rectTransform, 0f, 0f, 0f, 4f);
            PixelUiInk.Shade(title);

            float wide = (Wide - Side * 2f - Between) * .5f;
            for (int i = 0; i < GameLanguage.All.Length; i++)
            {
                int place = i;
                Button key = PixelUi.Press(page, GameLanguage.All[i].Code, GameLanguage.All[i].Name, PixelUi.Skin.Wood, PixelUi.HeadText);
                PixelUi.At(key, Side + i / Rows * (wide + Between), Top + i % Rows * RowHigh, wide, KeyHigh);
                key.onClick.AddListener(() =>
                {
                    GameLanguage.Choose(place);
                    Show();
                });
                keys[i] = key.GetComponent<PixelUiLook>();
            }

            Button back = PixelUi.Press(page, "BackButton", "Back", PixelUi.Skin.Blue, PixelUi.HeadText);
            PixelUi.At(back, (Wide - wide) * .5f, High - 100f, wide, 68f);
            back.onClick.AddListener(Close);
        }

        private void Show()
        {
            for (int i = 0; i < keys.Length; i++) keys[i].Skin = i == GameLanguage.Now ? PixelUi.Skin.Green : PixelUi.Skin.Wood;
        }
    }
}
