using FantasyMerchant.Sea;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.UI;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.Pearlmere
{
    /// <summary>What to do next, at the upper edge of the picture, the name of a place when one comes there, and the light over whoever is looked for.</summary>
    public sealed class PearlHud : MonoBehaviour
    {
        private const int Order = 30468;
        private Canvas canvas, over;
        private Image strip, card, clueArt, under;
        private Text goal, count, place, sound, clue;
        private float heard, found;
        private SpriteRenderer mark;
        private readonly (Image Plate, Text What, Text State)[] lost = new (Image, Text, Text)[3];
        private (int What, int Tongue, float Scale) missing;
        private float shown = 99f;
        private string here;

        public string Goal => goal.text;
        public string Place => here;

        public static PearlHud Build(Transform parent)
        {
            var hud = new GameObject("PearlHud").AddComponent<PearlHud>();
            hud.transform.SetParent(parent, false);
            hud.Lay();
            return hud;
        }

        private void Lay()
        {
            canvas = Overlay(transform, "Goal", Order);
            strip = PearlSkin.Frame(canvas.transform, "Strip", "deep");
            strip.raycastTarget = false;
            var rt = strip.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -20f);
            rt.sizeDelta = new Vector2(900f, 64f);
            var pearl = Icon(strip.transform, "Pearl", PearlArt.Get("i_breathpearl"));
            At(pearl, 18f, 11f, 42f, 42f);
            goal = Label(strip.transform, "What", "", 26, Cream);
            At(goal, 76f, 10f, 730f, 44f);
            goal.horizontalOverflow = HorizontalWrapMode.Overflow;
            count = Label(strip.transform, "Count", "", 26, new Color(1f, .80f, .42f), TextAnchor.MiddleRight);
            At(count, 790f, 10f, 88f, 44f);
            under = Icon(canvas.transform, "Under", PearlLights.Band);
            under.preserveAspect = false;
            var below = under.rectTransform;
            below.anchorMin = below.anchorMax = below.pivot = new Vector2(.5f, 1f);
            below.anchoredPosition = new Vector2(0f, -160f);
            below.sizeDelta = new Vector2(1000f, 90f);
            place = Label(canvas.transform, "Place", "", 44, Cream, TextAnchor.MiddleCenter);
            var on = place.rectTransform;
            on.anchorMin = on.anchorMax = on.pivot = new Vector2(.5f, 1f);
            on.anchoredPosition = new Vector2(0f, -170f);
            on.sizeDelta = new Vector2(1400f, 70f);
            PixelUiInk.Shade(place);
            for (int i = 0; i < lost.Length; i++) lost[i] = Sign((PearlDebt)i);
            mark = PearlArt.Put(transform, "Mark", PearlArt.Get("i_breathpearl"), Vector2.zero, WorldMood.Order + 30);
            if (WorldGlow.Shining) mark.gameObject.AddComponent<PearlHalo>();
            // What is heard is also written, and a clue is held up for a moment; both also while the game waits.
            over = Overlay(transform, "Over", 30600);
            sound = Label(over.transform, "Sound", "", 34, Cream, TextAnchor.MiddleCenter);
            sound.rectTransform.sizeDelta = new Vector2(1500f, 60f);
            sound.rectTransform.anchoredPosition = new Vector2(0f, -250f);
            PixelUiInk.Shade(sound);
            card = PearlSkin.Frame(over.transform, "Clue", "deep");
            card.raycastTarget = false;
            var low = card.rectTransform;
            low.anchorMin = low.anchorMax = low.pivot = new Vector2(.5f, 1f);
            low.anchoredPosition = new Vector2(0f, -96f);
            low.sizeDelta = new Vector2(760f, 124f);
            clueArt = Icon(card.transform, "Picture", null);
            At(clueArt, 24f, 14f, 116f, 96f);
            clueArt.preserveAspect = true;
            At(Label(card.transform, "New", PearlWords.NewClue, 24, new Color(1f, .80f, .42f)), 160f, 18f, 560f, 36f);
            clue = Label(card.transform, "Name", "", 28, Cream);
            At(clue, 160f, 56f, 580f, 44f);
            card.gameObject.SetActive(false);
        }

        // What the page has taken and nobody has bought back yet, with a picture of it: a town without its blue tells nothing to somebody who sees no colours.
        private (Image, Text, Text) Sign(PearlDebt what)
        {
            var plate = PearlSkin.Frame(canvas.transform, "Lost" + (int)what, "deep");
            plate.raycastTarget = false;
            var rt = plate.rectTransform;
            rt.anchorMin = rt.anchorMax = new Vector2(.5f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            var art = PearlArt.Get("s_lost" + (int)what);
            var sign = Icon(plate.transform, "Sign", art);
            if (art) At(sign, 38f - art.rect.width, 35f - art.rect.height, art.rect.width * 2f, art.rect.height * 2f);
            var name = Label(plate.transform, "What", PearlWords.DebtName(what), BodyText, Cream);
            At(name, 72f, 9f, 300f, 28f);
            var state = Label(plate.transform, "State", PearlWords.StillMissing, SmallText, new Color(1f, .80f, .42f));
            At(state, 72f, 36f, 300f, 24f);
            plate.gameObject.SetActive(false);
            return (plate, name, state);
        }

        public bool Shows(PearlDebt what) => lost[(int)what].Plate.gameObject.activeSelf;

        /// <summary>One sign for each thing that is missing, side by side under the goal.</summary>
        public void Missing(PearlLog log)
        {
            int now = 0;
            for (int i = 0; i < lost.Length; i++) if (log.Missing((PearlDebt)i)) now |= 1 << i;
            // They are cut to the length of their words, and those change with the language and the size of the window.
            var state = (now, GameLanguage.Now, canvas.scaleFactor);
            if (state == missing) return;
            missing = state;
            const float Gap = 10f;
            float all = -Gap;
            float Wide(int i) => Mathf.Ceil((112f + Mathf.Max(LanguageText.Wide(lost[i].What), LanguageText.Wide(lost[i].State))) * .5f) * 2f;
            for (int i = 0; i < lost.Length; i++) if ((now & 1 << i) != 0) all += Wide(i) + Gap;
            float x = Mathf.Round(all * -.25f) * 2f;
            for (int i = 0; i < lost.Length; i++)
            {
                bool gone = (now & 1 << i) != 0;
                lost[i].Plate.gameObject.SetActive(gone);
                if (!gone) continue;
                lost[i].Plate.rectTransform.sizeDelta = new Vector2(Wide(i), 70f);
                lost[i].Plate.rectTransform.anchoredPosition = new Vector2(x, -90f);
                x += Wide(i) + Gap;
            }
        }

        /// <summary>A sound in words, in the middle of the picture.</summary>
        public void Sound(string words, float seconds) => (sound.text, heard) = (words, seconds);

        public void Found(PearlClue what)
        {
            clueArt.sprite = PearlArt.Get(PearlAsk.Art(what));
            clueArt.enabled = clueArt.sprite;
            clue.text = PearlWords.ClueName(what);
            card.gameObject.SetActive(true);
            found = 5f;
            Sounds.SoundHost.Piece("found");
        }

        public void Tell(string what, int done, int need)
        {
            strip.gameObject.SetActive(!string.IsNullOrEmpty(what));
            if (goal.text != what) goal.text = what;
            string n = need > 1 ? done + "/" + need : "";
            if (count.text != n) count.text = n;
        }

        /// <summary>The name of the place one has come to; the same one is not told twice in a row.</summary>
        public void Arrive(string name)
        {
            if (here == name) return;
            here = name;
            place.text = name ?? "";
            shown = 0f;
        }

        public void Point(Vector2? at)
        {
            mark.enabled = at.HasValue && !SeaNow.Telling;
            if (at is { } spot) mark.transform.position = spot + Vector2.up * (Mathf.Round(Mathf.Sin(PearlCity.Beat * 3f) * 4f) / 24f);
        }

        private void Update()
        {
            canvas.enabled = !PearlStage.IsOpen && !PearlTalk.IsOpen && !PearlPanel.IsOpen && !PearlSong.IsOpen && !MenuPause.GameStandsStill;
            float dt = Mathf.Min(Time.unscaledDeltaTime, .1f);
            shown += dt;
            heard -= dt;
            sound.color = new Color(Cream.r, Cream.g, Cream.b, Mathf.Clamp01(heard * 2f));
            if (found > 0f && (found -= dt) <= 0f) card.gameObject.SetActive(false);
            float there = Mathf.Clamp01(Mathf.Min(shown * 2.5f, 3.4f - shown));
            place.color = new Color(Cream.r, Cream.g, Cream.b, there);
            under.color = new Color(.03f, .09f, .18f, there * .8f);
        }
    }

    /// <summary>A soft light round a picture that comes and goes.</summary>
    public sealed class PearlHalo : MonoBehaviour
    {
        private SpriteRenderer own;

        private void Start()
        {
            own = GetComponent<SpriteRenderer>();
            WorldGlow.With(own, new[] { new WorldGlow.Lamp(Vector2.zero, 1.1f, 'w') });
        }
    }
}
