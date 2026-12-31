using System;
using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.Sea;
using FantasyMerchant.Sounds;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.UI;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.Pawprint
{
    /// <summary>A window of the harbor: a biscuit with icing that has ears and a tail, and its name on a fish. One at a time, and the game waits behind it.</summary>
    public abstract class PawPanel : PearlPanel
    {
        protected Transform Sheet;
        protected float Broad { get; private set; }
        protected float Tall { get; private set; }

        protected void Paper(string title, float wide, float high)
        {
            if (Page) Destroy(Page.gameObject);
            Page = Node(Canvas.transform, "Card");
            Stretch((RectTransform)Page);
            Stretch(Box(Page, "Shade", Dim).rectTransform);
            (Broad, Tall) = (wide, high);
            var card = Frame(Page, "Window", Skin.Window);
            card.rectTransform.sizeDelta = new Vector2(wide, high);
            Sheet = card.transform;
            PawSkin.Trim(Sheet, wide, high);
            var plate = Frame(Sheet, "Plate", Skin.Plaque);
            var name = Label(plate.transform, "Title", title, TitleText, Cream, TextAnchor.MiddleCenter);
            // A long name in another language gets smaller letters rather than two rows.
            while (name.fontSize > 22 && LanguageText.Wide(name) + 190f > wide - 260f) name.fontSize -= 2;
            float room = Mathf.Clamp(LanguageText.Wide(name) + 190f, 420f, wide - 260f);
            At(plate, Mathf.Round((wide - room) * .25f) * 2f, -40f, room, 80f);
            Stretch(name.rectTransform, 78f, 6f, 86f, 6f);
            PixelUiInk.Shade(name);
        }

        protected Text Write(string words, float x, float y, float w, float h, int size, Color color, TextAnchor align = TextAnchor.MiddleLeft)
        {
            var text = Label(Sheet, "Text", words, size, color, align);
            At(text, x, y, w, h);
            return text;
        }

        protected Button Knob(string words, float x, float y, float w, float h, Skin skin, Action does, bool may = true, int size = HeadText)
        {
            var button = Press(Sheet, words.Length > 0 ? words : "Slot", words, may ? skin : Skin.Grey, size);
            button.interactable = may;
            At(button, x, y, w, h);
            button.onClick.AddListener(() =>
            {
                SoundHost.Noise("tick", .6f);
                does();
            });
            return button;
        }

        // The harbor's own frames and buttons, under the names that every window of the game uses.
        protected static Image Frame(Transform parent, string name, Skin skin) => PawSkin.Frame(parent, name, skin);
        protected static Button Press(Transform parent, string name, string words, Skin skin, int size = BodyText) => PawSkin.Press(parent, name, words, skin, size);

        protected static Image Show(Transform on, Sprite sprite, float x, float y, float w, float h, int most = 4) => Picture(on, sprite, x, y, w, h, most);
    }

    /// <summary>A question with a few lines to it: the fare, the way home, the dream.</summary>
    public sealed class PawBoard : PawPanel
    {
        private Action yes, closed;

        public static void Ask(string title, string quote, IReadOnlyList<(string What, string Value)> rows, string yesWord, string noWord, bool may, Action then, Sprite picture = null, Action after = null)
        {
            var board = Open<PawBoard>();
            (board.yes, board.closed) = (may ? then : null, after);
            int count = rows?.Count ?? 0;
            board.Paper(title, 760f, 268f + count * 56f + (picture ? 176f : 0f));
            float y = 62f;
            if (picture)
            {
                At(Frame(board.Sheet, "Pane", Skin.Slot), 290f, y, 180f, 168f);
                Show(board.Sheet, picture, 298f, y + 8f, 164f, 152f, 3);
                y += 176f;
            }
            var said = board.Write(quote, 50f, y, 660f, 56f, 26, InkSoft, TextAnchor.MiddleCenter);
            said.horizontalOverflow = HorizontalWrapMode.Wrap;
            y += 64f;
            for (int i = 0; i < count; i++)
            {
                At(Frame(board.Sheet, "Row", Skin.Card), 60f, y, 640f, 50f);
                board.Write(rows[i].What, 82f, y + 4f, 290f, 42f, 24, InkSoft);
                board.Write(rows[i].Value, 330f, y + 4f, 348f, 42f, 26, Ink, TextAnchor.MiddleRight);
                y += 56f;
            }
            board.Knob(yesWord, 60f, board.Tall - 104f, 310f, 68f, Skin.Green, board.Accept, may);
            board.Knob(noWord, 390f, board.Tall - 104f, 310f, 68f, Skin.Wood, board.No);
        }

        private void Accept()
        {
            if (yes == null) return;
            var (go, after) = (yes, closed);
            Shut();
            go();
            after?.Invoke();
        }

        protected override void Yes() => Accept();

        protected override void No()
        {
            var after = closed;
            Shut();
            after?.Invoke();
        }

        public static void Take(bool yes)
        {
            if (Now<PawBoard>() is not { } board) return;
            if (yes) board.Accept();
            else board.No();
        }
    }

    /// <summary>What is done with the stamp: four answers of one size, each with what comes of it, and asked once more before it counts.</summary>
    public sealed class PawChoice : PawPanel
    {
        private static readonly (string What, string Comes)[] Answers = { (PawWords.BreakIt, PawWords.BreakLine), (PawWords.LetThem, PawWords.LetLine), (PawWords.KeepIt, PawWords.KeepLine), (PawWords.NotTonight, PawWords.NotLine) };
        private Action<int> then;
        private int asked = -1;

        public static void Ask(Action<int> then)
        {
            var panel = Open<PawChoice>();
            panel.then = then;
            panel.Draw();
        }

        private void Draw()
        {
            Paper(PawWords.ChooseTitle, 1240f, 720f);
            for (int i = 0; i < Answers.Length; i++)
            {
                int which = i;
                if (asked >= 0 && asked != i) continue;
                float x = asked >= 0 ? 330f : 40f + i % 2 * 590f, y = asked >= 0 ? 130f : 76f + i / 2 * 300f;
                var card = Press(Sheet, Answers[i].What, "", Skin.CardOn);
                At(card, x, y, 570f, 280f);
                card.interactable = asked < 0;
                card.onClick.AddListener(() => Pick(which));
                At(Label(card.transform, "What", Answers[i].What, 34, Ink, TextAnchor.MiddleCenter), 20f, 26f, 530f, 52f);
                var comes = Label(card.transform, "Comes", Answers[i].Comes, 25, InkSoft, TextAnchor.UpperCenter);
                comes.horizontalOverflow = HorizontalWrapMode.Wrap;
                At(comes, 34f, 96f, 502f, 160f);
            }
            if (asked < 0) return;
            Write(PawWords.Sure, 40f, 450f, 1160f, 50f, 30, Ink, TextAnchor.MiddleCenter);
            Knob(PawWords.Yes, 300f, 560f, 310f, 72f, Skin.Green, Accept);
            Knob(PawWords.StillThinking, 630f, 560f, 310f, 72f, Skin.Wood, No);
        }

        public void Pick(int which)
        {
            SoundHost.Noise("tick", .6f);
            asked = which;
            Draw();
        }

        public void Accept()
        {
            if (asked < 0) return;
            var (go, which) = (then, asked);
            Shut();
            go(which);
        }

        protected override void Yes() => Accept();

        protected override void No()
        {
            if (asked < 0) return;                    // it has to be answered, and "not tonight" is an answer
            asked = -1;
            Draw();
        }
    }

    /// <summary>After a talk: something for them, their counter, a nap, or goodbye.</summary>
    public sealed class PawVisit : PawPanel
    {
        private string who;
        private bool gives;

        private static PawLog Log => PawHarbor.Log;
        private static PawAir Air => PawHarbor.Live.Air;

        public static bool Trades(string who) => who == PawPeople.Purl || who == PawPeople.Kettle && PawRules.KitchenOpen(Air) || who == PawPeople.Biscuit && PawRules.ExchangeOpen(Air);

        /// <summary>The dream that somebody has, or -1.</summary>
        public static int NapOf(string who) => who switch { PawPeople.Kettle => 0, PawPeople.Oar => 1, PawPeople.Purl => 2, PawPeople.Biscuit => 3, PawPeople.Sal or PawPeople.Pepper => 4, PawPeople.Smudge => 5, _ => -1 };

        public static bool Naps(string who) => NapOf(who) is >= 0 and var nap && Log.chapter >= (nap == 5 ? 4 : 2) && PawRules.NapsOpen(Air);

        public static bool Has(string who) => Trades(who) || Naps(who) || Log.MayGive(PawPeople.Of(who)) && who != PawPeople.Thimble && Presents().Any();

        /// <summary>What is in the bag that a cat would look at.</summary>
        public static IEnumerable<string> Presents() => PawPeople.Plain.Prepend(PawShop.Snack).Where(id => PawShop.Count(id) > 0);

        public static void Ask(string who)
        {
            var panel = Open<PawVisit>();
            panel.who = who;
            panel.Draw();
        }

        private void Draw()
        {
            if (gives) { Bag(); return; }
            var rows = new List<(string, Skin, Action, bool)>();
            var cat = PawPeople.Of(who);
            if (cat != PawCat.Thimble) rows.Add((PawWords.Give, Skin.Wood, () => { gives = true; Draw(); }, Log.MayGive(cat) && Presents().Any()));
            if (Trades(who)) rows.Add((PawWords.Trade, Skin.Wood, () => PawShop.Show(who), true));
            if (Naps(who))
            {
                bool had = (Log.naps & 1 << NapOf(who)) != 0;
                rows.Add((had ? PawWords.NapAgain : string.Format(PawWords.Nap, PawRules.NapPrice), Skin.Plum, () => PawNaps.Begin(NapOf(who)), had || Log.tokens >= PawRules.NapPrice));
            }
            Paper(PawPeople.Called(who), 660f, 214f + rows.Count * 80f + 104f);
            At(Frame(Sheet, "Pane", Skin.Slot), 40f, 58f, 128f, 128f);
            Show(Sheet, PawPeople.Face(who, ""), 46f, 64f, 116f, 116f, 2);
            Write(PawWords.Knots, 196f, 64f, 200f, 40f, 24, InkSoft);
            for (int i = 0; i < PawRules.GiftKnot; i++) At(Icon(Sheet, "Knot", PawArt.Get(i < Log.Knots(cat) ? "pp_heart" : "pp_heartless")), 196f + i * 58f, 108f, 48f, 48f);
            Write(string.Format(PawWords.Bag, Log.tokens), 400f, 64f, 220f, 40f, 22, InkSoft, TextAnchor.MiddleRight);
            float y = 206f;
            foreach (var (words, skin, does, may) in rows)
            {
                Knob(words, 90f, y, 480f, 68f, skin, does, may);
                y += 80f;
            }
            Knob(PawWords.Bye, 90f, y, 480f, 60f, Skin.Red, Shut);
        }

        private void Bag()
        {
            var list = Presents().ToList();
            int rows = Mathf.Max(1, (list.Count + 2) / 3);
            Paper(PawWords.GiveTitle, 1000f, 200f + rows * 122f);
            for (int i = 0; i < list.Count; i++)
            {
                string id = list[i];
                var slot = Press(Sheet, id, "", Skin.Card);
                At(slot, 40f + i % 3 * 310f, 62f + i / 3 * 122f, 300f, 112f);
                slot.onClick.AddListener(() => Give(id));
                Show(slot.transform, PawShop.Picture(id), 10f, 10f, 92f, 92f, 3);
                var name = Label(slot.transform, "Name", PawShop.NameOf(id), 22, Ink);
                name.horizontalOverflow = HorizontalWrapMode.Wrap;
                At(name, 108f, 12f, 184f, 56f);
                At(Label(slot.transform, "Count", "x" + PawShop.Count(id), 22, InkSoft), 108f, 70f, 184f, 32f);
            }
            Knob(PawWords.Back, 350f, Tall - 96f, 300f, 62f, Skin.Red, () => { gives = false; Draw(); });
        }

        public void Give(string id)
        {
            var cat = PawPeople.Of(who);
            if (!Log.MayGive(cat) || !PawShop.TakeFromBag(id)) return;
            int points = PawPeople.Points(cat, id), before = Log.Knots(cat);
            Log.Gift(cat, points);
            string friend = who;
            Shut();
            var town = PawHarbor.Live;
            town.Body(friend)?.Feel(points > 0 ? "glad" : "calm", 2.4f);
            if (points > 0 && town.Who(friend) is { } one) town.Heart(one.At + Vector2.up * 2f);
            town.Hud.Sound(PawWords.Told(points >= 4 ? "gift_like" : points > 0 ? "gift_plain" : "gift_no"), 3f);
            town.Tale.Run(town.Tale.Braid(cat, before));
        }

        protected override void No()
        {
            if (!gives) { Shut(); return; }
            gives = false;
            Draw();
        }
    }
}
