using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// The settings page (owner 2026-12-25), reached from the Esc menu. Only what the game really has is on it: the loudness, the full
    /// screen, how far one sees, the small map, the tutorial's tips, and the keys to read up on. A change holds at once.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SettingsWindow : MonoBehaviour
    {
        public const string CanvasName = "SettingsCanvas";
        private const int Order = short.MaxValue - 9;
        private const float Wide = 1080f, High = 726f, Left = 40f, Middle = 270f, RowTop = 112f, RowHigh = 72f;

        public static readonly (string key, string does)[] Keys =
        {
            ("W A S D", "Walk"), ("Space / Click", "Attack"), ("E", "Use, open, pick up"), ("T", "Talk"), ("F", "Give a gift, fish"), ("I", "Bag"), ("Q", "Equipment"),
            ("J", "Swap hero"), ("B", "Recipe book"), ("H", "Crafting bench, when near"), ("Tab", "Farm decorations"), ("R", "Friends"), ("C", "City"), ("L", "Ledger"),
            ("Z", "Sit and rest"), ("P", "Propose marriage"), ("G", "Borrow from Ape"), ("Mouse wheel", "Look closer or further"), ("Hold and drag", "Move a window"), ("K", "All the shortcut keys"), ("Esc", "Close, or this menu"),
        };

        private static readonly string[] Views = { "Nearest", "Nearer", "Near", "A bit nearer", "Usual", "Further", "Furthest" };
        private static SettingsWindow window;

        private readonly List<Action> refresh = new();
        private Canvas canvas;
        private AudioSource voice;
        private bool filling;

        public static bool IsOpen => window && window.canvas.gameObject.activeSelf;

        public static void Open()
        {
            if (IsOpen) return;
            if (!window)
            {
                var host = new GameObject(nameof(SettingsWindow));
                DontDestroyOnLoad(host);
                window = host.AddComponent<SettingsWindow>();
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

        private void Show()
        {
            filling = true;
            foreach (Action row in refresh) row();
            filling = false;
        }

        private void Build()
        {
            voice = gameObject.AddComponent<AudioSource>();
            voice.playOnAwake = false;
            voice.spatialBlend = 0f;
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
            Text title = PixelUi.Label(ribbon.transform, "Title", "Settings", PixelUi.TitleText, PixelUi.Cream, TextAnchor.MiddleCenter);
            PixelUi.Stretch(title.rectTransform, 0f, 0f, 0f, 4f);
            PixelUiInk.Shade(title);

            Slide(page, 0, "Sound", GameSettings.Loudest, () => GameSettings.Sound, v => { GameSettings.Sound = v; RetroTextBlip.Speak(voice, 'a'); }, v => v == 0 ? "Off" : v * 10 + "%");
            Slide(page, 1, "View distance", Views.Length - 1, () => GameSettings.View, v => GameSettings.View = v, v => Views[v]);
            Switch(page, 2, "Full screen", () => GameSettings.FullScreen, v => GameSettings.FullScreen = v);
            Switch(page, 3, "Small map", () => GameSettings.MiniMap, v => GameSettings.MiniMap = v);
            Switch(page, 4, "Reduce motion", () => ReduceMotion.On, v => ReduceMotion.On = v);
            Switch(page, 5, "Tutorial tips", () => GameSettings.TutorialTips, v => GameSettings.TutorialTips = v, () => GameSettings.TipsLeft);
            PixelUi.At(LanguagePage.Key(page), Middle, Row(page, 6, "Language"), 290f, 56f);

            Button back = PixelUi.Press(page, "BackButton", "Back", PixelUi.Skin.Green, PixelUi.HeadText);
            PixelUi.At(back, Left, High - 104f, 520f, 68f);
            back.onClick.AddListener(Close);

            Image well = PixelUi.Frame(page, "Controls", PixelUi.Skin.Well);
            PixelUi.At(well, 604f, 100f, Wide - 604f - Left, High - 136f);
            PixelUi.At(PixelUi.Label(well.transform, "Title", "Controls", PixelUi.HeadText, PixelUi.Ink), 22f, 12f, 300f, 40f);
            for (int i = 0; i < Keys.Length; i++)
            {
                float y = 58f + i * 25f;
                string key = Keys[i].key;
                Text label = PixelUi.Label(well.transform, "Key", ShortcutKeys.Labels(key), PixelUi.BodyText, PixelUi.InkGold);
                refresh.Add(() => label.text = ShortcutKeys.Labels(key));
                PixelUi.At(label, 22f, y, 150f, 28f);
                PixelUi.At(PixelUi.Label(well.transform, "Does", Keys[i].does, PixelUi.BodyText, PixelUi.Ink), 176f, y, 256f, 28f);
            }
        }

        private static float Row(RectTransform page, int place, string words)
        {
            float y = RowTop + place * RowHigh;
            PixelUi.At(PixelUi.Label(page, "Name", words, PixelUi.HeadText, PixelUi.Ink), Left, y, Middle - Left, 56f);
            return y;
        }

        private void Slide(RectTransform page, int place, string words, int most, Func<int> now, Action<int> set, Func<int, string> say)
        {
            float y = Row(page, place, words);
            Text value = PixelUi.Label(page, "Value", string.Empty, PixelUi.BodyText, PixelUi.InkSoft, TextAnchor.LowerRight);
            PixelUi.At(value, Middle, y - 14f, 290f, 28f);
            Image groove = PixelUi.Frame(page, words + "Slider", PixelUi.Skin.Groove);
            PixelUi.At(groove, Middle, y + 18f, 290f, 24f);
            RectTransform run = PixelUi.Node(groove.transform, "Run");
            PixelUi.Stretch(run, 4f, 4f, 4f, 4f);
            Image fill = PixelUi.Frame(run, "Fill", PixelUi.Skin.Fill);
            fill.color = new Color(.92f, .68f, .24f);
            fill.raycastTarget = false;
            PixelUi.Stretch(fill.rectTransform);
            RectTransform way = PixelUi.Node(groove.transform, "HandleRun");
            PixelUi.Stretch(way, 12f, 0f, 12f, 0f);
            Image knob = PixelUi.Frame(way, "Knob", PixelUi.Skin.Knob);
            knob.rectTransform.sizeDelta = new Vector2(24f, 16f);
            var slider = groove.gameObject.AddComponent<Slider>();
            slider.fillRect = fill.rectTransform;
            slider.handleRect = knob.rectTransform;
            slider.targetGraphic = knob;
            slider.wholeNumbers = true;
            slider.minValue = 0;
            slider.maxValue = most;
            slider.onValueChanged.AddListener(v =>
            {
                value.text = say((int)v);
                if (!filling) set((int)v);
            });
            refresh.Add(() =>
            {
                slider.SetValueWithoutNotify(now());
                value.text = say(now());
            });
        }

        private void Switch(RectTransform page, int place, string words, Func<bool> now, Action<bool> set, Func<bool> open = null)
        {
            float y = Row(page, place, words);
            Button press = PixelUi.Press(page, words + "Switch", string.Empty, PixelUi.Skin.Green);
            PixelUi.At(press, Middle, y, 130f, 56f);
            PixelUiLook look = press.GetComponent<PixelUiLook>();
            Text label = press.GetComponentInChildren<Text>();
            bool on = false;
            void Paint()
            {
                press.interactable = open == null || open();
                look.Skin = on ? PixelUi.Skin.Green : PixelUi.Skin.Wood;
                label.text = !press.interactable ? OnboardingTitleScreenModal.IsVisible ? "-" : "Done" : on ? "On" : "Off";
            }
            press.onClick.AddListener(() =>
            {
                on = !on;                                                                      // the screen changes a moment later, so do not ask it
                set(on);
                Paint();
            });
            refresh.Add(() =>
            {
                on = now();
                Paint();
            });
        }
    }
}
