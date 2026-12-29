using System;
using System.Collections.Generic;
using FantasyMerchant.Sea;
using FantasyMerchant.Sounds;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.UI;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.Pearlmere
{
    /// <summary>A window of the city. One at a time; the game waits behind it, and Esc closes it unless something has to be decided first.</summary>
    [DefaultExecutionOrder(510)]
    public abstract class PearlPanel : MonoBehaviour
    {
        protected const int Order = 30602;
        private static PearlPanel live;
        private float since;
        private bool holds;
        protected Transform Page;
        protected Canvas Canvas;

        public static bool IsOpen => live;

        public static T Now<T>() where T : PearlPanel => live as T;

        protected static T Open<T>() where T : PearlPanel
        {
            Shut();
            var panel = new GameObject(typeof(T).Name).AddComponent<T>();
            live = panel;
            panel.since = Time.unscaledTime;
            MenuPause.Hold();
            panel.holds = true;
            panel.Canvas = Overlay(panel.transform, "Page", Order);
            return panel;
        }

        public static void Shut()
        {
            if (!live) return;
            var panel = live;
            live = null;
            panel.Let();
            Destroy(panel.gameObject);
        }

        private void Let()
        {
            if (holds) MenuPause.Release();
            holds = false;
        }

        /// <summary>The window itself, with its title. Whatever was on it goes.</summary>
        protected void Window(string title, float wide, float high, Skin skin = Skin.Window)
        {
            if (Page) Destroy(Page.gameObject);
            Page = Node(Canvas.transform, "Card");
            Stretch((RectTransform)Page);
            Stretch(Box(Page, "Shade", Dim).rectTransform);
            var card = Frame(Page, "Window", skin);
            card.rectTransform.sizeDelta = new Vector2(wide, high);
            Page.SetAsLastSibling();
            Card = card.transform;
            At(Label(Card, "Title", title, TitleText, IsLight(skin) ? Ink : Cream, TextAnchor.MiddleCenter), 40f, 24f, wide - 80f, 50f);
        }

        protected Transform Card;

        protected Text Put(string words, float x, float y, float w, float h, int size, Color color, TextAnchor align = TextAnchor.MiddleLeft)
        {
            var text = Label(Card, "Text", words, size, color, align);
            At(text, x, y, w, h);
            return text;
        }

        protected Button Button(string words, float x, float y, float w, float h, Skin skin, Action does, int size = 24)
        {
            var button = Press(Card, words, words, skin, size);
            At(button, x, y, w, h);
            button.onClick.AddListener(() =>
            {
                SoundHost.Noise("tick", .6f);
                does();
            });
            return button;
        }

        /// <summary>A picture of the city in whole dots, standing in the middle of this place.</summary>
        protected static Image Picture(Transform on, Sprite sprite, float x, float y, float w, float h, int most = 4)
        {
            var image = Icon(on, "Picture", sprite);
            if (!sprite) return image;
            image.preserveAspect = false;
            int dots = Mathf.Max(1, Mathf.Min(most, Mathf.FloorToInt(Mathf.Min(w / sprite.rect.width, h / sprite.rect.height))));
            float sw = sprite.rect.width * dots, sh = sprite.rect.height * dots;
            At(image, x + Mathf.Round((w - sw) * .5f), y + Mathf.Round((h - sh) * .5f), sw, sh);
            return image;
        }

        protected virtual void Yes() { }
        protected virtual void No() => Shut();

        private void Update()
        {
            if (Time.unscaledTime - since < .15f || ErrorModalController.IsVisible) return;     // the press that opened it
            if (Input.GetKeyDown(KeyCode.Escape)) No();
            else if (ShortcutKeys.Down(KeyCode.E) || Input.GetKeyDown(KeyCode.Return)) Yes();
            else Step();
        }

        protected virtual void Step() { }

        private void OnDestroy()
        {
            Let();
            if (live == this) live = null;
        }
    }

    /// <summary>A question that yes and no can answer: the way down, the way up, a bowl of noodles.</summary>
    public sealed class PearlCard : PearlPanel
    {
        private Action yes;

        public static void Ask(string title, string quote, IReadOnlyList<(string What, string Value)> rows, string yesWord, string noWord, bool may, Action then, Sprite picture = null)
        {
            var card = Open<PearlCard>();
            card.yes = may ? then : null;
            float high = 262f + rows.Count * 46f + (picture ? 130f : 0f);
            card.Window(title, 720f, high);
            float y = 84f;
            if (picture)
            {
                Picture(card.Card, picture, 260f, y, 200f, 124f);
                y += 130f;
            }
            card.Put(quote, 40f, y, 640f, 44f, 26, InkGold, TextAnchor.MiddleCenter);
            y += 58f;
            foreach (var (what, value) in rows)
            {
                card.Put(what, 60f, y, 240f, 38f, 24, InkSoft);
                card.Put(value, 250f, y, 410f, 38f, 24, Ink, TextAnchor.MiddleRight);
                y += 46f;
            }
            var go = card.Button(yesWord, 60f, y + 14f, 290f, 64f, Skin.Green, card.Accept);
            go.interactable = may;
            card.Button(noWord, 370f, y + 14f, 290f, 64f, Skin.Wood, Shut);
        }

        private void Accept()
        {
            if (yes == null) return;
            var go = yes;
            Shut();
            go();
        }

        protected override void Yes() => Accept();

        public static void Take()
        {
            if (Now<PearlCard>() is { } card) card.Accept();
        }
    }

    /// <summary>What was found so far fits together, or not: two clues and one name.</summary>
    public sealed class PearlAsk : PearlPanel
    {
        private PearlQuestion question;
        private PearlLog log;
        private Action right;
        private readonly List<PearlClue> chosen = new();
        private string name;
        private string says;
        private int tries;

        public static void Ask(PearlQuestion question, PearlLog log, Action right)
        {
            var panel = Open<PearlAsk>();
            (panel.question, panel.log, panel.right) = (question, log, right);
            panel.says = PearlWords.ChooseClues;
            panel.Draw();
        }

        private void Draw()
        {
            Window(question.Words, 1180f, 720f);
            Put(says, 60f, 78f, 1060f, 40f, 24, says == PearlWords.ChooseClues ? InkSoft : InkGold, TextAnchor.MiddleCenter);
            var found = new List<PearlClue>();
            foreach (PearlClue clue in Enum.GetValues(typeof(PearlClue))) if (log.Has(clue)) found.Add(clue);
            float wide = Mathf.Min(330f, (1080f - 20f * (found.Count - 1)) / Mathf.Max(1, found.Count)), x = 590f - (wide * found.Count + 20f * (found.Count - 1)) * .5f;
            foreach (var clue in found)
            {
                var card = clue;
                var button = Press(Card, clue.ToString(), "", chosen.Contains(clue) ? Skin.Gold : Skin.Wood);
                At(button, x, 128f, wide, 226f);
                button.onClick.AddListener(() => Toggle(card));
                Picture(button.transform, PearlArt.Get(Art(clue)), 0f, 12f, wide, 92f);
                var text = Label(button.transform, "Name", PearlWords.ClueName(clue), 22, Cream, TextAnchor.UpperCenter);
                At(text, 12f, 110f, wide - 24f, 102f);
                PixelUiInk.Shade(text);
                x += wide + 20f;
            }
            x = 60f;
            foreach (string who in question.Names)
            {
                string person = who;
                var button = Press(Card, who, "", name == who ? Skin.Gold : Skin.Wood);
                At(button, x, 370f, 250f, 236f);
                button.onClick.AddListener(() => Name(person));
                Picture(button.transform, PearlTalk.Face(who, ""), 0f, 8f, 250f, 180f, 3);
                var text = Label(button.transform, "Name", PearlWords.Name(who), 24, Cream, TextAnchor.MiddleCenter);
                At(text, 8f, 188f, 234f, 36f);
                PixelUiInk.Shade(text);
                x += 270f;
            }
            Button(PearlWords.Answer, 330f, 622f, 520f, 66f, Skin.Green, Try).interactable = name != null && chosen.Count == 2;
        }

        public void Toggle(PearlClue clue)
        {
            if (!chosen.Remove(clue))
            {
                if (chosen.Count == 2) chosen.RemoveAt(0);
                chosen.Add(clue);
            }
            Draw();
        }

        public void Name(string who)
        {
            name = who;
            Draw();
        }

        /// <summary>A wrong answer costs nothing. After three of them there is a hint.</summary>
        public void Try()
        {
            if (name == null || chosen.Count != 2) return;
            if (question.Fits(name, chosen[0], chosen[1]))
            {
                var then = right;
                SoundHost.Piece("found");
                Shut();
                then?.Invoke();
                return;
            }
            log.misses++;
            says = ++tries >= 3 ? question.Hint : PearlWords.Wrong;
            SoundHost.Noise("tick", .8f, .6f);
            Draw();
        }

        protected override void Yes() => Try();

        // It has to be answered; the evening waits.
        protected override void No() { }

        public static string Art(PearlClue clue) => clue switch
        {
            PearlClue.Receipt => "i_receipt_crown", PearlClue.Page => "i_page", PearlClue.SalesBook => "i_salesbook", PearlClue.Painting => "i_painting", _ => "i_page",
        };
    }

    /// <summary>The last question of all. Both answers are good ones.</summary>
    public sealed class PearlChoose : PearlPanel
    {
        private Action<int> then;

        public static void Ask(Action<int> then)
        {
            var panel = Open<PearlChoose>();
            panel.then = then;
            panel.Window(PearlWords.ChooseTitle, 1160f, 640f);
            panel.Put(PearlWords.BothRight, 60f, 78f, 1040f, 40f, 24, InkSoft, TextAnchor.MiddleCenter);
            panel.Way(1, 50f, PearlWords.OpenGate, PearlWords.OpenGateLine, "h_gate_open");
            panel.Way(2, 600f, PearlWords.Lullaby, PearlWords.LullabyLine, "mer_lune_glad");
        }

        private void Way(int which, float x, string title, string line, string art)
        {
            var side = Frame(Card, title, Skin.Card);
            At(side, x, 134f, 510f, 462f);
            Picture(side.transform, PearlArt.Get(art), 20f, 14f, 470f, 240f, 4);
            At(Label(side.transform, "Line", line, 24, Ink, TextAnchor.UpperCenter), 26f, 266f, 458f, 100f);
            var button = Press(side.transform, title + "Button", title, Skin.Green, 26);
            At(button, 40f, 378f, 430f, 66f);
            button.onClick.AddListener(() => Take(which));
        }

        public void Take(int which)
        {
            var go = then;
            Shut();
            go?.Invoke(which);
        }

        protected override void No() { }
    }

    /// <summary>The board on the square: what the page took, what was bought back, and when the next tide comes.</summary>
    public sealed class PearlBoard : PearlPanel
    {
        public static void Read(PearlLog log, int day)
        {
            var panel = Open<PearlBoard>();
            panel.Window(PearlWords.Board, 860f, 560f);
            float y = 92f;
            panel.Put(PearlWords.Taken, 60f, y, 740f, 40f, HeadText, InkGold);
            y += 54f;
            bool any = false;
            foreach (PearlDebt what in Enum.GetValues(typeof(PearlDebt)))
            {
                if ((log.paid & 1 << (int)what) == 0) continue;
                any = true;
                bool missing = log.Missing(what);
                var row = Frame(panel.Card, what.ToString(), Skin.Card);
                At(row, 60f, y, 740f, 66f);
                At(Label(row.transform, "What", PearlWords.DebtName(what), 26, Ink), 24f, 8f, 400f, 48f);
                At(Label(row.transform, "State", !missing ? PearlWords.BoughtBack : what == PearlDebt.Name ? PearlWords.InkWet : PearlWords.StillMissing, 24, missing ? InkRed : InkGreen, TextAnchor.MiddleRight), 400f, 8f, 316f, 48f);
                y += 78f;
            }
            if (!any) panel.Put(PearlWords.Nothing, 60f, y, 740f, 44f, 26, InkSoft);
            if (log.Told) panel.Put(PearlWords.Burnt, 60f, 386f, 740f, 40f, 24, InkGreen);
            panel.Put(PearlWords.NextTide, 60f, 430f, 300f, 38f, 24, InkSoft);
            panel.Put(string.Format(PearlWords.NextLine, PearlRules.NextTide(log, day)), 400f, 430f, 400f, 38f, 24, Ink, TextAnchor.MiddleRight);
            panel.Button(PearlWords.Back, 280f, 478f, 300f, 60f, Skin.Wood, Shut);
        }

        protected override void Yes() => Shut();
    }
}
