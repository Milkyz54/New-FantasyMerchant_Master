using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.UI;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.Sea
{
    /// <summary>One line at the bottom while the hero steers: how to let go, the waves, the wind and the hour.</summary>
    public sealed class SeaHud : MonoBehaviour
    {
        /// <summary>How far above the edge of the screen the line and every word at sea stand.</summary>
        public const float Low = 40f;
        private const int Order = 30470;
        private Canvas canvas;
        private Text letter, letGo, waves, wind, hour;
        private KeyCode key;
        private Image arrow;
        private Sprite straight, slanting;

        public static SeaHud Build(Transform parent)
        {
            var hud = new GameObject("SeaHud").AddComponent<SeaHud>();
            hud.transform.SetParent(parent, false);
            hud.Lay();
            return hud;
        }

        private void Lay()
        {
            canvas = Overlay(transform, "Line", Order);
            var strip = Frame(canvas.transform, "Strip", Skin.Night);
            strip.raycastTarget = false;
            var rt = strip.rectTransform;
            rt.anchorMin = rt.anchorMax = new Vector2(.5f, 0f);
            rt.pivot = new Vector2(.5f, 0f);
            rt.anchoredPosition = new Vector2(0f, Low);
            rt.sizeDelta = new Vector2(960f, 62f);
            letter = Label(strip.transform, "E", "", 24, new Color(1f, .80f, .42f), TextAnchor.MiddleCenter);
            At(letter, 24f, 11f, 40f, 40f);
            letGo = Label(strip.transform, "LetGo", SeaWords.LetGo, 24, Cream);
            At(letGo, 72f, 11f, 330f, 40f);
            waves = Label(strip.transform, "Waves", "", 24, Cream, TextAnchor.MiddleCenter);
            At(waves, 410f, 11f, 160f, 40f);
            wind = Label(strip.transform, "Wind", SeaWords.Wind, 24, Cream, TextAnchor.MiddleRight);
            At(wind, 570f, 11f, 110f, 40f);
            straight = Arrow(false);
            slanting = Arrow(true);
            arrow = Icon(strip.transform, "Arrow", straight);
            At(arrow, 692f, 15f, 32f, 32f);
            var middle = arrow.rectTransform;
            middle.pivot = Vector2.one * .5f;
            middle.anchoredPosition = new Vector2(708f, -31f);
            force = Label(strip.transform, "Force", "", 24, Cream);
            At(force, 734f, 11f, 76f, 40f);
            hour = Label(strip.transform, "Hour", "", 24, Cream, TextAnchor.MiddleRight);
            At(hour, 820f, 11f, 112f, 40f);
            canvas.enabled = false;
        }

        private Text force;

        public void Show(bool on, int height, Vector2 way, float push, float time)
        {
            canvas.enabled = on;
            if (!on) return;
            if (key != ShortcutKeys.For(KeyCode.E)) letter.text = ShortcutKeys.Label("E");     // the player may give it another key, out here too
            key = ShortcutKeys.For(KeyCode.E);
            Put(waves, string.Format(SeaWords.Waves, height));
            Put(force, push > 0f ? Mathf.RoundToInt(push * 100f) + "%" : "0%");
            Put(hour, $"{(int)time:00}:{(int)(time % 1f * 60f + .01f):00}");
            int eighth = SeaRules.Eighth(way);
            arrow.sprite = eighth % 2 == 0 ? straight : slanting;
            arrow.rectTransform.localRotation = Quaternion.Euler(0f, 0f, eighth / 2 * 90f);
        }

        private static void Put(Text text, string words)
        {
            if (text.text != words) text.text = words;
        }

        // Two small arrows, to the right and up to the right; the other six are these turned by quarters.
        private static Sprite Arrow(bool slant)
        {
            string[] rows = slant
                ? new[] { ".........", "...#####.", "......##.", ".....###.", "....##.#.", "...##..#.", "..##.....", ".##......", "........." }
                : new[] { ".........", ".....#...", ".....##..", "......##.", ".########", "......##.", ".....##..", ".....#...", "........." };
            var sheet = new Texture2D(9, 9, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, name = "SeaArrow" };
            for (int y = 0; y < 9; y++)
                for (int x = 0; x < 9; x++)
                    sheet.SetPixel(x, 8 - y, rows[y][x] == '#' ? Cream : Color.clear);
            sheet.Apply();
            return Sprite.Create(sheet, new Rect(0, 0, 9, 9), Vector2.one * .5f, 24f);
        }

        private void OnDestroy()
        {
            foreach (var one in new[] { straight, slanting })
                if (one)
                {
                    Destroy(one.texture);
                    Destroy(one);
                }
        }
    }
}
