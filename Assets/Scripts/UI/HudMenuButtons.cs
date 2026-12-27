using FantasyMerchant.Player;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// Three small buttons at the right edge, under the purse and the map, in the same place in every scene: the shortcut keys (K), the recipe book (B)
    /// and the menu with the settings (Esc). They lie under every window.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class HudMenuButtons : MonoBehaviour
    {
        public const string CanvasName = "HudMenuButtons", BookName = "RecipeBookButton", MenuName = "MenuButton", KeysName = "KeysButton";
        private const int Order = 30490;
        private const float Size = 60f, FromRight = 16f, FromTop = 356f, Gap = 8f;

        private static HudMenuButtons shown;
        private readonly RectTransform[] buttons = new RectTransform[3];

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (FindFirstObjectByType<HudMenuButtons>(FindObjectsInactive.Include)) return;
            var host = new GameObject(nameof(HudMenuButtons));
            DontDestroyOnLoad(host);
            host.AddComponent<HudMenuButtons>();
        }

        private void Awake()
        {
            shown = this;
            Canvas canvas = PixelUi.Overlay(transform, CanvasName, Order);
            buttons[0] = Make(canvas.transform, MenuName, "gear", "Esc", 0);
            buttons[1] = Make(canvas.transform, BookName, "book", "B", 1);
            buttons[2] = Make(canvas.transform, KeysName, "keys", KeysWindow.Key.ToString(), 2);
            RefreshKeys();
            buttons[0].GetComponent<Button>().onClick.AddListener(() => { if (!OnboardingWelcomeUiBlockRules.ShouldBlockWorldHotkeys) PauseMenuSetup.Open(); });
            buttons[1].GetComponent<Button>().onClick.AddListener(() => { if (!OnboardingWelcomeUiBlockRules.ShouldBlockWorldHotkeys) RecipeBook.Open(); });
            buttons[2].GetComponent<Button>().onClick.AddListener(() => { if (!OnboardingWelcomeUiBlockRules.ShouldBlockWorldHotkeys) KeysWindow.Open(); });
        }

        private static RectTransform Make(Transform on, string name, string picture, string key, int place)
        {
            Image face = PixelUi.Frame(on, name, PixelUi.Skin.Plaque);
            RectTransform rt = face.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = Vector2.one;
            rt.anchoredPosition = new Vector2(-FromRight - place * (Size + Gap), -FromTop);
            rt.sizeDelta = new Vector2(Size, Size);
            var button = face.gameObject.AddComponent<Button>();
            button.targetGraphic = face;
            button.navigation = new Navigation { mode = Navigation.Mode.None };               // Space swings the sword; it must not press this
            PixelUi.Relax(button);
            Image icon = PixelUi.Icon(face.transform, "Icon", PixelUi.Picture(picture));
            icon.rectTransform.sizeDelta = new Vector2(40f, 40f);
            icon.rectTransform.anchoredPosition = new Vector2(0f, 4f);
            Text letter = PixelUi.Label(face.transform, "Key", key, PixelUi.SmallText, PixelUi.Cream, TextAnchor.LowerRight);
            PixelUi.Stretch(letter.rectTransform, 0f, 0f, 5f, 2f);
            PixelUiInk.Shade(letter);
            return rt;
        }

        internal static void RefreshKeys()
        {
            if (!shown) return;
            shown.buttons[1].Find("Key").GetComponent<Text>().text = ShortcutKeys.Label("B");
            shown.buttons[2].Find("Key").GetComponent<Text>().text = ShortcutKeys.Label("K");
        }

        private void Update()
        {
            bool book = ShortcutKeys.Down(KeyCode.B), keys = ShortcutKeys.Down(KeysWindow.Key);
            if (!book && !keys || Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift) || CameraZoom.Writing()) return;
            if (book && RecipeBook.IsOpen) RecipeBook.Close();
            else if (keys && KeysWindow.IsOpen) KeysWindow.Close();
            else if (OnboardingWelcomeUiBlockRules.ShouldBlockWorldHotkeys) return;
            else if (book) RecipeBook.Open();
            else KeysWindow.Open();
        }

        /// <summary>A press on one of these is not a blow.</summary>
        public static bool UnderPointer()
        {
            if (!shown) return false;
            foreach (RectTransform button in shown.buttons) if (RectTransformUtility.RectangleContainsScreenPoint(button, Input.mousePosition)) return true;
            return false;
        }
    }
}
