using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// The warehouse window: the goods on their shelves with the keeper's slip for the one that is looked at, and the barn next door with a
    /// stall for every animal. FarmPanel opens and closes it. It shows what the store and the pens hold and does what the plain lists did;
    /// the game goes on behind it.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed partial class WarehousePage : MonoBehaviour
    {
        /// <summary>Over the gold, the small map and the menu buttons, which would lie on its corners, and under every other window.</summary>
        public const int Layer = 30600;

        // Places in drawn dots, as in Doc/Dev/PixelArt/store.py.
        private const float Wide = 736f, High = 440f, Margin = 6f, SpringFor = .18f, SayFor = 4f;

        private Action close;
        private Canvas canvas;
        private RectTransform page;
        private Image hall;
        private Button animalsTab, storageTab;
        private GameObject store, barn;
        private float dot, age, saidAt;
        private bool storage, open;

        public bool IsOpen => open;

        /// <summary>Puts the page in a window that has its own code and its own canvas. Nothing is made while the pictures are missing.</summary>
        public static WarehousePage Hang(RectTransform host, Action close)
        {
            if (!WarehousePictures.Has("store")) return null;
            if (host.TryGetComponent(out Image sheet)) sheet.enabled = false;
            for (int i = 0; i < host.childCount; i++) host.GetChild(i).gameObject.SetActive(false);
            RectTransform node = PixelUi.Node(host, "Warehouse");
            node.anchorMin = node.anchorMax = node.pivot = new Vector2(.5f, .5f);
            node.sizeDelta = Vector2.zero;
            node.gameObject.AddComponent<PixelUiKeep>();
            var made = node.gameObject.AddComponent<WarehousePage>();
            made.close = close;
            return made;
        }

        private void OnEnable()
        {
            canvas = GetComponentInParent<Canvas>();
            if (canvas && !canvas.isRootCanvas)
            {
                canvas.overrideSorting = true;                                                      // Unity forgets this for a canvas that is switched off
                canvas.sortingOrder = Layer;
            }

            age = 0f;
        }

        private void OnDisable()
        {
            open = false;
            CloseChooser();
        }

        /// <summary>The goods, or the animals.</summary>
        public void Show(bool goods)
        {
            open = true;
            storage = goods;
            Say(null);
            if (!page || !Mathf.Approximately(dot, Dot())) Build();
            Refresh();
            Move(0f);
        }

        public void Refresh()
        {
            if (!page) return;
            hall.sprite = WarehousePictures.Get(storage ? "store" : "barn");
            store.SetActive(storage);
            barn.SetActive(!storage);
            Mark(animalsTab, "barn", !storage);
            Mark(storageTab, "store", storage);
            if (storage) Stock();
            else Muster();
        }

        private static void Mark(Button tab, string name, bool on)
        {
            ((Image)tab.targetGraphic).sprite = WarehousePictures.Get($"tab-{name}-{(on ? "on" : "off")}");
            tab.GetComponentInChildren<Text>().color = on ? PixelUi.Cream : PixelUi.CreamSoft;
        }

        /// <summary>A word to the player on the page itself, green when it went well. It is gone after a while.</summary>
        private void Say(string words, bool well = false)
        {
            said = words;
            saidWell = well;
            saidAt = age;
        }

        private string said;
        private bool saidWell;
        private bool Speaks => !string.IsNullOrEmpty(said) && age - saidAt < SayFor;

        // ---- how it is put together --------------------------------------------------------------------------------------------------------

        /// <summary>The dot of every other window, or a smaller one where the whole page would not fit.</summary>
        private float Dot()
        {
            Canvas root = canvas.rootCanvas;
            float scale = Mathf.Max(.01f, root.scaleFactor);
            Rect screen = root.pixelRect;
            if (screen.width < 1f || screen.height < 1f) return PixelUi.Dot(root);
            float usual = Mathf.Max(PixelUi.Dot(root), 1f / scale);                                 // in a low window the names on the shelves need a whole pixel to a dot
            return Mathf.Min(usual, screen.width / scale / (Wide + Margin), screen.height / scale / (High + Margin));
        }

        private void Build()
        {
            if (page) Destroy(page.gameObject);
            dot = Dot();
            page = PixelUi.Node(transform, "Page");
            page.anchorMin = page.anchorMax = page.pivot = new Vector2(.5f, .5f);
            page.sizeDelta = new Vector2(Wide, High) * dot;
            hall = Picture(page, "Hall", "store", 0f, 0f);
            PixelUiDrag.Hang(hall, page, fits: true);                                               // nothing under the page is pressed through it, and it is pulled aside by it
            Words(page, "Title", 228f, 25f, 280f, 28f, 20f, PixelUi.Cream, TextAnchor.MiddleCenter).text = WarehouseRules.Title;
            animalsTab = Tab("TabAnimals", WarehouseRules.Animals, 28f, false);
            storageTab = Tab("TabStorage", WarehouseRules.Storage, 158f, true);

            RectTransform goods = At(PixelUi.Node(page, "Store"), 0f, 0f, Wide, High), stalls = At(PixelUi.Node(page, "Barn"), 0f, 0f, Wide, High);
            store = goods.gameObject;
            barn = stalls.gameObject;
            BuildStore(goods);
            BuildBarn(stalls);

            Button shut = PixelUi.Press(page, "Close", "X", PixelUi.Skin.Red);
            At(shut, Wide - 38f, 14f, 30f, 30f);
            shut.onClick.AddListener(() => { LetGo(); close?.Invoke(); });
        }

        private Button Tab(string name, string words, float x, bool goods)
        {
            Image face = Picture(page, name, "tab-store-off", x, 41f);
            face.raycastTarget = true;
            var tab = face.gameObject.AddComponent<Button>();
            tab.targetGraphic = face;
            PixelUi.Relax(tab);
            Words(face.rectTransform, "Label", 38f, 8f, 84f, 24f, 15f, PixelUi.Cream).text = words;
            tab.onClick.AddListener(() => { LetGo(); Show(goods); });
            return tab;
        }

        /// <summary>A list that is pulled up and down, with a brass knob at its right side while there is more than can be seen.</summary>
        private (ScrollRect list, RectTransform content) List(RectTransform on, Rect place, float step)
        {
            RectTransform view = At(PixelUi.Node(on, "List"), place.x, place.y, place.width, place.height);
            view.gameObject.AddComponent<RectMask2D>();
            var list = view.gameObject.AddComponent<ScrollRect>();
            RectTransform content = At(PixelUi.Node(view, "Content"), 0f, 0f, place.width, place.height);
            list.viewport = view;
            list.content = content;
            list.horizontal = false;
            list.movementType = ScrollRect.MovementType.Clamped;
            list.scrollSensitivity = step * dot;

            Image groove = PixelUi.Frame(on, "Groove", PixelUi.Skin.Groove);
            At(groove, place.xMax - 9f, place.y + 2f, 8f, place.height - 4f);
            Image knob = PixelUi.Frame(groove.transform, "Knob", PixelUi.Skin.Knob);
            PixelUi.Stretch(knob.rectTransform);
            var bar = groove.gameObject.AddComponent<Scrollbar>();
            bar.handleRect = knob.rectTransform;
            bar.targetGraphic = knob;
            bar.direction = Scrollbar.Direction.BottomToTop;
            PixelUi.Relax(bar);
            list.verticalScrollbar = bar;
            list.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
            return (list, content);
        }

        private static void Clear(RectTransform of)
        {
            for (int i = of.childCount - 1; i >= 0; i--)
            {
                GameObject child = of.GetChild(i).gameObject;
                child.SetActive(false);                                                             // Destroy waits for the end of the frame
                Destroy(child);
            }
        }

        private RectTransform At(Component node, float x, float y, float w, float h) => PixelUi.At(node, x * dot, y * dot, w * dot, h * dot);

        private Image Picture(RectTransform on, string name, string picture, float x, float y)
        {
            Sprite sprite = WarehousePictures.Get(picture);
            Image image = PixelUi.Icon(on, name, sprite);
            image.preserveAspect = false;
            Vector2 size = sprite ? sprite.rect.size : Vector2.zero;
            At(image, x, y, size.x, size.y);
            return image;
        }

        /// <summary>Something that stands on its feet at this place, drawn this many times its size, or smaller where it would not fit.</summary>
        private Image Standing(RectTransform on, string name, float x, float y, float times, float roomWide, float roomHigh)
        {
            Image image = PixelUi.Icon(on, name, null);
            RectTransform at = At(image, x, y, 0f, 0f);
            at.pivot = new Vector2(.5f, 0f);
            Dress(image, null, times, roomWide, roomHigh);
            return image;
        }

        private void Dress(Image image, Sprite sprite, float times, float roomWide, float roomHigh)
        {
            image.sprite = sprite;
            image.enabled = sprite;
            if (!sprite) return;
            Vector2 size = sprite.rect.size;
            image.rectTransform.sizeDelta = size * (Mathf.Min(times, roomWide / size.x, roomHigh / size.y) * dot);
        }

        private Text Words(RectTransform on, string name, float x, float y, float w, float h, float size, Color color, TextAnchor align = TextAnchor.MiddleLeft, bool onPaper = false)
        {
            Text text = PixelUi.Label(on, name, string.Empty, Mathf.RoundToInt(size * dot), color, align);
            if (!onPaper) PixelUiInk.Shade(text);
            At(text, x, y, w, h);
            return text;
        }

        private Button Press(RectTransform on, string name, string words, PixelUi.Skin skin, float x, float y, float w, float h, float size, Action pressed)
        {
            Button button = PixelUi.Press(on, name, words, skin, Mathf.RoundToInt(size * dot));
            At(button, x, y, w, h);
            button.onClick.AddListener(() => { LetGo(); pressed(); });
            return button;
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

            Move(Mathf.Min(.05f, Time.unscaledDeltaTime));
        }

        /// <summary>Another window size, another dot. What was being looked at is still there afterwards.</summary>
        private void Resize()
        {
            float shelf = shelfList.verticalNormalizedPosition, row = penList.verticalNormalizedPosition;
            bool choosing = chooser;
            Build();
            Refresh();
            Canvas.ForceUpdateCanvases();
            shelfList.verticalNormalizedPosition = shelf;
            penList.verticalNormalizedPosition = row;
            if (choosing) OpenChooser(chooserPen, chooserSlot);
        }

        // After everyone's Update, like the other pages: whoever else listens to the key has heard it by now.
        private void LateUpdate()
        {
            if (!page || !Input.GetKeyDown(KeyCode.Escape)) return;
            if (chooser) CloseChooser();
            else close?.Invoke();
        }

        private void Move(float step)
        {
            age += step;
            float spring = Mathf.Clamp01(age / SpringFor);
            page.localScale = Vector3.one * (spring >= 1f ? 1f : 1f + .07f * (Mathf.Sin(spring * Mathf.PI * 1.35f) - (1f - spring)));
            if (storage) MoveStore();
            else MoveBarn();
        }
    }
}
