using System;
using System.Collections.Generic;
using FantasyMerchant.Player;
using FantasyMerchant.Sea;
using FantasyMerchant.Sounds;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.UI;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.Pearlmere
{
    /// <summary>
    /// The talk box of the city: whoever speaks stands beside their words, the hero on the other side, and sometimes there is an answer to
    /// choose. The clock stands still meanwhile, and no answer is a wrong one for good. Above the water the same box is of the game's own dark wood, and among the cats it is of theirs.
    /// </summary>
    [DefaultExecutionOrder(510)]    // after InteractionManager, so the press that closes it does not open it again
    public sealed class PearlTalk : MonoBehaviour
    {
        private const float LettersPerSecond = 36f;
        private const int Order = 30622, Dots = 4;
        public const float Wide = 1300f, High = 224f;
        private static readonly Color Gold = new(1f, .80f, .42f), Away = new(.42f, .46f, .58f);

        private static PearlTalk live;
        private List<PearlLine> lines;
        private readonly List<(PearlLine line, List<PearlLine> back)> after = new();
        private Action done;
        private Text speaker, words, next;
        private Image left, right, leftFrame, rightFrame;
        private AudioSource voice;
        private Transform choices;
        private readonly List<Button> answers = new();
        private int at, shown, opened, picked;
        private float typed, blink;
        private string guest;
        private bool holds;

        public static bool IsOpen => live;

        /// <summary>The words on the screen, and who says them.</summary>
        public static string Line => live && live.Now is { Answers: null } line ? line.Words : null;
        public static string Speaker => live && live.Now is { Answers: null } line ? line.Who : null;

        /// <summary>How many answers wait for a choice; 0 while somebody speaks.</summary>
        public static int Choices => live ? live.answers.Count : 0;

        private PearlLine Now => at < lines.Count ? lines[at] : null;

        public static bool Play(string talk, Action done, string folk = null)
        {
            var lines = PearlWords.Talk(talk);
            if (lines == null || lines.Count == 0)
            {
                done?.Invoke();
                return false;
            }
            Play(lines, done, folk);
            return true;
        }

        /// <summary>For the people without a name, who says it (their picture) is told apart.</summary>
        public static void Play(List<PearlLine> lines, Action done, string folk = null, bool wood = false)
        {
            Close();
            live = new GameObject("PearlTalk").AddComponent<PearlTalk>();
            (live.lines, live.done, live.opened, live.folk, live.wood) = (lines, done, Time.frameCount, folk, wood);
            live.paw = wood && (Pawprint.PawHarbor.Live || lines.Exists(line => line.Answers == null && Pawprint.PawPeople.Name(line.Who) != null));
            // On the water one sees from the first word on who has come by, also when it is only told what they do.
            if (wood) live.guest = lines.Find(line => line.Answers == null && line.Who.Length > 0 && line.Who != PearlWords.You)?.Who;
            MenuPause.Hold();
            live.holds = true;
            live.Lay();
            live.Say(0);
        }

        private string folk;
        private bool wood, paw;

        private Image Panel(Transform parent, string name, string part) => paw ? Pawprint.PawSkin.Frame(parent, name, Made(part)) : wood ? PixelUi.Frame(parent, name, Made(part)) : PearlSkin.Frame(parent, name, part);

        private static Skin Made(string part) => part == "alcove" ? Skin.Slot : Skin.Night;

        public static void Close()
        {
            if (!live) return;
            var talk = live;
            live = null;
            talk.Let();
            Destroy(talk.gameObject);
        }

        private void Let()
        {
            if (holds) MenuPause.Release();
            holds = false;
        }

        private void Lay()
        {
            voice = gameObject.AddComponent<AudioSource>();
            var canvas = Overlay(transform, "Words", Order);
            var box = Panel(canvas.transform, "Box", "deep");
            box.raycastTarget = false;
            var rt = box.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(.5f, 0f);
            rt.anchoredPosition = new Vector2(0f, SeaHud.Low);
            rt.sizeDelta = new Vector2(Wide, High);
            if (paw) Pawprint.PawSkin.Ears(box.transform, Wide, High);
            (leftFrame, left) = Place(box.transform, "Guest", 14f);
            (rightFrame, right) = Place(box.transform, "Hero", Wide - 214f);
            speaker = Label(box.transform, "Who", "", HeadText, Gold);
            At(speaker, 236f, 20f, 800f, 40f);
            words = Label(box.transform, "Words", "", 28, Cream, TextAnchor.UpperLeft);
            At(words, 236f, 70f, 828f, 112f);
            next = Label(box.transform, "Next", ShortcutKeys.Label("E"), SmallText, CreamSoft, TextAnchor.MiddleRight);
            At(next, 980f, 184f, 84f, 28f);
            choices = Node(canvas.transform, "Answers");
            var up = (RectTransform)choices;
            up.anchorMin = up.anchorMax = up.pivot = new Vector2(.5f, 0f);
            up.anchoredPosition = new Vector2(0f, SeaHud.Low + High + 14f);
            up.sizeDelta = new Vector2(720f, 10f);
        }

        // A small window: the head is always at the same height, the tail goes on below it.
        private (Image, Image) Place(Transform box, string name, float x)
        {
            var frame = Panel(box, name, "alcove");
            frame.raycastTarget = false;
            At(frame, x, 12f, 200f, 200f);
            var pane = Node(frame.transform, "Pane");
            Stretch(pane, 8f, 8f, 8f, 8f);
            pane.gameObject.AddComponent<RectMask2D>();
            var picture = Icon(pane, "Picture", null);
            picture.preserveAspect = false;
            return (frame, picture);
        }

        private static void Show(Image image, Sprite sprite, bool speaks, bool faceLeft, bool cat = false)
        {
            image.enabled = sprite;
            if (!sprite) return;
            image.sprite = sprite;
            int dots = cat ? Dots / 2 : Dots;                    // cats are painted larger for a talk than people are
            float w = sprite.rect.width * dots, h = sprite.rect.height * dots, room = 184f;
            var rt = At(image, 0f, 0f, w, h);
            // Tall ones from the hat down, small ones on the ground.
            rt.pivot = new Vector2(sprite.pivot.x / sprite.rect.width, 1f);
            rt.anchoredPosition = new Vector2(room * .5f, h < room ? h - room : -4f);
            rt.localScale = new Vector3(faceLeft ? -1f : 1f, 1f, 1f);
            image.color = speaks ? Color.white : Away;
        }

        public static Sprite Face(string who, string mood, string folk = null)
        {
            if (who == PearlWords.You)
            {
                var hero = PlayerStats.Instance;
                var skin = hero ? WorldArtSkin.Of(hero.gameObject) : null;
                return skin ? WorldArt.Get(skin.Id) : null;
            }
            if (SeaPeople.Name(who) != null) return SeaPeople.Face(who, mood);
            if (Pawprint.PawPeople.Name(who) != null) return Pawprint.PawPeople.Face(who, mood);
            if (who == "folk") who = folk ?? "c0";
            return PearlArt.Get("mer_" + who + "_" + mood) is { } face && !string.IsNullOrEmpty(mood) ? face : PearlArt.Get("mer_" + who);
        }

        private void Say(int line)
        {
            at = line;
            // Whoever answered and has said it all: back to the talk it belongs to.
            while (at >= lines.Count)
            {
                if (after.Count == 0) { Finish(); return; }
                var (choice, back) = after[after.Count - 1];
                after.RemoveAt(after.Count - 1);
                lines = back;
                at = lines.IndexOf(choice) + (again ? 0 : 1);
                again = false;
            }
            typed = 0f;
            shown = 0;
            foreach (var one in answers) if (one) Destroy(one.gameObject);
            answers.Clear();
            var now = lines[at];
            if (now.Answers != null)
            {
                Ask(now);
                return;
            }
            bool mine = now.Who == PearlWords.You;
            if (!mine && now.Who.Length > 0) guest = now.Who;
            speaker.text = PearlWords.Name(now.Who);
            words.text = "";
            words.color = now.Who.Length == 0 ? CreamSoft : Cream;
            next.enabled = false;
            Paint(now);
        }

        private void Paint(PearlLine now, bool shut = false)
        {
            bool mine = now.Who == PearlWords.You;
            leftFrame.enabled = guest != null;
            Show(left, guest == null ? null : Face(guest, now.Who == guest ? shut ? "calm" : now.Mood : "", folk), now.Who == guest, false, paw && Pawprint.PawPeople.Name(guest) != null);
            Show(right, Face(PearlWords.You, ""), mine, true);
        }

        /// <summary>The number of the answer that was taken last, for whoever asked.</summary>
        public static int Chosen { get; private set; }

        private bool again;

        private void Ask(PearlLine choice)
        {
            picked = 0;
            next.enabled = false;
            for (int i = 0; i < choice.Answers.Count; i++)
            {
                int which = i;
                var button = paw ? Pawprint.PawSkin.Press(choices, "Answer" + i, choice.Answers[i].Words, Skin.Wood, HeadText) : wood ? PixelUi.Press(choices, "Answer" + i, choice.Answers[i].Words, Skin.Wood, HeadText) : PearlSkin.Press(choices, "Answer" + i, choice.Answers[i].Words, "shell");
                var rt = (RectTransform)button.transform;
                rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(.5f, 0f);
                rt.anchoredPosition = new Vector2(0f, (choice.Answers.Count - 1 - i) * (paw ? 78f : 72f));
                rt.sizeDelta = new Vector2(720f, paw ? 74f : 64f);
                button.onClick.AddListener(() => Choose(which));
                answers.Add(button);
            }
            Light();
        }

        private void Light()
        {
            for (int i = 0; i < answers.Count; i++)
                if (paw) Pawprint.PawSkin.Dress((Image)answers[i].targetGraphic, i == picked ? Skin.Gold : Skin.Wood);
                else if (wood) PixelUiLook.Put((Image)answers[i].targetGraphic, i == picked ? Skin.Gold : Skin.Wood);
                else PearlSkin.Dress((Image)answers[i].targetGraphic, i == picked ? "coral" : "shell");
        }

        /// <summary>Takes the answer with this number, from the top.</summary>
        public static void Choose(int which)
        {
            if (!live || live.Now?.Answers is not { } list || which < 0 || which >= list.Count) return;
            var talk = live;
            var answer = list[which];
            SoundHost.Noise("tick", .6f);
            talk.after.Add((talk.Now, talk.lines));
            talk.again = answer.Again;
            Chosen = which;
            var then = new List<PearlLine> { new() { Who = PearlWords.You, Words = answer.Words } };
            then.AddRange(answer.Then);
            talk.lines = then;
            talk.opened = Time.frameCount;
            talk.Say(0);
        }

        private void Update()
        {
            var now = Now;
            if (now == null) return;
            if (now.Answers != null)
            {
                Pick();
                return;
            }
            string whole = now.Words;
            if (shown < whole.Length)
            {
                typed += Mathf.Min(Time.unscaledDeltaTime, .1f) * LettersPerSecond;
                int here = Mathf.Min(whole.Length, (int)typed);
                if (here > shown)
                {
                    float pitch = PearlWords.Voice(now.Who);
                    if (here % 2 == 0 && pitch > 0f) RetroTextBlip.Speak(voice, whole[here - 1], pitch);
                    shown = here;
                    words.text = SeaTalk.Written(whole, shown);
                }
            }
            next.enabled = shown >= whole.Length;
            blink += Time.unscaledDeltaTime;
            if (now.Who == guest && now.Mood.Length == 0 && blink > 3.4f)
            {
                Paint(now, blink < 3.55f);
                if (blink >= 3.55f) blink = 0f;
            }
            if (Time.frameCount <= opened + 1) return;     // the press that opened it
            if (Input.GetKeyDown(KeyCode.Escape)) Hurry();
            else if (SeaTalk.Pressed) Press();
        }

        private void Pick()
        {
            if (Time.frameCount <= opened + 1) return;
            int step = SeaTalk.Stepped(KeyCode.S, "down") ? 1 : SeaTalk.Stepped(KeyCode.W, "up") ? -1 : 0;
            if (step != 0)
            {
                picked = (picked + step + answers.Count) % answers.Count;
                Light();
            }
            if (ShortcutKeys.Down(KeyCode.E) || ShortcutKeys.Down(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)) Choose(picked);
        }

        /// <summary>The first press shows the whole line, the next one goes on.</summary>
        public static void Press()
        {
            if (!live || live.Now is not { Answers: null } now) return;
            var talk = live;
            if (talk.shown < now.Words.Length)
            {
                talk.shown = now.Words.Length;
                talk.words.text = now.Words;
            }
            else talk.Say(talk.at + 1);
        }

        // Esc runs on to the next choice, or to the end.
        private void Hurry()
        {
            opened = Time.frameCount;
            while (live == this && Now is { Answers: null }) Say(at + 1);
        }

        private void Finish()
        {
            var then = done;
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
