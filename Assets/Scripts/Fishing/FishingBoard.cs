using FantasyMerchant.UI;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.Fishing
{
    /// <summary>
    /// What an angler has to know, on a small board at the lower edge of the screen (owner 2026-12-26: look over the fishing game). Before the cast it
    /// tells the kind of water and the bait, afterwards how it goes, with the float running along the bar. Whoever needs it says so in every frame.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class FishingBoard : MonoBehaviour
    {
        public const float Wide = 640f, High = 134f, BarLeft = 50f, BarWide = Wide - 2f * BarLeft;
        private const int UnderEveryWindow = -1;
        private const float BarTop = 54f, BarHigh = 36f, Inset = 6f;
        private static readonly Color Zone = new(.33f, .80f, .38f), ZoneLit = new(.62f, 1f, .56f), Gold = new(1f, .84f, .42f);
        private static readonly string[] Baits = { FishingBaitUseBridge.GoldBaitId, FishingBaitUseBridge.SilverBaitId, FishingBaitUseBridge.BasicBaitId };

        private static FishingBoard board;

        private Canvas canvas;
        private GameObject ready, play;
        private Image bait, green, marker, needle;
        private Text count, water, readiness, bonus, words, keys;
        private int told = -1;

        /// <summary>Shown at the moment.</summary>
        public static bool IsShown => board && board.canvas.enabled;

        /// <summary>Before the cast: which water this is and what lies ready on the hook.</summary>
        public static void Ready(FishRarity rarity) => Ready(rarity + " water", FishingUtilityWaterLegendaryHudBridge.FormatLakeHudLine());

        /// <summary>The same for water that has a name of its own and something to say about today.</summary>
        public static void Ready(string name, string tells)
        {
            FishingBoard at = Tell(false);
            string id = System.Array.Find(Baits, b => FishingBaitHeroBagBridge.CountBait(b) > 0);
            Write(at.water, name);
            Write(at.readiness, FishingBaitUseBridge.BuildPreCastHintMessage());
            Write(at.bonus, tells);
            Write(at.count, id == null ? "0" : FishingBaitHeroBagBridge.CountBait(id).ToString());
            at.bait.sprite = WorldArt.Get("i_" + (id ?? FishingBaitUseBridge.BasicBaitId));
            at.bait.enabled = at.bait.sprite;
            at.bait.color = id == null ? new Color(1f, 1f, 1f, .35f) : Color.white;
        }

        /// <summary>The line is out. The bar is empty until something bites; places on it run from 0 to 1.</summary>
        public static void Play(string message, bool bites, float at, float from, float width, bool hint)
        {
            FishingBoard here = Tell(true);
            Write(here.words, message);
            Write(here.keys, hint ? "Wait until the float is in the green, then press Space" : "Space  pull        Esc  stop");
            here.green.enabled = here.marker.enabled = here.needle.enabled = bites;
            if (!bites) return;
            float room = BarWide - 2f * Inset;
            PixelUi.At(here.green, Inset + from * room, Inset, width * room, BarHigh - 2f * Inset);
            here.green.color = at >= from && at <= from + width ? ZoneLit : Zone;
            here.needle.rectTransform.anchoredPosition = new Vector2(Inset + at * room, 0f);
            here.marker.rectTransform.anchoredPosition = new Vector2(Inset + at * room, 2f);
        }

        private static FishingBoard Tell(bool playing)
        {
            if (!board)
            {
                var host = new GameObject("__FishingBoard");
                DontDestroyOnLoad(host);
                board = host.AddComponent<FishingBoard>();
                board.Build();
            }
            board.told = Time.frameCount;
            board.canvas.enabled = true;
            board.ready.SetActive(!playing);
            board.play.SetActive(playing);
            return board;
        }

        private void LateUpdate()
        {
            if (canvas.enabled && Time.frameCount - told > 1) canvas.enabled = false;
        }

        private static void Write(Text text, string words)
        {
            if (text.text != words) text.text = words;
        }

        private void Build()
        {
            canvas = PixelUi.Overlay(transform, "FishingBoardCanvas", UnderEveryWindow);
            canvas.GetComponent<GraphicRaycaster>().enabled = false;
            Image sheet = PixelUi.Frame(canvas.transform, "Board", PixelUi.Skin.Plaque);
            sheet.raycastTarget = false;
            RectTransform rt = sheet.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(.5f, 0f);
            rt.anchoredPosition = new Vector2(0f, 22f);
            rt.sizeDelta = new Vector2(Wide, High);

            RectTransform before = Page(rt, "Ready"), during = Page(rt, "Play");
            (ready, play) = (before.gameObject, during.gameObject);

            Image slot = PixelUi.Frame(before, "Bait", PixelUi.Skin.Slot);
            slot.raycastTarget = false;
            PixelUi.At(slot, 26f, 27f, 80f, 80f);
            bait = PixelUi.Icon(slot.transform, "Picture", null);
            PixelUi.Stretch(bait.rectTransform, 12f, 10f, 12f, 14f);
            count = Line(slot.transform, "Count", 0f, 52f, 72f, PixelUi.BodyText, PixelUi.Cream, TextAnchor.MiddleRight);
            water = Line(before, "Water", 126f, 20f, Wide - 146f, PixelUi.HeadText, Gold, TextAnchor.MiddleLeft);
            readiness = Line(before, "Readiness", 126f, 58f, Wide - 146f, PixelUi.BodyText, PixelUi.Cream, TextAnchor.MiddleLeft);
            bonus = Line(before, "Bonus", 126f, 84f, Wide - 146f, PixelUi.BodyText, PixelUi.CreamSoft, TextAnchor.MiddleLeft);

            words = Line(during, "Words", 20f, 16f, Wide - 40f, PixelUi.BodyText, PixelUi.Cream, TextAnchor.MiddleCenter);
            Image groove = PixelUi.Frame(during, "Bar", PixelUi.Skin.Groove);
            groove.raycastTarget = false;
            PixelUi.At(groove, BarLeft, BarTop, BarWide, BarHigh);
            green = PixelUi.Frame(groove.transform, "Green", PixelUi.Skin.Fill);
            green.raycastTarget = false;
            needle = PixelUi.Box(groove.transform, "Needle", PixelUi.Cream);
            needle.gameObject.AddComponent<PixelUiKeep>();
            needle.raycastTarget = false;
            Upright(needle.rectTransform, new Vector2(4f, BarHigh), new Vector2(.5f, .5f));
            marker = PixelUi.Icon(groove.transform, "Float", WorldArt.Get("bob_air"));
            Upright(marker.rectTransform, new Vector2(30f, 48f), new Vector2(.5f, .5f));
            keys = Line(during, "Keys", 20f, 98f, Wide - 40f, PixelUi.BodyText, PixelUi.CreamSoft, TextAnchor.MiddleCenter);
        }

        private static RectTransform Page(RectTransform on, string name)
        {
            RectTransform page = PixelUi.Node(on, name);
            PixelUi.Stretch(page);
            return page;
        }

        // Moves along the bar with its middle.
        private static void Upright(RectTransform rt, Vector2 size, Vector2 middle)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0f, .5f);
            rt.pivot = middle;
            rt.sizeDelta = size;
        }

        private static Text Line(Transform on, string name, float x, float y, float wide, int size, Color colour, TextAnchor align)
        {
            Text text = PixelUi.Label(on, name, string.Empty, size, colour, align);
            PixelUi.At(text, x, y, wide, size + 6f);
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            PixelUiInk.Shade(text);
            return text;
        }
    }
}
