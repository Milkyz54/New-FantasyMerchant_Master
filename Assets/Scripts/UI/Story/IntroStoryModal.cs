using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using FantasyMerchant.Sounds;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// Tells the opening story after the character is made, page by page, and then lets the first morning begin. The game stands still
    /// meanwhile, so day 1 starts at six however long the player reads.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class IntroStoryModal : MonoBehaviour
    {
        private const int Order = short.MaxValue - 3;
        private const float Fade = .45f;

        private static IntroStoryModal live;

        private IntroStoryStage stage;
        private Canvas front;
        private Text words, hint;
        private Image veil;
        private AudioSource voice;
        private string line = string.Empty;
        private int at = -1, shown;
        private float age, leaving = -1f, before = 1f;

        public static bool IsVisible => live != null;

        /// <summary>Which page is open, from 0; -1 when the story is not running.</summary>
        public static int PageIndex => live ? live.at : -1;

        public static bool PageFullyTold => live && live.shown >= live.line.Length;

        public static void Show()
        {
            if (!Application.isPlaying || live) return;
            var host = new GameObject("__IntroStoryModal");
            DontDestroyOnLoad(host);
            live = host.AddComponent<IntroStoryModal>();
        }

        private void Awake()
        {
            before = Time.timeScale <= 0f ? 1f : Time.timeScale;
            Time.timeScale = 0f;
            voice = gameObject.AddComponent<AudioSource>();
            voice.playOnAwake = false;
            voice.ignoreListenerPause = true;
            stage = IntroStoryStage.Create(transform, Order);
            Build();
            Open(0);
        }

        private void OnDestroy()
        {
            if (live != this) return;
            live = null;
            if (Time.timeScale == 0f) Time.timeScale = before;
        }

        private void Build()
        {
            front = PixelUi.Overlay(transform, "StoryWords", Order + 1);
            veil = PixelUi.Box(front.transform, "Veil", Color.black);
            PixelUi.Stretch(veil.rectTransform);
            veil.raycastTarget = false;
            Image board = PixelUi.Frame(front.transform, "Words", PixelUi.Skin.Window);
            RectTransform rt = board.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(.5f, 0f);
            rt.anchoredPosition = new Vector2(0f, 34f);
            rt.sizeDelta = new Vector2(1480f, 206f);
            words = PixelUi.Label(board.transform, "Line", string.Empty, PixelUi.HeadText, PixelUi.Ink, TextAnchor.UpperLeft);
            PixelUi.Stretch(words.rectTransform, 48f, 40f, 48f, 30f);
            words.lineSpacing = 1.12f;
            hint = PixelUi.Label(board.transform, "Hint", IntroStoryRules.NextHint, PixelUi.SmallText, PixelUi.InkSoft, TextAnchor.LowerRight);
            PixelUi.Stretch(hint.rectTransform, 48f, 16f, 40f, 16f);
            Button skip = PixelUi.Press(front.transform, "Skip", IntroStoryRules.SkipLabel, PixelUi.Skin.Wood);
            RectTransform corner = (RectTransform)skip.transform;
            corner.anchorMin = corner.anchorMax = corner.pivot = Vector2.one;
            corner.anchoredPosition = new Vector2(-34f, -30f);
            corner.sizeDelta = new Vector2(190f, 54f);
            skip.onClick.AddListener(Skip);
        }

        private void Open(int page)
        {
            bool stays = IntroStoryRules.StaysOn(page) && at == page - 1;
            at = page;
            age = stays ? Fade : 0f;
            shown = 0;
            leaving = -1f;
            if (!stays) stage.Show(IntroStoryRules.Pages[page]);
            if (IntroStoryRules.Pages[page].Sound is { } noise) SoundHost.Noise(noise);
            line = IntroStoryRules.Tell(IntroStoryRules.Pages[page], OnboardingCharacterCreateSaveBridge.DisplayName, OnboardingCharacterCreateSaveBridge.FarmName, OnboardingCharacterCreateSaveBridge.FavoriteThing);
            words.text = string.Empty;
        }

        /// <summary>Shows the rest of the words, or turns the page when they are all there.</summary>
        public void Next()
        {
            if (leaving >= 0f) return;
            if (shown < line.Length) age = Mathf.Max(age, Fade + line.Length / IntroStoryRules.LettersPerSecond + .01f);
            else if (IntroStoryRules.StaysOn(at + 1)) Open(at + 1);
            else leaving = 0f;
        }

        /// <summary>Ends the story from any page.</summary>
        public void Skip()
        {
            at = IntroStoryRules.Pages.Length - 1;
            leaving = Mathf.Max(0f, leaving);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape)) Skip();
            else if (Input.anyKeyDown && !OverSkip()) Next();
            Step(Mathf.Min(.1f, Time.unscaledDeltaTime));
        }

        private static bool OverSkip()
        {
            var events = UnityEngine.EventSystems.EventSystem.current;
            return Input.GetMouseButtonDown(0) && events && events.IsPointerOverGameObject();
        }

        private void Step(float dt)
        {
            age += dt;
            float dark = 1f - Mathf.Clamp01(age / Fade);
            if (leaving >= 0f)
            {
                leaving += dt;
                dark = Mathf.Clamp01(leaving / Fade);
                if (leaving >= Fade)
                {
                    if (at + 1 < IntroStoryRules.Pages.Length) Open(at + 1);
                    else { Finish(); return; }
                    dark = 1f;
                }
            }
            bool last = at == IntroStoryRules.Pages.Length - 1;
            Color tone = last && leaving >= 0f ? new Color(1f, .95f, .80f) : Color.black;           // the last page opens into the morning
            tone.a = dark;
            veil.color = tone;
            int now = IntroStoryRules.LettersAt(line, age - Fade);
            if (now != shown)
            {
                if (now - shown < 6 && now % 2 == 0) RetroTextBlip.Speak(voice, line[now - 1]);
                shown = now;
                // The rest of the line is there but clear, so words do not jump to the next row while they are written.
                words.text = shown >= line.Length ? line : line.Substring(0, shown) + "<color=#00000000>" + line.Substring(shown) + "</color>";
            }
            hint.text = last ? IntroStoryRules.BeginHint : IntroStoryRules.NextHint;
            hint.enabled = shown >= line.Length && Mathf.Repeat(Time.unscaledTime, 1.2f) < .85f;
        }

        private void Finish()
        {
            OnboardingSaveBridge.MarkEntryStoryTold();
            WakeAtSix();
            Destroy(gameObject);
            live = null;
            Time.timeScale = before;
            OnboardingEntryRuntimeBridge.ShowNextInFlow();
        }

        // Making the character took some of the first morning; give it back.
        private static void WakeAtSix()
        {
            var clock = FindFirstObjectByType<GameClock>();
            if (!clock || clock.Day != 1 || clock.Month != 1 || clock.Year != 1) return;
            clock.ResetToStart();
            if (FindFirstObjectByType<TimeSystem>() is { } hours && hours) hours.SetHourSilently(clock.Hour);
        }
    }
}
