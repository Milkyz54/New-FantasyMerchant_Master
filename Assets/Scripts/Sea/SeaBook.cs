using System.Collections.Generic;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.UI;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.Sea
{
    /// <summary>
    /// The Sea Book: all twenty-four on the left page, one of them large on the right. What was not met yet is only a shape, but the book says
    /// where to look for it. The lines of the receipt fish and the letters of the isopod stay here when the fish itself was sold.
    /// </summary>
    [DefaultExecutionOrder(510)]
    public sealed class SeaBook : MonoBehaviour
    {
        private const int Order = 30605, Columns = 4;
        private const float Cell = 128f, CellHigh = 98f;
        private static SeaBook live;
        private readonly List<PixelUiLook> frames = new();
        private Transform page;
        private float since;
        private int at;

        public static bool IsOpen => live;
        /// <summary>The page that lies open.</summary>
        public static int Page => live ? live.at : -1;

        public static void Open(int page = -1)
        {
            if (live) return;
            live = new GameObject("SeaBook").AddComponent<SeaBook>();
            live.since = Time.unscaledTime;
            MenuPause.Hold();
            live.Lay();
            var log = SeaSaveBridge.Now.Fish.Whole();
            if (page < 0) page = Mathf.Max(0, System.Array.FindLastIndex(log.caught, times => times > 0));
            live.Turn(page);
        }

        public static void Close()
        {
            if (!live) return;
            var book = live;
            live = null;
            MenuPause.Release();
            Destroy(book.gameObject);
            if (!SeaVoyage.Live) SeaArt.Forget();       // read on land: its pictures are of no use to the town
        }

        private void Lay()
        {
            var log = SeaSaveBridge.Now.Fish;
            var canvas = Overlay(transform, "Book", Order);
            Stretch(Box(canvas.transform, "Shade", Dim).rectTransform);
            var book = Frame(canvas.transform, "Window", Skin.Window);
            book.rectTransform.sizeDelta = new Vector2(1240f, 800f);
            At(Label(book.transform, "Title", SeaWords.Book, TitleText, Ink), 52f, 30f, 520f, 52f);
            At(Label(book.transform, "Count", string.Format(SeaWords.BookCount, log.Known, SeaFish.Kinds), 26, InkGold, TextAnchor.MiddleRight), 620f, 34f, 480f, 44f);
            var close = Press(book.transform, "Close", "X", Skin.Red, 26);
            At(close, 1128f, 28f, 62f, 58f);
            close.onClick.AddListener(Close);
            for (int i = 0; i < SeaFish.All.Length; i++)
            {
                var fish = SeaFish.All[i];
                var cell = Frame(book.transform, "Cell_" + fish.Id, Skin.Slot);
                At(cell, 48f + i % Columns * (Cell + 8f), 106f + i / Columns * (CellHigh + 8f), Cell, CellHigh);
                var picture = Icon(cell.transform, "Picture", SeaArt.Get("sea_" + fish.Art));
                Stretch(picture.rectTransform, 10f, 9f, 10f, 9f);
                if (!log.Has(fish)) picture.color = Unknown;
                int here = i;
                var button = cell.gameObject.AddComponent<Button>();
                Relax(button);
                button.onClick.AddListener(() => Turn(here));
                frames.Add(cell.GetComponent<PixelUiLook>());
            }
            // The day in the captain's log is always the same.
            var kept = SeaSaveBridge.Now;
            if (kept.trips > 0) At(Label(book.transform, "Log", SeaWords.Logbook[(kept.trips - 1) % SeaWords.Logbook.Length], SmallText, InkSoft), 52f, 750f, 1130f, 30f);
            var leaf = Frame(book.transform, "Page", Skin.Card);
            At(leaf, 612f, 106f, 580f, 640f);
            page = leaf.transform;
        }

        private static readonly Color Unknown = new(.16f, .13f, .22f, .92f);

        /// <summary>Lays another page open.</summary>
        public void Turn(int to)
        {
            at = Mathf.Clamp(to, 0, SeaFish.All.Length - 1);
            for (int i = 0; i < frames.Count; i++) frames[i].Skin = i == at ? Skin.SlotOn : Skin.Slot;
            for (int i = page.childCount - 1; i >= 0; i--) Destroy(page.GetChild(i).gameObject);
            var fish = SeaFish.All[at];
            var log = SeaSaveBridge.Now.Fish;
            bool met = log.Has(fish);
            var water = Frame(page, "Water", Skin.Night);
            At(water, 74f, 34f, 432f, 268f);
            var picture = Icon(water.transform, "Picture", SeaArt.Get("big_" + fish.Art));
            Stretch(picture.rectTransform, 24f, 6f, 24f, 6f);
            if (!met) picture.color = Color.Lerp(Unknown, Color.black, .4f);
            float y = 326f;
            void Row(string words, int size, Color ink, float high, TextAnchor side = TextAnchor.UpperCenter)
            {
                At(Label(page, "Row", words, size, ink, side), 30f, y, 520f, high);
                y += high;
            }
            bool slip = met && fish.Art == "receipt" && log.lines > 2;          // the longer the receipt, the less room for anything else
            Row(met ? fish.Name : SeaWords.NotMet, HeadText, Ink, 42f);
            Row(SeaWords.TierName(fish.Tier), 22, InkGold, 34f);
            if (met && !slip) Row(fish.About, 22, InkSoft, 56f);
            if (!slip) Row(fish.Where, 22, InkGreen, 36f);
            if (!met) return;
            Row(string.Format(SeaWords.Longest, log.best[at]) + "   " + string.Format(SeaWords.Times, log.caught[at]), 22, InkSoft, 34f);
            Row(string.Format(SeaWords.Pays, fish.Price), 22, InkGold, 38f);
            if (!slip && SeaMakings.Line(fish) is { } use) Row(use, 22, InkSoft, 36f);
            string more = fish.Art switch
            {
                "receipt" => string.Join("\n", Head(SeaWords.ReceiptLines, log.lines)),
                "isopod" when log.letters > 0 => SeaWords.Letters[Mathf.Min(log.letters, SeaWords.Letters.Length) - 1],
                "uncle" => SeaWords.Uncle[(log.caught[at] - 1) % SeaWords.Uncle.Length],
                _ => null,
            };
            if (more != null) Row(more, SmallText, Ink, 640f - y - 14f);
        }

        private static IEnumerable<string> Head(string[] lines, int n)
        {
            for (int i = 0; i < Mathf.Min(n, lines.Length); i++) yield return lines[i];
        }

        private void Update()
        {
            if (Time.unscaledTime - since < .15f || ErrorModalController.IsVisible) return;
            if (Input.GetKeyDown(KeyCode.Escape) || ShortcutKeys.Down(KeyCode.E)) Close();
            else if (SeaTalk.Stepped(KeyCode.D, "right")) Step(1);
            else if (SeaTalk.Stepped(KeyCode.A, "left")) Step(-1);
            else if (SeaTalk.Stepped(KeyCode.S, "down")) Step(Columns);
            else if (SeaTalk.Stepped(KeyCode.W, "up")) Step(-Columns);
        }

        private void Step(int by)
        {
            int to = at + by;
            if (to >= 0 && to < SeaFish.All.Length) Turn(to);
        }

        private void OnDestroy()
        {
            if (live != this) return;
            live = null;
            MenuPause.Release();
        }
    }
}
