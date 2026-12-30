using System;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.UI;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.Sea
{
    /// <summary>The card one reads before climbing aboard, and the smaller one that asks the captain to sail home.</summary>
    [DefaultExecutionOrder(510)]    // after InteractionManager, so the press that closes it does not open it again
    public sealed class SeaBoardingPanel : MonoBehaviour
    {
        private const int Order = 30600;
        private static SeaBoardingPanel live;
        private Action yes;
        private float since;

        public static bool IsOpen => live;

        public static void AskFare(int waves, bool nightpaw, bool enough, Action aboard)
        {
            var panel = Open(nightpaw ? 560f : 508f, aboard);
            var card = panel.Card(SeaWords.Quote);
            float y = 190f;
            void Row(string what, string value, Color color)
            {
                At(Label(card, what, what, 24, InkSoft), 56f, y, 240f, 38f);
                At(Label(card, what + "Value", value, 24, color, TextAnchor.MiddleRight), 296f, y, 348f, 38f);
                y += 46f;
            }
            Row(SeaWords.Sea, string.Format(SeaWords.Waves, waves), Ink);
            Row(SeaWords.Wind, SeaWords.WindName(waves), Ink);
            Row(SeaWords.Fare, SeaWords.FareLine, enough ? Ink : InkRed);
            Row(SeaWords.Home, SeaWords.HomeLine, Ink);
            if (nightpaw)
            {
                At(Label(card, "Nightpaw", SeaWords.Nightpaw, SmallText + 2, InkRed, TextAnchor.MiddleCenter), 40f, y + 6f, 620f, 38f);
                y += 52f;
            }
            panel.Buttons(card, y + 22f, SeaWords.ClimbAboard, SeaWords.LetSleep);
        }

        public static void AskHome(Action home)
        {
            var panel = Open(330f, home);
            panel.Buttons(panel.Card(SeaWords.HomeAsk), 212f, SeaWords.SailHome, SeaWords.LetSleep);
        }

        /// <summary>Ink looks at the bag: three Seashells for his favour, or only a talk.</summary>
        public static void AskInk(int shells, Action give, Action talk)
        {
            const float Wide = 1000f, High = 470f;
            var panel = Open(High, give);
            panel.no = talk;
            panel.may = shells >= SeaFavour.Shells;
            var canvas = Overlay(panel.transform, "Card", Order);
            Stretch(Box(canvas.transform, "Shade", Dim).rectTransform);
            var card = Frame(canvas.transform, "Window", Skin.Window);
            card.rectTransform.sizeDelta = new Vector2(Wide, High);
            card.rectTransform.anchoredPosition = new Vector2(0f, 20f);
            var slot = Frame(card.transform, "Slot", Skin.Slot);
            At(slot, 46f, 44f, 344f, 290f);
            var ink = Icon(slot.transform, "Ink", SeaArt.Get(panel.may ? "ink_r_glad" : "ink_r_sad"));
            Stretch(ink.rectTransform, 14f, 14f, 14f, 14f);
            const float X = 424f, Room = Wide - X - 46f;
            At(Label(card.transform, "Title", SeaWords.Favour, TitleText, Ink), X, 40f, Room, 50f);
            At(Label(card.transform, "Quote", SeaWords.InkQuote, 26, InkGold), X, 94f, Room, 44f);
            float y = 160f;
            void Row(string what, string value, Color color)
            {
                At(Label(card.transform, what, what, 24, InkSoft), X, y, 130f, 38f);
                At(Label(card.transform, what + "Value", value, 24, color, TextAnchor.MiddleRight), X + 130f, y, Room - 130f, 38f);
                y += 54f;
            }
            Row(SeaWords.InkWants, string.Format(SeaWords.InkShells, SeaFavour.Shells, shells), panel.may ? Ink : InkRed);
            Row(SeaWords.InkLasts, SeaWords.InkLastsLine, Ink);
            Row(SeaWords.InkBrings, SeaWords.InkBringsLine, Ink);
            var go = Press(card.transform, "Yes", SeaWords.OfferShells, Skin.Green, 24);
            At(go, 150f, 362f, 340f, 64f);
            go.interactable = panel.may;
            go.onClick.AddListener(Accept);
            var only = Press(card.transform, "No", SeaWords.JustTalk, Skin.Wood, 24);
            At(only, 510f, 362f, 340f, 64f);
            only.onClick.AddListener(Refuse);
        }

        /// <summary>The other answer: where nothing hangs on it the card only closes.</summary>
        public static void Refuse()
        {
            if (!live) return;
            var other = live.no;
            Close();
            other?.Invoke();
        }

        private Action no;
        private bool may = true;

        public static void Close()
        {
            if (!live) return;
            var panel = live;
            live = null;
            MenuPause.Release();
            Destroy(panel.gameObject);
        }

        public static void Accept()
        {
            if (!live || !live.may) return;
            var go = live.yes;
            Close();
            go?.Invoke();
        }

        private float high;

        private static SeaBoardingPanel Open(float high, Action yes)
        {
            Close();
            live = new GameObject("SeaBoardingPanel").AddComponent<SeaBoardingPanel>();
            live.yes = yes;
            live.high = high;
            live.since = Time.unscaledTime;
            MenuPause.Hold();
            return live;
        }

        private Transform Card(string quote)
        {
            var canvas = Overlay(transform, "Card", Order);
            Stretch(Box(canvas.transform, "Shade", Dim).rectTransform);
            var card = Frame(canvas.transform, "Window", Skin.Window);
            var rt = card.rectTransform;
            rt.sizeDelta = new Vector2(700f, high);
            rt.anchoredPosition = new Vector2(0f, 20f);
            var title = Label(card.transform, "Title", SeaWords.Boat, TitleText, Ink, TextAnchor.MiddleCenter);
            At(title, 40f, 26f, 620f, 50f);
            At(Label(card.transform, "Captain", SeaWords.Wake, SmallText + 2, InkSoft, TextAnchor.MiddleCenter), 40f, 78f, 620f, 30f);
            At(Label(card.transform, "Quote", quote, 26, InkGold, TextAnchor.MiddleCenter), 40f, 118f, 620f, 44f);
            return card.transform;
        }

        private void Buttons(Transform card, float y, string first, string second)
        {
            var go = Press(card, "Yes", first, Skin.Green, 24);
            At(go, 56f, y, 284f, 64f);
            go.onClick.AddListener(Accept);
            var no = Press(card, "No", second, Skin.Wood, 24);
            At(no, 360f, y, 284f, 64f);
            no.onClick.AddListener(Refuse);
        }

        private void Update()
        {
            if (Time.unscaledTime - since < .15f || ErrorModalController.IsVisible) return; // the press that opened it
            if (Input.GetKeyDown(KeyCode.Escape)) Refuse();
            else if (ShortcutKeys.Down(KeyCode.E) || Input.GetKeyDown(KeyCode.Return)) Accept();
        }

        private void OnDestroy()
        {
            if (live != this) return;
            live = null;
            MenuPause.Release();
        }
    }
}
