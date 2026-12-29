using System;
using System.Collections.Generic;
using FantasyMerchant.Player;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// Shows a boss over the whole screen when the hero walks up to it (see BossMeeting), then gives the game back. The game
    /// stands still meanwhile. Space, Enter, E, Esc or a click ends it; the walking keys do not, since the hero is running then.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class BossIntroScene : MonoBehaviour
    {
        private const int Order = short.MaxValue - 3;
        private const float Bar = 24f, RibbonWidth = 700f, RibbonHeight = 84f, RibbonLow = 76f, BoardWidth = 560f, BoardHeight = 56f, BoardLow = 30f;     // in reference pixels, four to a drawn one
        private const float LightFps = 7f;

        private static BossIntroScene live;

        private IntroStoryStage stage;
        private RectTransform scene;
        private Texture2D figure, back;
        private BossLook.Cell cell;
        private IReadOnlyList<(string picture, Vector2 at)> lights;
        private Sprite[] hero;
        private Image top, low, ribbon, board, veil, flash;
        private Text nameText, titleText, skipText;
        private AudioSource voice;
        private string bossName;
        private float age, before = 1f;
        private int shown;

        public static bool IsVisible => live != null;

        /// <summary>Who is on the stage; null when nobody is.</summary>
        public static string BossId => live ? live.stage.Page.Id : null;

        public static float Age => live ? live.age : 0f;

        /// <summary>Opens the scene of a boss. False when it has none or something else fills the screen; the fight begins all the same.</summary>
        public static bool Show(string bossId, string bossName)
        {
            if (!Application.isPlaying || live || !BossLook.Knows(bossId) || OnboardingWelcomeUiBlockRules.ShouldBlockWorldHotkeys) return false;
            var host = new GameObject("__BossIntroScene");
            DontDestroyOnLoad(host);
            live = host.AddComponent<BossIntroScene>();
            live.Begin(bossId, bossName);
            return true;
        }

        private void Begin(string id, string shownName)
        {
            before = Time.timeScale <= 0f ? 1f : Time.timeScale;
            Time.timeScale = 0f;
            bossName = shownName;
            cell = BossLook.CellOf(BossLook.OnStage(id));
            figure = BossLook.Figure(BossLook.OnStage(id));
            back = BossLook.Back(id);
            lights = BossLook.Lights(id);
            hero = FromBehind(PlayerStats.Instance);
            voice = gameObject.AddComponent<AudioSource>();
            voice.playOnAwake = false;
            voice.ignoreListenerPause = true;
            stage = IntroStoryStage.Create(transform, Order);
            stage.Direct = Move;
            var scaler = stage.GetComponent<CanvasScaler>();                       // the boss is always seen from head to foot; a wide screen shows more of the room
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 1f;
            Canvas front = PixelUi.Overlay(transform, "BossWords", Order + 1);
            flash = PixelUi.Box(front.transform, "Flash", Color.clear);
            top = PixelUi.Frame(front.transform, "BarTop", PixelUi.Skin.Plaque);
            low = PixelUi.Frame(front.transform, "BarLow", PixelUi.Skin.Plaque);
            bool speaks=FantasyMerchant.Story.FourthPage.LichSpeech(id);
            board = Sign(front.transform, "Board", PixelUi.Skin.Plaque, speaks?900f:BoardWidth, BoardHeight, BoardLow);
            titleText = PixelUi.Label(board.transform, "Title", speaks?"You have the date. Now read what fell due.":BossIntroRules.Title(id), speaks?24:PixelUi.HeadText, PixelUi.Cream, TextAnchor.MiddleCenter);
            PixelUi.Stretch(titleText.rectTransform, 12f, 12f, 12f, 4f);
            ribbon = Sign(front.transform, "Ribbon", PixelUi.Skin.Ribbon, RibbonWidth, RibbonHeight, RibbonLow);
            nameText = PixelUi.Label(ribbon.transform, "Name", string.Empty, PixelUi.TitleText * 3 / 2, new Color(1f, .86f, .46f), TextAnchor.MiddleCenter);
            PixelUi.Stretch(nameText.rectTransform, 0f, 0f, 0f, 4f);
            skipText = PixelUi.Label(front.transform, "Skip", "Skip (Space)", PixelUi.BodyText, Color.clear, TextAnchor.LowerRight);
            PixelUi.Stretch(skipText.rectTransform, 0f, 0f, 40f, Bar + 10f);
            var edge = skipText.gameObject.AddComponent<Outline>();                  // some rooms are light down there
            edge.effectColor = new Color(.06f, .03f, .09f, .9f);
            edge.effectDistance = new Vector2(2f, -2f);
            veil = PixelUi.Box(front.transform, "Veil", Color.black);
            foreach (Image whole in new[] { flash, veil })
            {
                PixelUi.Stretch(whole.rectTransform);
                whole.raycastTarget = false;
            }

            Edge(top.rectTransform, 1f, Bar);
            Edge(low.rectTransform, 0f, Bar);
            stage.Show(BossIntroRules.Page(id));
            scene = (RectTransform)stage.transform.Find("Scene");
            Draw();
        }

        /// <summary>The hero as the game shows it now, walking away from us; empty when it has no such pictures.</summary>
        private static Sprite[] FromBehind(PlayerStats player)
        {
            WorldArtSkin skin = player ? WorldArtSkin.Of(player.gameObject) : null;
            string id = (skin ? skin.Id : MerchantLook.Id) + WorldArtSkin.BackSuffix;
            return WorldArt.Has(id) ? WorldArt.Frames(id) : Array.Empty<Sprite>();
        }

        /// <summary>A sign in the middle, just above the lower edge.</summary>
        private static Image Sign(Transform parent, string name, PixelUi.Skin skin, float width, float height, float above)
        {
            Image sign = PixelUi.Frame(parent, name, skin);
            RectTransform rt = sign.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(.5f, 0f);
            rt.sizeDelta = new Vector2(width, height);
            rt.anchoredPosition = new Vector2(0f, above);
            sign.gameObject.SetActive(false);
            return sign;
        }

        private static void Edge(RectTransform bar, float edge, float height)
        {
            bar.anchorMin = new Vector2(0f, edge);
            bar.anchorMax = new Vector2(1f, edge);
            bar.pivot = new Vector2(.5f, edge);
            bar.sizeDelta = new Vector2(0f, height);
        }

        private void OnDestroy()
        {
            if (figure) Destroy(figure);
            if (live != this) return;
            live = null;
            if (Time.timeScale == 0f) Time.timeScale = before;
        }

        private void Update()
        {
            age += Mathf.Min(.1f, Time.unscaledDeltaTime);
            if (age > BossIntroRules.SkipAfter && age < BossIntroRules.Seconds - BossIntroRules.Fade && Wanted()) Skip();
            if (age >= BossIntroRules.Seconds)
            {
                Finish();
                return;
            }

            Draw();
        }

        private static bool Wanted() => ShortcutKeys.Down(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || ShortcutKeys.Down(KeyCode.E) || Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(0);

        /// <summary>Straight to the end: it only fades out.</summary>
        public void Skip() => age = Mathf.Max(age, BossIntroRules.Seconds - BossIntroRules.Fade);

        private void Finish()
        {
            live = null;
            Time.timeScale = before;
            Destroy(gameObject);
        }

        private void Draw()
        {
            scene.localScale = Vector3.one * BossIntroRules.Zoom(age);
            scene.anchoredPosition = BossIntroRules.Shake(age);
            float bars = BossIntroRules.Bars(age), open = BossIntroRules.Ribbon(age), down = BossIntroRules.Board(age);
            top.rectTransform.anchoredPosition = new Vector2(0f, Bar * (1f - bars));
            low.rectTransform.anchoredPosition = new Vector2(0f, -Bar * (1f - bars));
            ribbon.gameObject.SetActive(open > .02f);
            ribbon.rectTransform.sizeDelta = new Vector2(RibbonWidth * open, RibbonHeight);
            board.gameObject.SetActive(down > .02f);
            board.rectTransform.anchoredPosition = new Vector2(0f, Mathf.Lerp(RibbonLow + 8f, BoardLow, down));
            veil.color = new Color(0f, 0f, 0f, BossIntroRules.Dark(age));
            flash.color = new Color(1f, .96f, .86f, BossIntroRules.Flash(age));
            int letters = Mathf.Clamp((int)((age - BossIntroRules.NameAt) * BossIntroRules.NameLettersPerSecond), 0, bossName.Length);
            if (letters != shown)
            {
                if (letters > shown) RetroTextBlip.Speak(voice, bossName[letters - 1], .55f);
                shown = letters;
                nameText.text = bossName.Substring(0, shown) + "<color=#00000000>" + bossName.Substring(shown) + "</color>";        // the rest keeps its room
            }

            skipText.color = Faint(.85f * Mathf.Clamp01((age - BossIntroRules.SkipAfter) * 3f));
        }

        private static Color Faint(float strong) => new(PixelUi.Cream.r, PixelUi.Cream.g, PixelUi.Cream.b, strong);

        // ---- on the stage ----------------------------------------------------------------------------------------------------

        private void Move(string actor, RawImage raw, float _)
        {
            Vector2 foot = new(BossIntroRules.FootX + BossIntroRules.Aside(age), BossIntroRules.FootY);
            switch (actor)
            {
                case "back": Put(raw, back, new Rect(0f, 0f, 1f, 1f), BossLook.RoomSize, -(Vector2)BossLook.Seen, new Vector2(0f, 1f)); break;
                case "shade":
                    Put(raw, BossLook.Shade, new Rect(0f, 0f, 1f, 1f), new Vector2(cell.Size.x * .84f, 22f), foot, new Vector2(.5f, .5f));
                    break;
                case "boss": Boss(raw, foot); break;
                case "wave0": Wave(raw, foot, age - BossIntroRules.RoarAt); break;
                case "wave1": Wave(raw, foot, age - BossIntroRules.RoarAt - .28f); break;
                case "heroshade": Put(raw, hero.Length > 0 ? BossLook.Shade : null, new Rect(0f, 0f, 1f, 1f), new Vector2(24f, 7f), BossIntroRules.HeroAt(age), new Vector2(.5f, .5f)); break;
                case "hero": Put(raw, hero.Length > 0 ? hero[Mathf.Min(BossIntroRules.HeroStep(age), hero.Length - 1)] : null, BossIntroRules.HeroAt(age)); break;
                default: Light(raw, actor[^1] - '0'); break;
            }
        }

        private void Light(RawImage raw, int number)
        {
            (string picture, Vector2 at) = lights[number];
            Sprite[] burning = WorldArt.Frames(picture);
            Put(raw, burning.Length > 0 ? burning[(int)(age * LightFps + number * 1.7f) % burning.Length] : null, at);
        }

        /// <summary>A picture of the game itself, with its foot at a place of the stage.</summary>
        private static void Put(RawImage raw, Sprite sprite, Vector2 at)
        {
            Rect r = sprite ? sprite.rect : default;
            Texture2D sheet = sprite ? sprite.texture : null;
            Put(raw, sheet, sheet ? new Rect(r.x / sheet.width, r.y / sheet.height, r.width / sheet.width, r.height / sheet.height) : default, r.size, at, sprite ? sprite.pivot / r.size : default);
        }

        private static void Put(RawImage raw, Texture2D picture, Rect cut, Vector2 size, Vector2 at, Vector2 pivot)
        {
            raw.enabled = picture;
            if (!picture) return;
            raw.texture = picture;
            raw.uvRect = cut;
            raw.rectTransform.pivot = pivot;
            raw.rectTransform.sizeDelta = size;
            raw.rectTransform.anchoredPosition = new Vector2(Mathf.Round(at.x * 4f) * .25f, -Mathf.Round(at.y * 4f) * .25f);
        }

        private void Boss(RawImage raw, Vector2 foot)
        {
            Put(raw, figure, BossLook.Cut(BossIntroRules.Frame(age)), cell.Size, foot, new Vector2((float)cell.Foot.x / cell.Size.x, 1f - (float)cell.Foot.y / cell.Size.y));
            raw.rectTransform.localScale = BossIntroRules.Shape(age);
            raw.color = Color.Lerp(new Color(.05f, .03f, .11f), Color.white, BossIntroRules.Light(age));
        }

        private static void Wave(RawImage raw, Vector2 foot, float since)
        {
            const int frames = 6;
            const float fps = 11f;
            int f = Mathf.FloorToInt(since * fps);
            Texture2D picture = f >= 0 && f < frames ? BossLook.Wave : null;
            Put(raw, picture, new Rect(0f, (frames - 1f - f) / frames, 1f, 1f / frames), new Vector2(480f, 120f), foot, new Vector2(.5f, .5f));
        }
    }
}
