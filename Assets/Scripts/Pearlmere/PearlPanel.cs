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

        /// <summary>The window itself: an open shell between corals, its title on the rim. Whatever was on it goes. The size grows to whole scallops.</summary>
        protected void Window(string title, float wide, float high)
        {
            if (Page) Destroy(Page.gameObject);
            Page = Node(Canvas.transform, "Card");
            Stretch((RectTransform)Page);
            Stretch(Box(Page, "Shade", Dim).rectTransform);
            (Wide, High) = (PearlSkin.Whole(wide), PearlSkin.Whole(high));
            var place = Node(Page, "Place");
            place.sizeDelta = new Vector2(Wide, High);
            place.anchoredPosition = new Vector2(0f, -54f);                     // what stands on the rim needs room as well
            PearlSkin.Piece(place, "crest", Wide * .5f - 336f, -150f);
            var card = PearlSkin.Frame(place, "Window", "window");
            Stretch(card.rectTransform);
            Page.SetAsLastSibling();
            Card = card.transform;
            PearlSkin.Piece(Card, "tuft_l", -34f, High - 122f);
            PearlSkin.Piece(Card, "tuft_r", Wide - 158f, High - 122f);
            var plate = PearlSkin.Frame(Card, "Plate", "plate");
            var name = Label(plate.transform, "Title", title, TitleText, PearlSkin.Cream, TextAnchor.MiddleCenter);
            PixelUiInk.Shade(name);
            float room = Mathf.Clamp(LanguageText.Wide(name) + 180f, 420f, Wide - 60f);
            At(plate, Mathf.Round((Wide - room) * .25f) * 2f, -40f, room, 76f);
            Stretch(name.rectTransform, 76f, 6f, 76f, 6f);
        }

        protected Transform Card;
        protected float Wide { get; private set; }
        protected float High { get; private set; }

        protected Text Put(string words, float x, float y, float w, float h, int size, Color color, TextAnchor align = TextAnchor.MiddleLeft)
        {
            var text = Label(Card, "Text", words, size, color, align);
            At(text, x, y, w, h);
            return text;
        }

        /// <summary>The band over a part of the window, with its heading. It is high enough for the letters of every language.</summary>
        protected void Band(string words, float x, float y, float w, string part)
        {
            At(PearlSkin.Frame(Card, "Head", part), x, y, w, 60f);
            PixelUiInk.Shade(Put(words, x + 58f, y + 6f, w - 116f, 42f, HeadText, PearlSkin.Cream, TextAnchor.MiddleCenter));
        }

        protected Button Button(string words, float x, float y, float w, float h, string part, Action does, bool may = true)
        {
            var button = PearlSkin.Press(Card, words, words, part, HeadText, may);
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
            card.Window(title, 736f, 252f + rows.Count * 54f + (picture ? 152f : 0f));
            float y = 56f, wide = card.Wide;
            if (picture)
            {
                At(PearlSkin.Frame(card.Card, "Alcove", "alcove"), wide * .5f - 130f, y, 260f, 144f);
                Picture(card.Card, picture, wide * .5f - 122f, y + 8f, 244f, 128f);
                y += 152f;
            }
            card.Put(quote, 60f, y, wide - 120f, 48f, HeadText, PearlSkin.Price, TextAnchor.MiddleCenter);
            y += 58f;
            foreach (var (what, value) in rows)
            {
                var row = PearlSkin.Frame(card.Card, what, "card");
                At(row, 60f, y, wide - 120f, 48f);
                At(Label(row.transform, "What", what, BodyText, PearlSkin.Soft), 20f, 4f, 230f, 38f);
                At(Label(row.transform, "Value", value, HeadText, PearlSkin.Ink, TextAnchor.MiddleRight), 210f, 4f, wide - 350f, 38f);
                y += 54f;
            }
            float foot = card.High - 118f;
            card.Button(yesWord, 72f, foot, 288f, 64f, "sea", card.Accept, may);
            card.Button(noWord, wide - 360f, foot, 288f, 64f, "shell", Shut);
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
            Window(question.Words, 1184f, 704f);
            Put(says, 60f, 48f, 1064f, 44f, HeadText, says == PearlWords.ChooseClues ? PearlSkin.Soft : PearlSkin.Price, TextAnchor.MiddleCenter);
            var found = new List<PearlClue>();
            foreach (PearlClue clue in Enum.GetValues(typeof(PearlClue))) if (log.Has(clue)) found.Add(clue);
            float wide = Mathf.Min(330f, (1064f - 20f * (found.Count - 1)) / Mathf.Max(1, found.Count)), x = 592f - (wide * found.Count + 20f * (found.Count - 1)) * .5f;
            foreach (var clue in found)
            {
                var card = clue;
                var button = PearlSkin.Press(Card, clue.ToString(), "", chosen.Contains(clue) ? "tile_on" : "tile");
                At(button, x, 100f, wide, 216f);
                button.onClick.AddListener(() => Toggle(card));
                Picture(button.transform, PearlArt.Get(Art(clue)), 0f, 12f, wide, 92f);
                At(Label(button.transform, "Name", PearlWords.ClueName(clue), BodyText, PearlSkin.Ink, TextAnchor.UpperCenter), 14f, 112f, wide - 28f, 92f);
                x += wide + 20f;
            }
            x = 62f;
            foreach (string who in question.Names)
            {
                string person = who;
                var button = PearlSkin.Press(Card, who, "", name == who ? "tile_on" : "tile");
                At(button, x, 330f, 250f, 246f);
                button.onClick.AddListener(() => Name(person));
                At(PearlSkin.Frame(button.transform, "Alcove", "alcove"), 14f, 14f, 222f, 184f);
                Picture(button.transform, PearlTalk.Face(who, ""), 14f, 18f, 222f, 176f, 3);
                At(Label(button.transform, "Name", PearlWords.Name(who), HeadText, PearlSkin.Ink, TextAnchor.MiddleCenter), 8f, 200f, 234f, 38f);
                x += 270f;
            }
            Button(PearlWords.Answer, 332f, 590f, 520f, 64f, "coral", Try, name != null && chosen.Count == 2);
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
            panel.Window(PearlWords.ChooseTitle, 1184f, 640f);
            panel.Put(PearlWords.BothRight, 60f, 48f, 1064f, 44f, HeadText, PearlSkin.Soft, TextAnchor.MiddleCenter);
            panel.Way(1, 62f, PearlWords.OpenGate, PearlWords.OpenGateLine, "h_gate");
            panel.Way(2, 602f, PearlWords.Lullaby, PearlWords.LullabyLine, "mer_lune_glad");
        }

        private void Way(int which, float x, string title, string line, string art)
        {
            var side = PearlSkin.Frame(Card, title, "card");
            At(side, x, 100f, 520f, 484f);
            At(PearlSkin.Frame(side.transform, "Alcove", "alcove"), 16f, 16f, 488f, 252f);
            Picture(side.transform, PearlArt.Get(art), 24f, 22f, 472f, 240f, 4);
            At(Label(side.transform, "Line", line, BodyText, PearlSkin.Ink, TextAnchor.MiddleCenter), 26f, 280f, 468f, 112f);
            var button = PearlSkin.Press(side.transform, title + "Button", title, "sea");
            At(button, 30f, 402f, 460f, 66f);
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
            panel.Window(PearlWords.Board, 864f, 576f);
            float y = 58f;
            panel.Band(PearlWords.Taken, 60f, y - 4f, 744f, "head_sea");
            y += 64f;
            bool any = false;
            foreach (PearlDebt what in Enum.GetValues(typeof(PearlDebt)))
            {
                if ((log.paid & 1 << (int)what) == 0) continue;
                any = true;
                bool missing = log.Missing(what);
                var row = PearlSkin.Frame(panel.Card, what.ToString(), "card");
                At(row, 60f, y, 744f, 66f);
                PearlSkin.Piece(row.transform, missing ? "free" : "full", 20f, 22f);
                At(Label(row.transform, "What", PearlWords.DebtName(what), HeadText, PearlSkin.Ink), 54f, 10f, 370f, 46f);
                At(Label(row.transform, "State", !missing ? PearlWords.BoughtBack : what == PearlDebt.Name ? PearlWords.InkWet : PearlWords.StillMissing, BodyText, missing ? PearlSkin.Red : PearlSkin.Green, TextAnchor.MiddleRight), 430f, 10f, 294f, 46f);
                y += 74f;
            }
            if (!any) panel.Put(PearlWords.Nothing, 60f, y, 744f, 66f, BodyText, PearlSkin.Soft, TextAnchor.MiddleCenter);
            if (log.Told) panel.Put(PearlWords.Burnt, 60f, 344f, 744f, 46f, BodyText, PearlSkin.Green, TextAnchor.MiddleCenter);
            var next = PearlSkin.Frame(panel.Card, "Next", "card");
            At(next, 60f, 394f, 744f, 56f);
            At(Label(next.transform, "What", PearlWords.NextTide, BodyText, PearlSkin.Soft), 24f, 6f, 300f, 42f);
            At(Label(next.transform, "Value", string.Format(PearlWords.NextLine, PearlRules.NextTide(log, day)), HeadText, PearlSkin.Ink, TextAnchor.MiddleRight), 330f, 6f, 390f, 42f);
            panel.Button(PearlWords.Back, 282f, 462f, 300f, 64f, "shell", Shut);
        }

        protected override void Yes() => Shut();
    }
}
