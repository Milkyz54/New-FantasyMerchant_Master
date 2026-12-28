using System;
using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.Core;
using FantasyMerchant.House;
using FantasyMerchant.Inventory;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// The wardrobe window: the wardrobe of the house with its doors open. On the left hangs and lies what is kept there, on the right is the
    /// gear in the hero's bag, and the slip on the drawer says what the chosen thing is and moves it to the other side. HouseWardrobePanel
    /// opens and closes it. The rules are the old ones: one piece at a time, fifty places, weapons, armour, hats and rings only.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class WardrobePage : MonoBehaviour
    {
        /// <summary>As high as the warehouse: over the gold and the small map, under the bag and every other window.</summary>
        public const int Layer = WarehousePage.Layer;

        // Places in drawn dots, as in Doc/Dev/PixelArt/wardrobe.py.
        private const float Wide = 736f, High = 440f, Margin = 6f, SpringFor = .18f, SayFor = 4f, RowHigh = 80f, Cell = 78f, Board = 54f, PictureTimes = 2f, LargeTimes = 3f;
        private const int Columns = 4, LeastRows = 4;
        private static readonly Rect KeptAt = new(40f, 72f, 322f, 260f), BagAt = new(374f, 72f, 322f, 260f);

        private readonly struct Thing : IEquatable<Thing>
        {
            public readonly string Id;
            public readonly int Upgrades, Count;
            public Thing(string id, int upgrades, int count) { Id = id; Upgrades = upgrades; Count = count; }
            public bool Is(string id, int upgrades) => Id == id && Upgrades == upgrades;
            public bool Equals(Thing other) => other.Is(Id, Upgrades);
        }

        /// <summary>One half of the window: the wardrobe or the bag.</summary>
        private sealed class Side
        {
            public bool Kept;
            public Rect At;
            public ScrollRect List;
            public RectTransform Rows;
            public Image Pick;
            public Text Count, Empty;
            public readonly List<Thing> Things = new();
            public readonly List<Text> Counts = new();
        }

        private Action close;
        private Canvas canvas;
        private RectTransform page;
        private Side kept, bag;
        private Image large, mirror;
        private World.HeroOutfit wearer;
        private Text thingName, kind, gives, note, hint;
        private Button move, glasses;
        private float dot, age, saidAt;
        private string said, chosen;
        private int chosenUpgrades;
        private bool saidWell, chosenKept, moving;

        public bool IsOpen => page && isActiveAndEnabled;

        /// <summary>Puts the page in a window that has its own code and its own canvas. Nothing is made while the pictures are missing.</summary>
        public static WardrobePage Hang(RectTransform host, Action close)
        {
            if (!WardrobePictures.Has("case")) return null;
            for (int i = 0; i < host.childCount; i++) host.GetChild(i).gameObject.SetActive(false);
            RectTransform node = PixelUi.Node(host, "Wardrobe");
            node.anchorMin = node.anchorMax = node.pivot = new Vector2(.5f, .5f);
            node.sizeDelta = Vector2.zero;
            node.gameObject.AddComponent<PixelUiKeep>();
            var made = node.gameObject.AddComponent<WardrobePage>();
            made.close = close;
            return made;
        }

        private void OnEnable()
        {
            canvas = GetComponentInParent<Canvas>();
            age = 0f;
            said = null;
            if (page) Move(0f);
        }

        /// <summary>Looks at the wardrobe and the bag again.</summary>
        public void Refresh()
        {
            if (!canvas || moving) return;                                                          // bag and wardrobe tell of a move one after the other
            if (!page || !Mathf.Approximately(dot, Dot())) Build();
            RefreshGlasses();
            Fill(kept, HouseWardrobePanelListBridge.CollectWardrobeRows().Select(r => new Thing(r.itemId, r.upgradeTier, r.quantity)));
            Fill(bag, HouseWardrobePanelListBridge.CollectHeroBagRows().Where(r => r.canDeposit).Select(r => new Thing(r.itemId, r.upgradeTier, r.quantity)));
            kept.Count.text = WardrobeWords.Places(kept.Things.Count, WardrobeRules.SlotCount);
            bag.Count.text = WardrobeWords.Pieces(bag.Things.Sum(t => t.Count));
            if (!(chosenKept ? kept : bag).Things.Any(IsChosen))
            {
                chosenKept = bag.Things.Count == 0;
                Thing first = (chosenKept ? kept : bag).Things.FirstOrDefault();
                (chosen, chosenUpgrades) = (first.Id, first.Upgrades);
            }

            Look();
        }

        /// <summary>A word to the player on the slip, green when it went well. It is gone after a while.</summary>
        public void Say(string words, bool well = false)
        {
            said = words;
            saidWell = well;
            saidAt = age;
        }

        private bool Speaks => !string.IsNullOrEmpty(said) && age - saidAt < SayFor;

        // ---- how it is put together --------------------------------------------------------------------------------------------------------

        /// <summary>The dot of every other window, or a smaller one where the whole page would not fit.</summary>
        private float Dot()
        {
            Canvas root = canvas.rootCanvas;
            float scale = Mathf.Max(.01f, root.scaleFactor);
            Rect screen = root.pixelRect;
            if (screen.width < 1f || screen.height < 1f) return PixelUi.Dot(root);
            float usual = Mathf.Max(PixelUi.Dot(root), 1f / scale);
            return Mathf.Min(usual, screen.width / scale / (Wide + Margin), screen.height / scale / (High + Margin));
        }

        private void RefreshMirror()
        {
            if (!wearer) wearer = FindFirstObjectByType<World.HeroOutfit>();
            if (!wearer) return;
            mirror.sprite = wearer.Preview();
            mirror.enabled = mirror.sprite;
        }

        private void RefreshGlasses()
        {
            RefreshMirror();
            bool worn = World.HeroOutfit.Glasses(Inventory.HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId());
            glasses.GetComponentInChildren<Text>().text = worn ? "Remove glasses" : "Wear glasses";
        }

        private void Build()
        {
            if (page) Destroy(page.gameObject);
            dot = Dot();
            page = PixelUi.Node(transform, "Page");
            page.anchorMin = page.anchorMax = page.pivot = new Vector2(.5f, .5f);
            page.sizeDelta = new Vector2(Wide, High) * dot;
            PixelUiDrag.Hang(Picture(page, "Case", "case", 0f, 0f), page, fits: true);              // nothing under the page is pressed through it, and it is pulled aside by it
            Words(page, "Title", 250f, 19f, 236f, 28f, 18f, PixelUi.Cream, TextAnchor.MiddleCenter).text = WardrobeWords.Title;
            kept = Half("Kept", true, KeptAt, WardrobeWords.Kept, WardrobeWords.Nothing);
            bag = Half("Bag", false, BagAt, WardrobeWords.Bag, WardrobeWords.NoGear);

            large = Standing(page, "Large", 88f, 415f);
            thingName = Words(page, "ThingName", 144f, 347f, 382f, 20f, 15f, PixelUi.Ink, onPaper: true);
            kind = Words(page, "Kind", 144f, 371f, 382f, 13f, 10f, PixelUi.InkSoft, onPaper: true);
            gives = Words(page, "Gives", 144f, 384f, 382f, 13f, 10f, PixelUi.Ink, onPaper: true);
            note = Words(page, "Note", 144f, 398f, 382f, 13f, 10f, PixelUi.InkGreen, onPaper: true);
            move = PixelUi.Press(page, "Move", WardrobeWords.PutAway, PixelUi.Skin.Green, Mathf.RoundToInt(15f * dot));
            At(move, 550f, 350f, 134f, 30f);
            move.onClick.AddListener(() => { LetGo(); MoveOne(chosenKept, chosen, chosenUpgrades); });
            hint = Words(page, "Hint", 546f, 385f, 142f, 26f, 10f, PixelUi.CreamSoft, TextAnchor.MiddleCenter);
            hint.text = WardrobeWords.Hint;

            mirror = PixelUi.Icon(page, "Mirror", null);
            At(mirror, 552f, 0f, 44f, 51f);
            mirror.preserveAspect = true;
            mirror.raycastTarget = false;
            mirror.enabled = false;
            glasses = PixelUi.Press(page, "Glasses", "", PixelUi.Skin.Green, Mathf.RoundToInt(11f * dot));
            At(glasses, 38f, 6f, 194f, 32f);
            glasses.onClick.AddListener(() => { LetGo(); World.HeroOutfit.Toggle(); RefreshGlasses(); });

            Button shut = PixelUi.Press(page, "Close", "X", PixelUi.Skin.Red);
            At(shut, Wide - 58f, 4f, 30f, 30f);
            shut.onClick.AddListener(() => { LetGo(); close?.Invoke(); });
        }

        private Side Half(string name, bool isKept, Rect place, string title, string empty)
        {
            var side = new Side { Kept = isKept, At = place };
            Words(page, name + "Title", place.x + 10f, 51f, 210f, 17f, 11f, PixelUi.Cream).text = title;
            side.Count = Words(page, name + "Count", place.xMax - 112f, 51f, 100f, 17f, 11f, PixelUi.CreamSoft, TextAnchor.MiddleRight);

            RectTransform view = At(PixelUi.Node(page, name), place.x, place.y, place.width, place.height);
            view.gameObject.AddComponent<RectMask2D>();
            side.Rows = At(PixelUi.Node(view, "Rows"), 0f, 0f, place.width, place.height);
            side.List = view.gameObject.AddComponent<ScrollRect>();
            side.List.viewport = view;
            side.List.content = side.Rows;
            side.List.horizontal = false;
            side.List.movementType = ScrollRect.MovementType.Clamped;
            side.List.scrollSensitivity = RowHigh * .5f * dot;

            Image shade = PixelUi.Icon(page, name + "Shade", WardrobePictures.Get("fade"));          // the board above throws its shadow on what is pulled under it
            shade.preserveAspect = false;
            At(shade, place.x, place.y, place.width, 9f);

            Image groove = PixelUi.Frame(page, name + "Groove", PixelUi.Skin.Groove);
            At(groove, place.xMax - 9f, place.y + 2f, 8f, place.height - 4f);
            Image knob = PixelUi.Frame(groove.transform, "Knob", PixelUi.Skin.Knob);
            PixelUi.Stretch(knob.rectTransform);
            var bar = groove.gameObject.AddComponent<Scrollbar>();
            bar.handleRect = knob.rectTransform;
            bar.targetGraphic = knob;
            bar.direction = Scrollbar.Direction.BottomToTop;
            PixelUi.Relax(bar);
            side.List.verticalScrollbar = bar;
            side.List.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;

            side.Empty = Words(page, name + "Empty", place.x + 20f, place.y + 96f, place.width - 40f, 40f, 11f, PixelUi.CreamSoft, TextAnchor.MiddleCenter);
            side.Empty.text = empty;
            return side;
        }

        private void Fill(Side side, IEnumerable<Thing> found)
        {
            List<Thing> now = found.OrderBy(t => EquipmentPanelUiRules.FormatItemWithTier(t.Id, t.Upgrades), StringComparer.OrdinalIgnoreCase).ToList();
            bool same = side.Rows.childCount > 0 && now.SequenceEqual(side.Things);
            int stood = side.Kept == chosenKept ? side.Things.FindIndex(IsChosen) : -1;
            side.Things.Clear();
            side.Things.AddRange(now);
            if (!same) LayOut(side);
            for (int i = 0; i < now.Count; i++) WriteCount(side.Counts[i], now[i].Count);
            side.Empty.enabled = now.Count == 0;

            // When the last piece has gone to the other side, its neighbour is looked at next.
            if (stood < 0 || now.Any(IsChosen)) return;
            Thing next = now.Count == 0 ? default : now[Mathf.Clamp(stood, 0, now.Count - 1)];
            chosen = next.Id;
            chosenUpgrades = next.Upgrades;
        }

        private bool IsChosen(Thing thing) => thing.Is(chosen, chosenUpgrades);

        private void LayOut(Side side)
        {
            for (int i = side.Rows.childCount - 1; i >= 0; i--)
            {
                GameObject child = side.Rows.GetChild(i).gameObject;
                child.SetActive(false);                                                             // Destroy waits for the end of the frame
                Destroy(child);
            }

            side.Counts.Clear();
            int rows = Mathf.Max(LeastRows, (side.Things.Count + Columns - 1) / Columns);
            side.Rows.sizeDelta = new Vector2(side.At.width, rows * RowHigh) * dot;
            for (int r = 0; r < rows; r++)
            {
                RectTransform row = At(PixelUi.Node(side.Rows, "Shelf_" + r), 0f, r * RowHigh, side.At.width, RowHigh);
                Picture(row, "Back", (side.Kept ? "kept-" : "bag-") + r % 2, 0f, 0f);
                for (int c = 0; c < Columns && r * Columns + c < side.Things.Count; c++) Put(side, row, c, side.Things[r * Columns + c]);
            }

            side.Pick = Picture(side.Rows, "Pick", "pick", 0f, 0f);
        }

        private void Put(Side side, RectTransform row, int column, Thing thing)
        {
            Image cell = PixelUi.Box(row, "Thing_" + thing.Id, Color.clear);
            RectTransform on = At(cell, 1f + column * Cell, 0f, Cell, RowHigh);
            var press = cell.gameObject.AddComponent<WardrobePress>();
            press.Looked = () => Choose(side.Kept, thing.Id, thing.Upgrades);
            press.Moved = () => MoveOne(side.Kept, thing.Id, thing.Upgrades);

            string rest = side.Kept ? WardrobeWords.RestOf(thing.Id) : null;
            Picture(on, "Under", "under", 17f, Board - 5f);
            if (rest == "hanger") Picture(on, "Rest", rest, 7f, 4f);
            Image picture = Standing(on, "Picture", Cell / 2f, rest is "cushion" or "block" ? Board - 1f : Board);
            Dress(picture, thing.Id, PictureTimes, 72f, 48f);
            if (rest is "cushion" or "block")
            {
                Image under = Picture(on, "Rest", rest, 0f, 0f);
                Vector2 size = under.sprite.rect.size;
                At(under, (Cell - size.x) / 2f, Board + 2f - size.y, size.x, size.y).SetSiblingIndex(picture.transform.GetSiblingIndex());
            }

            Vector2 home = picture.rectTransform.anchoredPosition;
            HonourPointer.On(cell.gameObject, over => picture.rectTransform.anchoredPosition = home + (over ? new Vector2(0f, 2f * dot) : Vector2.zero));
            Picture(on, "Label", "label", 3f, 58f);
            Text name = Words(on, "Name", 4f, 58f, 70f, 21f, 10f, PixelUi.Ink, TextAnchor.MiddleCenter, true);
            name.lineSpacing = .83f;                                                                // two lines of a long name stay on the label
            name.text = ItemDetailPanelDisplayResolver.ResolveTitle(thing.Id);
            if (thing.Upgrades > 0)
            {
                Picture(on, "Tier", "tier", 3f, 9f);
                Words(on, "Upgrades", 3f, 9f, 24f, 13f, 10f, PixelUi.Cream, TextAnchor.MiddleCenter).text = "+" + thing.Upgrades;
            }

            Picture(on, "Tag", "count", 51f, 43f);
            side.Counts.Add(Words(on, "Count", 51f, 43f, 24f, 13f, 10f, PixelUi.Cream, TextAnchor.MiddleCenter));
        }

        // A tag only where there is more than one.
        private static void WriteCount(Text text, int count)
        {
            text.text = count.ToString();
            text.enabled = count > 1;
            text.transform.parent.Find("Tag").gameObject.SetActive(count > 1);
        }

        // ---- what is chosen ----------------------------------------------------------------------------------------------------------------

        /// <summary>Writes the slip for this thing. It stays where it is until the button is pressed.</summary>
        public void Choose(bool isKept, string id, int upgrades)
        {
            if (!IsChosen(new Thing(id, upgrades, 1)) || chosenKept != isKept) Say(null);
            (chosenKept, chosen, chosenUpgrades) = (isKept, id, upgrades);
            Look();
        }

        private void Look()
        {
            Side side = chosenKept ? kept : bag;
            int at = chosen == null ? -1 : side.Things.FindIndex(IsChosen);
            kept.Pick.enabled = chosenKept && at >= 0;
            bag.Pick.enabled = !chosenKept && at >= 0;
            move.gameObject.SetActive(at >= 0);
            hint.enabled = at >= 0;
            Dress(large, at >= 0 ? chosen : null, LargeTimes, 74f, 72f);
            thingName.text = at >= 0 ? EquipmentPanelUiRules.FormatItemWithTier(chosen, chosenUpgrades) : string.Empty;
            kind.text = at >= 0 ? WardrobeWords.Kind(chosen) : string.Empty;
            gives.text = at >= 0 ? WardrobeWords.Gives(chosen, chosenUpgrades) : string.Empty;
            if (at < 0) return;
            side.Pick.rectTransform.anchoredPosition = new Vector2(1f + at % Columns * Cell, -(at / Columns) * RowHigh) * dot;
            move.GetComponentInChildren<Text>().text = chosenKept ? WardrobeWords.TakeOut : WardrobeWords.PutAway;
        }

        private void MoveOne(bool fromKept, string id, int upgrades)
        {
            if (id == null) return;
            (chosenKept, chosen, chosenUpgrades) = (fromKept, id, upgrades);
            moving = true;
            bool moved = fromKept
                ? HouseWardrobeTransferBridge.TryWithdrawToHeroBag(id, upgrades, out string words)
                : HouseWardrobeTransferBridge.TryDepositFromHeroBag(id, upgrades, out words);
            moving = false;
            Say(!moved ? words : fromKept ? WardrobeWords.IsTakenOut : WardrobeWords.IsPutAway, moved);
            Refresh();
            if (moved) EquipmentEquipUiRefreshBridge.RefreshOpenPanels();
        }

        // ---- the small things it is made of ------------------------------------------------------------------------------------------------

        private RectTransform At(Component node, float x, float y, float w, float h) => PixelUi.At(node, x * dot, y * dot, w * dot, h * dot);

        private Image Picture(RectTransform on, string name, string picture, float x, float y)
        {
            Sprite sprite = WardrobePictures.Get(picture);
            Image image = PixelUi.Icon(on, name, sprite);
            image.preserveAspect = false;
            Vector2 size = sprite ? sprite.rect.size : Vector2.zero;
            At(image, x, y, size.x, size.y);
            return image;
        }

        /// <summary>A picture that stands with its feet on this place.</summary>
        private Image Standing(RectTransform on, string name, float x, float y)
        {
            Image image = PixelUi.Icon(on, name, null);
            At(image, x, y, 0f, 0f).pivot = new Vector2(.5f, 0f);
            image.enabled = false;
            return image;
        }

        private void Dress(Image image, string itemId, float times, float roomWide, float roomHigh)
        {
            image.sprite = itemId == null ? null : ShopPlaceholderSprites.GetOrCreate(itemId);
            image.enabled = image.sprite;
            if (!image.sprite) return;
            Vector2 size = image.sprite.rect.size;
            image.rectTransform.sizeDelta = size * (Mathf.Min(times, roomWide / size.x, roomHigh / size.y) * dot);
        }

        private Text Words(RectTransform on, string name, float x, float y, float w, float h, float size, Color color, TextAnchor align = TextAnchor.MiddleLeft, bool onPaper = false)
        {
            Text text = PixelUi.Label(on, name, string.Empty, Mathf.RoundToInt(size * dot), color, align);
            if (!onPaper) PixelUiInk.Shade(text);
            At(text, x, y, w, h);
            return text;
        }

        // The game goes on behind the page: a button that stays selected would be pressed again by the next Space or Enter.
        private static void LetGo()
        {
            if (EventSystem.current) EventSystem.current.SetSelectedGameObject(null);
        }

        // ---- while it is open --------------------------------------------------------------------------------------------------------------

        private void Update()
        {
            if (!page) return;
            if (!Mathf.Approximately(dot, Dot())) Resize();
            RefreshMirror();
            Move(Mathf.Min(.05f, Time.unscaledDeltaTime));
        }

        /// <summary>Another window size, another dot. What was being looked at is still there afterwards.</summary>
        private void Resize()
        {
            float left = kept.List.verticalNormalizedPosition, right = bag.List.verticalNormalizedPosition;
            Build();
            Refresh();
            Canvas.ForceUpdateCanvases();
            kept.List.verticalNormalizedPosition = left;
            bag.List.verticalNormalizedPosition = right;
        }

        private void Move(float step)
        {
            age += step;
            float spring = Mathf.Clamp01(age / SpringFor);
            page.localScale = Vector3.one * (spring >= 1f ? 1f : 1f + .07f * (Mathf.Sin(spring * Mathf.PI * 1.35f) - (1f - spring)));
            note.text = Speaks ? said : chosen == null ? WardrobeWords.Empty : string.Empty;
            note.color = !Speaks ? PixelUi.InkSoft : saidWell ? PixelUi.InkGreen : PixelUi.InkRed;
        }
    }

    /// <summary>A thing in the wardrobe window: a click looks at it, a right-click moves it to the other side.</summary>
    [DisallowMultipleComponent]
    public sealed class WardrobePress : MonoBehaviour, IPointerClickHandler
    {
        public Action Looked, Moved;

        public void OnPointerClick(PointerEventData data)
        {
            if (data.dragging) return;
            if (data.button == PointerEventData.InputButton.Left) Looked?.Invoke();
            else if (data.button == PointerEventData.InputButton.Right) Moved?.Invoke();
        }
    }
}
