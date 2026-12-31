using FantasyMerchant.Pearlmere;
using FantasyMerchant.Sea;
using FantasyMerchant.Sounds;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.UI;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.Pawprint
{
    /// <summary>What to do next at the upper edge of the picture, the name of a place when one comes there, what is heard in words, and what was just found.</summary>
    public sealed class PawHud : MonoBehaviour
    {
        private const int Order = 30468;
        private static readonly Color Gold = new(1f, .80f, .42f);
        private Canvas canvas, over;
        private Image strip, card, art;
        private Text goal, count, place, heard, head, name, line, asks;
        private Image sign, filled;
        private float shown = 99f, sounds, found;
        private CanvasGroup fish, band;
        private string here;

        public string Goal => strip.gameObject.activeSelf ? goal.text : null;
        public string Place => here;
        public string Heard => sounds > 0f ? heard.text : null;
        public string Found => found > 0f ? name.text : null;

        public static PawHud Build(Transform parent)
        {
            var hud = new GameObject("PawHud").AddComponent<PawHud>();
            hud.transform.SetParent(parent, false);
            hud.Lay();
            return hud;
        }

        private void Lay()
        {
            canvas = Overlay(transform, "Goal", Order);
            strip = PawSkin.Frame(canvas.transform, "Strip", Skin.Night);
            strip.raycastTarget = false;
            Top(strip.rectTransform, -20f, 900f, 64f);
            At(Icon(strip.transform, "Paw", PawArt.Get("pp_pawlit")), 16f, 14f, 60f, 36f);
            goal = Label(strip.transform, "What", "", 26, Cream);
            At(goal, 86f, 10f, 720f, 44f);
            goal.horizontalOverflow = HorizontalWrapMode.Overflow;
            count = Label(strip.transform, "Count", "", 26, Gold, TextAnchor.MiddleRight);
            At(count, 786f, 10f, 92f, 44f);
            fish = PawSkin.Frame(canvas.transform, "Fish", Skin.Plaque).gameObject.AddComponent<CanvasGroup>();
            fish.blocksRaycasts = false;
            Top((RectTransform)fish.transform, -150f, 420f, 80f);
            place = Label(fish.transform, "Place", "", TitleText, Cream, TextAnchor.MiddleCenter);
            Stretch(place.rectTransform, 78f, 6f, 86f, 6f);
            PixelUiInk.Shade(place);
            PawBoards.Dress(gameObject);
            // What is heard is also written, and a find is held up for a moment; both also while the game waits.
            over = Overlay(transform, "Over", 30600);
            band = PawSkin.Frame(over.transform, "Band", "hud").gameObject.AddComponent<CanvasGroup>();
            band.blocksRaycasts = false;
            ((RectTransform)band.transform).anchoredPosition = new Vector2(0f, -286f);
            heard = Label(band.transform, "Sound", "", 30, Cream, TextAnchor.MiddleCenter);
            Stretch(heard.rectTransform);
            heard.horizontalOverflow = HorizontalWrapMode.Overflow;
            PixelUiInk.Shade(heard);
            sign = PawSkin.Frame(over.transform, "Prompt", Skin.Night);
            sign.raycastTarget = false;
            sign.rectTransform.anchorMin = sign.rectTransform.anchorMax = sign.rectTransform.pivot = new Vector2(.5f, 0f);
            sign.rectTransform.anchoredPosition = new Vector2(0f, 150f);
            sign.rectTransform.sizeDelta = new Vector2(520f, 66f);
            filled = Box(sign.transform, "Filled", new Color(1f, .80f, .42f, .35f));
            At(filled, 10f, 10f, 0f, 46f);
            asks = Label(sign.transform, "What", "", 26, Cream, TextAnchor.MiddleCenter);
            Stretch(asks.rectTransform, 10f, 6f, 10f, 6f);
            sign.gameObject.SetActive(false);
            card = PawSkin.Frame(over.transform, "Found", Skin.Night);
            card.raycastTarget = false;
            Top(card.rectTransform, -96f, 900f, 132f);
            art = Icon(card.transform, "Picture", null);
            art.preserveAspect = true;
            At(art, 22f, 14f, 150f, 102f);
            head = Label(card.transform, "New", "", 22, Gold);
            At(head, 192f, 12f, 680f, 32f);
            name = Label(card.transform, "Name", "", 28, Cream);
            At(name, 192f, 44f, 680f, 40f);
            line = Label(card.transform, "Line", "", 22, CreamSoft);
            At(line, 192f, 84f, 690f, 34f);
            card.gameObject.SetActive(false);
        }

        private static void Top(RectTransform rt, float y, float wide, float high)
        {
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, y);
            rt.sizeDelta = new Vector2(wide, high);
        }

        public void Tell(string what, int done = 0, int need = 0)
        {
            bool on = !string.IsNullOrEmpty(what);
            if (strip.gameObject.activeSelf != on) strip.gameObject.SetActive(on);
            if (on && goal.text != what) goal.text = what;
            string n = need > 1 ? done + "/" + need : "";
            if (count.text != n) count.text = n;
        }

        /// <summary>The name of the place one has come to; the same one is not told twice in a row.</summary>
        public void Arrive(string name)
        {
            if (here == name) return;
            here = name;
            place.text = name ?? "";
            ((RectTransform)fish.transform).sizeDelta = new Vector2(Mathf.Max(420f, Mathf.Round((LanguageText.Wide(place) + 190f) * .5f) * 2f), 80f);
            shown = string.IsNullOrEmpty(name) ? 99f : 0f;
        }

        /// <summary>What E does while the hero walks in a shadow or a dream; how far it has been held, from 0 to 1.</summary>
        public void Prompt(string what, float held = 0f)
        {
            bool on = !string.IsNullOrEmpty(what);
            if (sign.gameObject.activeSelf != on) sign.gameObject.SetActive(on);
            if (!on) return;
            string words = ShortcutKeys.Label("E") + "   " + GameLanguage.Say(what);
            if (asks.text != words) asks.text = words;
            filled.rectTransform.sizeDelta = new Vector2(500f * Mathf.Clamp01(held), 46f);
        }

        public string Asked => sign.gameObject.activeSelf ? asks.text : null;

        /// <summary>A sound, or a word that somebody said, in the middle of the picture.</summary>
        public void Sound(string words, float seconds = 2.4f)
        {
            (heard.text, sounds) = (words, seconds);
            ((RectTransform)band.transform).sizeDelta = new Vector2(Mathf.Round((LanguageText.Wide(heard) + 72f) * .5f) * 2f, 64f);
        }

        public void Hold(string title, string what, string said, Sprite picture, float seconds = 4.6f)
        {
            (head.text, name.text, line.text, art.sprite, art.enabled, found) = (title, what, said ?? "", picture, picture, seconds);
            card.gameObject.SetActive(true);
        }

        public void Clue(PawClue what)
        {
            Hold(PawWords.NewClue, PawWords.Clues[(int)what], PawWords.ClueLines[(int)what], PawArt.Get("pu_clue" + (int)what));
            SoundHost.Piece("found");
        }

        private void Update()
        {
            canvas.enabled = !PearlStage.IsOpen && !PearlTalk.IsOpen && !PearlPanel.IsOpen && (!MenuPause.GameStandsStill || PawHarbor.Wanders);
            float dt = Mathf.Min(Time.unscaledDeltaTime, .1f);
            shown += dt;
            sounds -= dt;
            band.alpha = Mathf.Clamp01(sounds * 2f);
            if (found > 0f && !PearlTalk.IsOpen && (found -= dt) <= 0f) card.gameObject.SetActive(false);
            fish.alpha = Mathf.Clamp01(Mathf.Min(shown * 2.5f, 3.4f - shown));
        }
    }
}
