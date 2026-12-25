using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.Economy;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// The recipe book: an open tome with the recipes of a chapter on the left leaf and one recipe on the right, with what it takes, what the
    /// hero has of it and where the rest is found. Opened by the book under the map, with B, or from the Esc menu. It only tells; things are
    /// made at the bench. The game stands still while it is open.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class RecipeBook : MonoBehaviour
    {
        public const string CanvasName = "RecipeBookCanvas";
        private const int Order = short.MaxValue - 8;
        private const float Wide = 1440f, High = 820f, Leaf = 690f, LeafTop = 26f, LeafHigh = 768f, RowHigh = 56f, HeadHigh = 46f, PartHigh = 76f;
        private static readonly (RecipeBookRules.Chapter chapter, string title)[] Chapters =
        {
            (RecipeBookRules.Chapter.Food, "Food"), (RecipeBookRules.Chapter.Gear, "Weapons & Gear"), (RecipeBookRules.Chapter.Farm, "Tools & Farm"),
        };

        private static RecipeBook book;

        private readonly Dictionary<RecipeBookRules.Page, PixelUiLook> rows = new();
        private readonly List<PixelUiLook> tabs = new();
        private Canvas canvas;
        private RectTransform list, right;
        private ScrollRect scroll;
        private Text count;
        private RecipeBookRules.Chapter chapter;
        private readonly RecipeBookRules.Page[] at = new RecipeBookRules.Page[3];
        private int way;

        public static bool IsOpen => book && book.canvas.gameObject.activeSelf;
        public static RecipeBookRules.Page Shown => IsOpen ? book.at[(int)book.chapter] : null;

        public static void Toggle()
        {
            if (IsOpen) Close();
            else Open();
        }

        public static void Open()
        {
            if (IsOpen) return;
            if (!book)
            {
                var host = new GameObject(nameof(RecipeBook));
                DontDestroyOnLoad(host);
                book = host.AddComponent<RecipeBook>();
                book.Build();
            }
            MenuPause.Hold();
            book.canvas.gameObject.SetActive(true);
            book.Turn(book.chapter);
        }

        public static void Close()
        {
            if (!IsOpen) return;
            book.canvas.gameObject.SetActive(false);
            MenuPause.Release();
        }

        /// <summary>Opens the book where this thing is described.</summary>
        public static void ShowItem(string itemId)
        {
            RecipeBookRules.Page page = RecipeBookRules.Find(itemId);
            if (page == null) return;
            Open();
            book.at[(int)page.Chapter] = page;
            book.Turn(page.Chapter);
        }

        private void OnDestroy()
        {
            if (canvas && canvas.gameObject.activeSelf) MenuPause.Release();
        }

        private void Build()
        {
            canvas = PixelUi.Overlay(transform, CanvasName, Order);
            canvas.gameObject.SetActive(false);
            Image dim = PixelUi.Box(canvas.transform, "Dim", PixelUi.Dim);
            PixelUi.Stretch(dim.rectTransform);

            Image cover = PixelUi.Frame(canvas.transform, "Tome", PixelUi.Skin.Tome);
            RectTransform tome = cover.rectTransform;
            tome.anchorMin = tome.anchorMax = tome.pivot = new Vector2(.5f, .5f);
            tome.anchoredPosition = new Vector2(0f, -22f);
            tome.sizeDelta = new Vector2(Wide, High);

            for (int i = 0; i < Chapters.Length; i++)
            {
                RecipeBookRules.Chapter to = Chapters[i].chapter;
                Button tab = PixelUi.Press(tome, "Tab_" + to, Chapters[i].title, PixelUi.Skin.Wood);
                PixelUi.At(tab, 40f + i * 226f, -68f, 218f, 56f);
                tab.onClick.AddListener(() => Turn(to));
                tabs.Add(tab.GetComponent<PixelUiLook>());
            }
            Button close = PixelUi.Press(tome, "Close", "X", PixelUi.Skin.Red);
            PixelUi.At(close, Wide - 74f, -68f, 56f, 56f);
            close.onClick.AddListener(Close);

            RectTransform left = Page(tome, "LeftLeaf", 28f, -1);
            right = Page(tome, "RightLeaf", Wide - 28f - Leaf, 1);
            Image fold = PixelUi.Icon(tome, "Fold", PixelUi.Picture("fold"));
            fold.preserveAspect = false;
            PixelUi.At(fold, Wide * .5f - 40f, LeafTop, 80f, LeafHigh);

            Text title = PixelUi.Label(left, "Title", "Recipe Book", PixelUi.TitleText, PixelUi.Ink, TextAnchor.MiddleLeft);
            PixelUi.At(title, 34f, 22f, 400f, 48f);
            count = PixelUi.Label(left, "Count", string.Empty, PixelUi.SmallText, PixelUi.InkSoft, TextAnchor.MiddleRight);
            PixelUi.At(count, 330f, 22f, Leaf - 330f - 60f, 48f);
            Line(left, 78f, Leaf - 84f);
            scroll = List(left, 34f, 90f, Leaf - 84f, LeafHigh - 116f);
            list = scroll.content;
        }

        // A leaf lies on a few more leaves, which look out at its outer edge.
        private static RectTransform Page(Transform tome, string name, float x, int side)
        {
            for (int i = 2; i > 0; i--)
                PixelUi.At(PixelUi.Frame(tome, name + "Under" + i, PixelUi.Skin.Leaf), x + side * i * 5f, LeafTop + i * 3f, Leaf, LeafHigh);
            return PixelUi.At(PixelUi.Frame(tome, name, PixelUi.Skin.Leaf), x, LeafTop, Leaf, LeafHigh);
        }

        private static void Line(RectTransform on, float y, float width, float x = 34f) => PixelUi.At(PixelUi.Frame(on, "Line", PixelUi.Skin.Line), x, y, width, 6f);

        private static ScrollRect List(RectTransform on, float x, float y, float w, float h)
        {
            Image view = PixelUi.Box(on, "List", Color.clear);                               // clear, but the wheel finds it
            PixelUi.At(view, x, y, w, h);
            view.gameObject.AddComponent<RectMask2D>();
            RectTransform content = PixelUi.Node(view.transform, "Content");
            content.anchorMin = new Vector2(0f, 1f);
            content.anchorMax = Vector2.one;
            content.pivot = new Vector2(.5f, 1f);
            content.sizeDelta = Vector2.zero;
            var pull = view.gameObject.AddComponent<ScrollRect>();
            pull.content = content;
            pull.viewport = view.rectTransform;
            pull.horizontal = false;
            pull.movementType = ScrollRect.MovementType.Clamped;
            pull.scrollSensitivity = 36f;

            Image groove = PixelUi.Frame(on, "Scrollbar", PixelUi.Skin.Groove);
            PixelUi.At(groove, x + w + 6f, y, 16f, h);
            var bar = groove.gameObject.AddComponent<Scrollbar>();
            Image knob = PixelUi.Frame(groove.transform, "Handle", PixelUi.Skin.Knob);
            PixelUi.Stretch(knob.rectTransform);
            bar.handleRect = knob.rectTransform;
            bar.targetGraphic = knob;
            bar.direction = Scrollbar.Direction.BottomToTop;
            pull.verticalScrollbar = bar;
            return pull;
        }

        // ---- the left leaf ---------------------------------------------------------------------------------------------------------------

        private void Turn(RecipeBookRules.Chapter to)
        {
            chapter = to;
            for (int i = 0; i < tabs.Count; i++) tabs[i].Skin = Chapters[i].chapter == to ? PixelUi.Skin.Gold : PixelUi.Skin.Wood;
            List<RecipeBookRules.Page> pages = RecipeBookRules.Pages(to, HeroNow());
            Clear(list);
            rows.Clear();
            float y = 0f;
            string section = null;
            int ready = 0;
            foreach (RecipeBookRules.Page page in pages)
            {
                if (page.Section != section)
                {
                    section = page.Section;
                    Text head = PixelUi.Label(list, "Section", section, PixelUi.BodyText, PixelUi.InkGold, TextAnchor.LowerLeft);
                    PixelUi.At(head, 6f, y, 560f, HeadHigh - 10f);
                    y += HeadHigh;
                }
                if (Row(page, y)) ready++;
                y += RowHigh + 4f;
            }
            list.sizeDelta = new Vector2(0f, y);
            count.text = $"{ready} of {pages.Count} ready to make";
            RecipeBookRules.Page open = at[(int)to];
            if (open == null || !rows.ContainsKey(open)) open = pages.FirstOrDefault();
            Canvas.ForceUpdateCanvases();
            Read(open);
            See(open);
        }

        private bool Row(RecipeBookRules.Page page, float y)
        {
            Button row = PixelUi.Press(list, "Row_" + page.ItemId, string.Empty, PixelUi.Skin.Card);
            PixelUi.At(row, 0f, y, Leaf - 92f, RowHigh);
            row.onClick.AddListener(() => Read(page));
            rows[page] = row.GetComponent<PixelUiLook>();
            PixelUi.At(PixelUi.Icon(row.transform, "Icon", ShopPlaceholderSprites.GetOrCreate(page.ItemId)), 12f, 6f, 42f, 42f);
            PixelUi.At(PixelUi.Label(row.transform, "Name", page.Name, PixelUi.BodyText, PixelUi.Ink), 68f, 0f, 460f, RowHigh - 4f);
            if (!RecipeBookRules.CanMake(page)) return false;
            PixelUi.At(PixelUi.Icon(row.transform, "Ready", PixelUi.Picture("tick")), Leaf - 92f - 46f, 10f, 32f, 32f);
            return true;
        }

        // Brings the open recipe into the list's window when the book was turned to it from elsewhere.
        private void See(RecipeBookRules.Page page)
        {
            float over = list.rect.height - scroll.viewport.rect.height;
            if (page == null || over <= 0f || !rows.TryGetValue(page, out PixelUiLook row)) { scroll.verticalNormalizedPosition = 1f; return; }
            float top = -((RectTransform)row.transform).anchoredPosition.y;
            scroll.verticalNormalizedPosition = 1f - Mathf.Clamp01((top - 180f) / over);
        }

        // ---- the right leaf --------------------------------------------------------------------------------------------------------------

        private void Read(RecipeBookRules.Page page, int which = 0)
        {
            Clear(right);
            if (page == null) return;
            at[(int)chapter] = page;
            foreach (KeyValuePair<RecipeBookRules.Page, PixelUiLook> row in rows) row.Value.Skin = row.Key == page ? PixelUi.Skin.CardOn : PixelUi.Skin.Card;
            way = Mathf.Clamp(which, 0, page.Ways.Count - 1);
            RecipeBookRules.Way now = page.Ways[way];
            const float X = 54f, W = Leaf - X - 34f;

            PixelUi.At(PixelUi.Frame(right, "Slot", PixelUi.Skin.Slot), X, 28f, 108f, 108f);
            PixelUi.At(PixelUi.Icon(right, "Picture", ShopPlaceholderSprites.GetOrCreate(page.ItemId)), X + 14f, 42f, 80f, 80f);
            Text name = PixelUi.Label(right, "Name", page.Amount > 1 ? $"{page.Name} x{page.Amount}" : page.Name, PixelUi.HeadText, PixelUi.Ink, TextAnchor.UpperLeft);
            PixelUi.At(name, X + 128f, 30f, W - 128f, 34f);
            Text effect = PixelUi.Label(right, "Effect", page.Effect, PixelUi.BodyText, PixelUi.InkGreen, TextAnchor.UpperLeft);
            PixelUi.At(effect, X + 128f, 70f, W - 128f, 72f);

            float y = 152f;
            Text needs = PixelUi.Label(right, "Needs", "Ingredients", PixelUi.BodyText, PixelUi.InkGold);
            PixelUi.At(needs, X, y, 240f, 40f);
            if (page.Ways.Count > 1)
            {
                Button other = PixelUi.Press(right, "OtherWay", $"Way {way + 1} of {page.Ways.Count}", PixelUi.Skin.Wood);
                PixelUi.At(other, X + W - 190f, y - 6f, 190f, 46f);
                other.onClick.AddListener(() => Read(page, (way + 1) % page.Ways.Count));
            }
            y += 42f;
            Line(right, y, W, X);
            y += 12f;
            foreach (RecipeBookRules.Part part in now.Parts)
            {
                Ingredient(part, X, y, W);
                y += PartHigh;
            }

            bool can = RecipeBookRules.CanMake(now);
            string hero = page.HeroId != null && page.HeroId != HeroNow() ? $" Swap to the {NpcCraftWorkstationGearHeroFilterBridge.HeroName(page.HeroId)} first (J)." : string.Empty;
            string where = $"Made at the crafting bench at home (H), {(chapter == RecipeBookRules.Chapter.Food ? "Food" : "Gear")} list.{hero}";
            Line(right, LeafHigh - 100f, W, X);
            Text state = PixelUi.Label(right, "State", can ? "You have everything." : "Something is still missing.", PixelUi.BodyText, can ? PixelUi.InkGreen : PixelUi.InkRed);
            PixelUi.At(state, X, LeafHigh - 90f, W, 24f);
            Text place = PixelUi.Label(right, "Where", where, PixelUi.SmallText, PixelUi.InkSoft, TextAnchor.UpperLeft);
            PixelUi.At(place, X, LeafHigh - 64f, W, 46f);
        }

        private void Ingredient(RecipeBookRules.Part part, float x, float y, float w)
        {
            int have = RecipeBookRules.Have(part.ItemId);
            bool enough = have >= part.Amount;
            RectTransform line = PixelUi.At(PixelUi.Node(right, "Part_" + part.ItemId), x, y, w, PartHigh);
            Image slot = PixelUi.Frame(line, "Slot", PixelUi.Skin.Slot);
            PixelUi.At(slot, 0f, 4f, 60f, 60f);
            PixelUi.At(PixelUi.Icon(line, "Picture", ShopPlaceholderSprites.GetOrCreate(part.ItemId)), 9f, 13f, 42f, 42f);
            Text name = PixelUi.Label(line, "Name", $"{ItemDatabase.GetItemDisplayName(part.ItemId)} x{part.Amount}", PixelUi.BodyText, PixelUi.Ink);
            PixelUi.At(name, 74f, 2f, w - 74f - 130f, 24f);
            Text got = PixelUi.Label(line, "Have", $"have {have}", PixelUi.BodyText, enough ? PixelUi.InkGreen : PixelUi.InkRed, TextAnchor.MiddleRight);
            PixelUi.At(got, w - 130f, 2f, 130f, 24f);
            Text from = PixelUi.Label(line, "From", Hint(part.ItemId), PixelUi.SmallText, PixelUi.InkSoft, TextAnchor.UpperLeft);
            PixelUi.At(from, 74f, 27f, w - 74f, 46f);
            if (RecipeBookRules.Find(part.ItemId) == null) return;

            // Made at the bench itself: a press on it turns to its page.
            var press = slot.gameObject.AddComponent<Button>();
            press.targetGraphic = slot;
            PixelUi.Relax(press);
            press.onClick.AddListener(() => ShowItem(part.ItemId));
        }

        /// <summary>The first two places an ingredient comes from; more would not fit under its name.</summary>
        internal static string Hint(string itemId) => string.Join("\n", RecipeBookSources.Of(itemId).Take(2));

        private static string HeroNow() => NpcCraftWorkstationGearHeroFilterBridge.ResolveActiveHeroId();

        private static void Clear(RectTransform of)
        {
            for (int i = of.childCount - 1; i >= 0; i--)
            {
                GameObject old = of.GetChild(i).gameObject;
                old.SetActive(false);
                Destroy(old);
            }
        }
    }
}
