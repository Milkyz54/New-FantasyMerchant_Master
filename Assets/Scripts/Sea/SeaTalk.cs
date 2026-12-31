using System;
using FantasyMerchant.Map;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.UI;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.Sea
{
    /// <summary>
    /// Words at the bottom of the picture, letter by letter with the game's soft tones. A talk waits for a key after each line, and the
    /// world stands still for it; a caption is smaller and goes by itself.
    /// </summary>
    [DefaultExecutionOrder(510)]    // after InteractionManager, so the press that closes it does not open it again
    public sealed class SeaTalk : MonoBehaviour
    {
        private const float LettersPerSecond = 32f;
        private const int Order = 30620;

        private static SeaTalk live;
        private (string who, string words)[] lines;
        private Action done;
        private Text speaker, words, next;
        private Canvas canvas;
        private AudioSource voice;
        private int at, shown, opened;
        private float typed, stays;
        private bool caption;

        public static bool IsOpen => live && !live.caption;

        /// <summary>There are words at the bottom of the picture, a talk or a caption; nothing else is written there meanwhile.</summary>
        public static bool Shown => live;
        internal static Transform Illustration => live && live.canvas ? live.canvas.transform : null;

        /// <summary>The line that is on the screen, for whoever wants to know.</summary>
        public static string Line => live && live.at < live.lines.Length ? live.lines[live.at].words : null;

        public static void Play(Action done, params (string who, string words)[] lines) => Open(lines, done, 0f);

        public static void Caption(string who, string words, float seconds) => Open(new[] { (who, words) }, null, seconds);

        public static void Close()
        {
            if (!live) return;
            var talk = live;
            live = null;
            talk.Let();
            Destroy(talk.gameObject);
        }

        private static void Open((string, string)[] lines, Action done, float seconds)
        {
            Close();
            live = new GameObject("SeaTalk").AddComponent<SeaTalk>();
            (live.lines, live.done, live.stays, live.caption, live.opened) = (lines, done, seconds, seconds > 0f, Time.frameCount);
            live.Lay();
            if (live.caption) return;
            MenuPause.Hold();
            live.holds = true;
        }

        private bool holds;

        private void Let()
        {
            if (holds) MenuPause.Release();
            holds = false;
        }

        private void Lay()
        {
            voice = gameObject.AddComponent<AudioSource>();
            canvas = Overlay(transform, "Words", Order);
            var box = Frame(canvas.transform, "Box", Skin.Night);
            box.raycastTarget = false;
            var rt = box.rectTransform;
            rt.anchorMin = rt.anchorMax = new Vector2(.5f, 0f);
            rt.pivot = new Vector2(.5f, 0f);
            rt.anchoredPosition = new Vector2(0f, SeaHud.Low);
            rt.sizeDelta = caption ? new Vector2(860f, 108f) : new Vector2(1040f, 168f);
            speaker = Label(box.transform, "Who", "", caption ? 22 : HeadText, new Color(1f, .80f, .42f));
            At(speaker, caption ? 32f : 40f, caption ? 14f : 20f, 700f, caption ? 32f : 40f);
            words = Label(box.transform, "Words", "", caption ? 24 : 26, Cream, TextAnchor.UpperLeft);
            At(words, caption ? 32f : 40f, caption ? 52f : 68f, caption ? 796f : 960f, caption ? 40f : 84f);
            next = Label(box.transform, "Next", ShortcutKeys.Label("E"), SmallText, CreamSoft, TextAnchor.MiddleRight);
            At(next, 920f, 124f, 84f, 28f);
            Say(0);
        }

        private void Say(int line)
        {
            at = line;
            typed = 0f;
            shown = 0;
            speaker.text = lines[at].who;
            words.text = "";
            next.enabled = false;
        }

        private void Update()
        {
            float dt = caption ? Time.deltaTime : Time.unscaledDeltaTime;   // a caption waits while the game does,
            canvas.enabled = !caption || !MenuPause.GameStandsStill || SceneCurtain.Covers;     // and lies over no page that is open then
            string whole = lines[at].words;
            if (shown < whole.Length)
            {
                typed += Mathf.Min(dt, .1f) * LettersPerSecond;
                int now = Mathf.Min(whole.Length, (int)typed);
                if (now > shown)
                {
                    if (now % 2 == 0) RetroTextBlip.Speak(voice, whole[now - 1], lines[at].who == SeaWords.Wake ? .62f : 1.05f);
                    shown = now;
                    words.text = Written(whole, shown);
                }
            }
            else if (caption && (stays -= dt) <= 0f)
            {
                Close();
                return;
            }
            if (caption) return;
            next.enabled = shown >= whole.Length;
            if (Time.frameCount <= opened + 1) return;     // the press that opened it
            if (Input.GetKeyDown(KeyCode.Escape)) Finish();
            else if (Pressed) Press();
        }

        /// <summary>
        /// A line of which so many letters are written. The rest is there already, only clear: no word jumps to the next line, and in every
        /// language as much of the line is written as in English (LanguageBook looks for just this).
        /// </summary>
        public static string Written(string whole, int letters) =>
            letters <= 0 ? "" : letters >= whole.Length ? whole : whole.Substring(0, letters) + "<color=#00000000>" + whole.Substring(letters) + "</color>";

        /// <summary>A step in a list or a book: with a walking key, or with the arrow key that walks the same way.</summary>
        public static bool Stepped(KeyCode walk, string arrow) => ShortcutKeys.Down(walk) || Input.GetKeyDown(arrow);

        public static bool Pressed => ShortcutKeys.Down(KeyCode.E) || ShortcutKeys.Down(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetMouseButtonDown(0);

        /// <summary>The first press shows the whole line, the next one goes on.</summary>
        public static void Press()
        {
            if (!live) return;
            var talk = live;
            string whole = talk.lines[talk.at].words;
            if (talk.shown < whole.Length)
            {
                talk.shown = whole.Length;
                talk.words.text = talk.lines[talk.at].words;
            }
            else if (talk.at + 1 < talk.lines.Length) talk.Say(talk.at + 1);
            else talk.Finish();
        }

        private void Finish()
        {
            var after = done;
            Close();
            after?.Invoke();
        }

        private void OnDestroy()
        {
            Let();
            if (live == this) live = null;
        }
    }
}
