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
        private const float TopBar = 36f, LowBar = 132f;                    // in reference pixels, four to a drawn one

        private static BossIntroScene live;

        private IntroStoryStage stage;
        private RectTransform scene;
        private Texture2D figure, back;
        private BossLook.Cell cell;
        private Image top, low, veil, flash;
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
            cell = BossLook.CellOf(id);
            figure = BossLook.Figure(id);
            back = BossLook.Back(id);
            voice = gameObject.AddComponent<AudioSource>();
            voice.playOnAwake = false;
            voice.ignoreListenerPause = true;
            stage = IntroStoryStage.Create(transform, Order);
            stage.Direct = Move;
            Canvas front = PixelUi.Overlay(transform, "BossWords", Order + 1);
            flash = PixelUi.Box(front.transform, "Flash", Color.clear);
            top = PixelUi.Frame(front.transform, "BarTop", PixelUi.Skin.Night);
            low = PixelUi.Frame(front.transform, "BarLow", PixelUi.Skin.Night);
            nameText = PixelUi.Label(low.transform, "Name", string.Empty, PixelUi.TitleText * 2, new Color(1f, .84f, .42f), TextAnchor.MiddleLeft);
            PixelUi.Stretch(nameText.rectTransform, 96f, 6f, 60f, 48f);
            titleText = PixelUi.Label(low.transform, "Title", BossIntroRules.Title(id), PixelUi.HeadText, PixelUi.Cream, TextAnchor.MiddleLeft);
            PixelUi.Stretch(titleText.rectTransform, 98f, 80f, 60f, 14f);
            skipText = PixelUi.Label(low.transform, "Skip", "Skip (Space)", PixelUi.BodyText, Color.clear, TextAnchor.LowerRight);
            PixelUi.Stretch(skipText.rectTransform, 0f, 0f, 40f, 22f);
            veil = PixelUi.Box(front.transform, "Veil", Color.black);
            foreach (Image whole in new[] { flash, veil })
            {
                PixelUi.Stretch(whole.rectTransform);
                whole.raycastTarget = false;
            }

            Edge(top.rectTransform, 1f, TopBar);
            Edge(low.rectTransform, 0f, LowBar);
            stage.Show(BossIntroRules.Page(id));
            scene = (RectTransform)stage.transform.Find("Scene");
            Draw();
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

        private static bool Wanted() => Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(0);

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
            float bars = BossIntroRules.Bars(age);
            top.rectTransform.anchoredPosition = new Vector2(0f, TopBar * (1f - bars));
            low.rectTransform.anchoredPosition = new Vector2(0f, -LowBar * (1f - bars));
            veil.color = new Color(0f, 0f, 0f, BossIntroRules.Dark(age));
            flash.color = new Color(1f, .96f, .86f, BossIntroRules.Flash(age));
            int letters = Mathf.Clamp((int)((age - BossIntroRules.NameAt) * BossIntroRules.NameLettersPerSecond), 0, bossName.Length);
            if (letters != shown)
            {
                if (letters > shown) RetroTextBlip.Speak(voice, bossName[letters - 1], .55f);
                shown = letters;
                nameText.text = bossName.Substring(0, shown);
            }

            float title = Mathf.SmoothStep(0f, 1f, (age - BossIntroRules.TitleAt) / .5f);
            titleText.color = Faint(title);
            skipText.color = Faint(.6f * Mathf.Clamp01((age - BossIntroRules.SkipAfter) * 3f));
        }

        private static Color Faint(float strong) => new(PixelUi.Cream.r, PixelUi.Cream.g, PixelUi.Cream.b, strong);

        // ---- on the stage ----------------------------------------------------------------------------------------------------

        private void Move(string actor, RawImage raw, float _)
        {
            Vector2 foot = new(BossIntroRules.FootX + BossIntroRules.Aside(age), BossIntroRules.FootY);
            switch (actor)
            {
                case "back": Put(raw, back, new Rect(0f, 0f, 1f, 1f), new Vector2(back ? back.width : 0f, back ? back.height : 0f), Vector2.zero, new Vector2(0f, 1f)); break;
                case "shade":
                    Put(raw, BossLook.Shade, new Rect(0f, 0f, 1f, 1f), new Vector2(cell.Size.x * .84f, 22f), foot, new Vector2(.5f, .5f));
                    break;
                case "boss": Boss(raw, foot); break;
                case "wave0": Wave(raw, foot, age - BossIntroRules.RoarAt); break;
                case "wave1": Wave(raw, foot, age - BossIntroRules.RoarAt - .28f); break;
            }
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
            const float one = 1f / BossLook.Frames;
            Put(raw, figure, new Rect(BossIntroRules.Frame(age) * one, 0f, one, 1f), cell.Size, foot, new Vector2((float)cell.Foot.x / cell.Size.x, 1f - (float)cell.Foot.y / cell.Size.y));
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
