using FantasyMerchant.UI;
using FantasyMerchant.World;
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
        private const float Plain = 960f, Favoured = 400f;
        private Canvas canvas, own;
        private RectTransform strip, badge;
        private Text favour, favourAlone;
        private Image star;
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
            var rt = this.strip = strip.rectTransform;
            rt.anchorMin = rt.anchorMax = new Vector2(.5f, 0f);
            rt.pivot = new Vector2(.5f, 0f);
            rt.anchoredPosition = new Vector2(0f, Low);
            rt.sizeDelta = new Vector2(Plain, 62f);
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
            star = Icon(strip.transform, "FavourMark", WorldArt.Get("lb_favour"));
            At(star, 822f, 7f, 48f, 48f);
            favour = Label(strip.transform, "Favour", "", 24, new Color(.70f, .93f, 1f));
            At(favour, 878f, 11f, 350f, 40f);
            canvas.enabled = false;
            // The same without the wheel: a small frame of its own, over the board of the fishing.
            own = Overlay(transform, "FavourAlone", Order);
            var frame = Frame(own.transform, "Frame", Skin.Night);
            frame.raycastTarget = false;
            badge = frame.rectTransform;
            badge.anchorMin = badge.anchorMax = badge.pivot = new Vector2(.5f, 0f);
            badge.anchoredPosition = new Vector2(0f, AboveBoard);
            badge.sizeDelta = new Vector2(452f, 62f);
            At(Icon(frame.transform, "FavourMark", WorldArt.Get("lb_favour")), 20f, 7f, 48f, 48f);
            favourAlone = Label(frame.transform, "Favour", "", 24, new Color(.70f, .93f, 1f));
            At(favourAlone, 78f, 11f, 352f, 40f);
            own.enabled = false;
        }

        private const float AboveBoard = 166f;

        /// <summary>Ink's Favour: how much of its hour is left, and that it waits while the line is not in the water.</summary>
        public void Favour(float seconds, bool steering, bool runs)
        {
            bool on = seconds > 0f;
            own.enabled = on && !steering;
            star.enabled = favour.enabled = on;
            float wide = on ? Plain + Favoured : Plain;
            if (strip.sizeDelta.x != wide)
            {
                strip.sizeDelta = new Vector2(wide, 62f);
                At(hour, wide - 140f, 11f, 112f, 40f);
            }
            if (!on) return;
            string words = string.Format(runs ? SeaWords.FavourRuns : SeaWords.FavourRests, SeaFavour.Clock(seconds));
            Put(favour, words);
            Put(favourAlone, words);
        }

        // ---- the hunt ---------------------------------------------------------------------------------------------------------------

        private Canvas hunt, hurry;
        private readonly Image[] balls = new Image[SeaFleetRules.Shots.Length];
        private Text refuge, press;
        private Image road;
        private int told = -1;

        /// <summary>The Overdue Fleet: how many balls are still to come, and which way it is to where they may not follow. Whoever holds a rod is told that E takes the wheel.</summary>
        public void Hunt(bool on, int left, (bool light, Vector2 way) safe, bool fishing)
        {
            if (!hunt)
            {
                if (!on && !fishing) return;
                LayHunt();
            }
            hunt.enabled = on;
            hurry.enabled = fishing;
            if (fishing) Put(press, ShortcutKeys.Label("E") + "  " + SeaWords.TakeWheelNow);
            if (!on) return;
            for (int i = 0; i < balls.Length; i++) balls[i].color = i < left ? Color.white : new Color(0f, 0f, 0f, .35f);
            int which = safe.light ? 1 : 0;
            if (told != which) refuge.text = string.Format(SeaWords.NotTheirs, safe.light ? SeaPlaces.Name(SeaMap.LanternRock) : SeaWords.TheNarrows);
            told = which;
            int eighth = SeaRules.Eighth(safe.way);
            road.sprite = eighth % 2 == 0 ? straight : slanting;
            road.rectTransform.localRotation = Quaternion.Euler(0f, 0f, eighth / 2 * 90f);
        }

        private void LayHunt()
        {
            const float Wide = 700f, High = 112f;
            hunt = Overlay(transform, "Hunt", Order);
            var board = Frame(hunt.transform, "Board", Skin.Night);
            board.raycastTarget = false;
            var rt = board.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -22f);
            rt.sizeDelta = new Vector2(Wide, High);
            At(Label(board.transform, "Title", SeaWords.Fleet, HeadText, new Color(1f, .55f, .45f)), 30f, 12f, 380f, 42f);
            for (int i = 0; i < balls.Length; i++) At(balls[i] = Icon(board.transform, "Ball" + i, SeaArt.Get("lf_ball-0")), Wide - 30f - (balls.Length - i) * 52f, 16f, 42f, 34f);
            refuge = Label(board.transform, "Refuge", "", 24, Cream);
            At(refuge, 30f, 60f, 570f, 40f);
            road = Icon(board.transform, "Road", straight);
            At(road, Wide - 78f, 62f, 36f, 36f);
            var middle = road.rectTransform;
            middle.pivot = Vector2.one * .5f;
            middle.anchoredPosition = new Vector2(Wide - 60f, -80f);
            hurry = Overlay(transform, "Hurry", Order);
            var sign = Frame(hurry.transform, "Sign", Skin.Gold);
            sign.raycastTarget = false;
            rt = sign.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(.5f, 0f);
            rt.anchoredPosition = new Vector2(0f, AboveBoard + 72f);        // over the board one is looking at, and over the favour
            rt.sizeDelta = new Vector2(420f, 66f);
            press = Label(sign.transform, "Press", "", 28, PixelUi.Ink, TextAnchor.MiddleCenter);
            Stretch(press.rectTransform, 12f, 6f, 12f, 8f);
        }

        /// <summary>The favour's own words, for tests.</summary>
        public string FavourLine => own.enabled ? favourAlone.text : canvas.enabled && favour.enabled ? favour.text : null;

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
