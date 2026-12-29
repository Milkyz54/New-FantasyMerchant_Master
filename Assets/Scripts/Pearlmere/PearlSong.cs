using System;
using FantasyMerchant.Fishing;
using FantasyMerchant.Sea;
using FantasyMerchant.Sounds;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.UI;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.Pearlmere
{
    /// <summary>
    /// The song, a hand on somebody's fin, a bell: the bar of the fishing game, one light for every note. A note that is missed is asked for once
    /// more, as often as it takes. The clock stands still meanwhile.
    /// </summary>
    [DefaultExecutionOrder(510)]
    public sealed class PearlSong : MonoBehaviour
    {
        private const int Order = 30610;
        private const float Wide = 860f, High = 232f, BarLeft = 60f, BarWide = Wide - 2f * BarLeft, BarTop = 112f, BarHigh = 44f, Inset = 6f;
        private static readonly Color Zone = new(.33f, .80f, .74f), ZoneLit = new(.66f, 1f, .92f), Dark = new(.30f, .36f, .50f, .85f);

        /// <summary>The lullaby, as steps of the voice; every song of the city is made of it.</summary>
        private static readonly float[] Tune = { 1f, 1.1892f, 1.4983f, 1.3348f, 1.1892f };

        private static PearlSong live;
        private int[] verses;
        private int verse, note, opened;
        private float at, way = 1f, from, width, told;
        private string line, miss;
        private Action done, leave;
        private bool holds;
        private Text words, keys;
        private Image green, needle, bead;
        private RectTransform lights;
        private Image[] pearls;

        public static bool IsOpen => live;

        /// <summary>Where the float is, and the green part: for whoever plays it without eyes.</summary>
        public static (float At, float From, float Width) Bar => live ? (live.at, live.from, live.width) : default;
        public static int Notes { get; private set; }
        public static int Misses { get; private set; }

        /// <summary>One verse after the other, each with so many notes.</summary>
        public static void Play(string line, string miss, Action done, params int[] verses)
        {
            Close();
            live = new GameObject("PearlSong").AddComponent<PearlSong>();
            (live.verses, live.line, live.miss, live.done, live.opened) = (verses, line, miss, done, Time.frameCount);
            MenuPause.Hold();
            live.holds = true;
            live.Lay();
            live.Begin();
        }

        /// <summary>The same for nothing but the pleasure of it: one verse, and Esc leaves in the middle. Says how it went: all of it or not, and how many notes were missed.</summary>
        public static void Practise(int notes, Action<bool, int> after)
        {
            int before = Misses;
            Play(PearlWords.OnlyPractice, PearlWords.MissNote, () => after(true, Misses - before), notes);
            live.leave = () => after(false, Misses - before);
            live.Count();
        }

        public static void Leave()
        {
            if (!live || live.leave == null) return;
            var go = live.leave;
            Close();
            go();
        }

        public static void Close()
        {
            if (!live) return;
            var song = live;
            live = null;
            song.Let();
            Destroy(song.gameObject);
        }

        private void Let()
        {
            if (holds) MenuPause.Release();
            holds = false;
        }

        private void Lay()
        {
            var canvas = Overlay(transform, "Song", Order);
            var board = PearlSkin.Frame(canvas.transform, "Board", "deep");
            board.raycastTarget = false;
            var rt = board.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(.5f, 0f);
            rt.anchoredPosition = new Vector2(0f, SeaHud.Low);
            rt.sizeDelta = new Vector2(Wide, High);
            words = Label(rt, "Words", "", 24, Cream, TextAnchor.MiddleCenter);
            At(words, 30f, 16f, Wide - 60f, 32f);
            lights = Node(rt, "Lights");
            At(lights, 0f, 50f, Wide, 56f);
            var groove = PearlSkin.Frame(rt, "Bar", "groove");
            groove.raycastTarget = false;
            At(groove, BarLeft, BarTop, BarWide, BarHigh);
            green = Frame(groove.transform, "Green", Skin.Fill);
            green.raycastTarget = false;
            needle = Box(groove.transform, "Needle", Cream);
            needle.gameObject.AddComponent<PixelUiKeep>();
            needle.raycastTarget = false;
            Upright(needle.rectTransform, new Vector2(4f, BarHigh));
            bead = Icon(groove.transform, "Pearl", PearlArt.Get("s_bubble2"));
            Upright(bead.rectTransform, new Vector2(40f, 40f));
            keys = Label(rt, "Keys", "", SmallText + 2, CreamSoft, TextAnchor.MiddleCenter);
            At(keys, 30f, 170f, Wide - 60f, 40f);
        }

        private static void Upright(RectTransform rt, Vector2 size)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0f, .5f);
            rt.pivot = Vector2.one * .5f;
            rt.sizeDelta = size;
        }

        private void Begin()
        {
            note = 0;
            foreach (Transform old in lights) Destroy(old.gameObject);
            int n = verses[verse];
            pearls = new Image[n];
            for (int i = 0; i < n; i++)
            {
                pearls[i] = Icon(lights, "Light" + i, PearlArt.Get("i_breathpearl"));
                At(pearls[i], Wide * .5f + (i - (n - 1) * .5f) * 66f - 26f, 2f, 52f, 52f);
                pearls[i].color = Dark;
            }
            Tell(line);
            Aim();
        }

        private void Tell(string what)
        {
            words.text = what;
            told = 0f;
            Count();
        }

        private void Count() => keys.text = string.Format(PearlWords.PressLight, ShortcutKeys.Label("Space"), Mathf.Min(note + 1, verses[verse]), verses[verse]) + (leave == null ? "" : "      " + ShortcutKeys.Label("Esc") + "  " + PearlWords.StopSong);

        private void Aim()
        {
            width = PearlRules.Width(note);
            // Never under the float itself, so that nobody has to be faster than they can see.
            for (int i = 0; i < 20; i++)
            {
                from = UnityEngine.Random.Range(.04f, .96f - width);
                if (at < from - .12f || at > from + width + .12f) break;
            }
            float room = BarWide - 2f * Inset;
            At(green, Inset + from * room, Inset, width * room, BarHigh - 2f * Inset);
        }

        private bool Lit => at >= from && at <= from + width;

        private void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, .05f);
            at += way * PearlRules.Pace(note) * dt;
            if (at >= 1f) (at, way) = (1f, -1f);
            else if (at <= 0f) (at, way) = (0f, 1f);
            float room = BarWide - 2f * Inset;
            needle.rectTransform.anchoredPosition = bead.rectTransform.anchoredPosition = new Vector2(Inset + at * room, 0f);
            green.color = Lit ? ZoneLit : Zone;
            told += dt;
            for (int i = 0; i < pearls.Length; i++) pearls[i].color = i < note ? Color.white : i == note ? Color.Lerp(Dark, Color.white, .35f + .35f * Mathf.Sin(told * 6f)) : Dark;
            if (Time.frameCount <= opened + 1) return;
            if (leave != null && Input.GetKeyDown(KeyCode.Escape)) Leave();
            else if (SeaTalk.Pressed) Press();
        }

        public static void Press()
        {
            if (!live) return;
            var song = live;
            if (!song.Lit)
            {
                Misses++;
                SoundHost.Noise("pearl_note", .5f, .53f);
                song.Tell(song.miss);
                song.Aim();
                return;
            }
            Notes++;
            SoundHost.Noise("pearl_note", 1f, Tune[song.note % Tune.Length]);
            song.note++;
            if (song.note < song.verses[song.verse])
            {
                song.Tell(PearlWords.Hit);
                song.Aim();
                return;
            }
            if (++song.verse < song.verses.Length)
            {
                song.Begin();
                return;
            }
            var then = song.done;
            Close();
            then?.Invoke();
        }

        private void OnDestroy()
        {
            Let();
            if (live == this) live = null;
        }
    }
}
