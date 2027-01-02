using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// The trophy hall, the second leaf of the achievements page: the ten groups on the left, their trophies in lit niches, and a plaque with the chosen one.
    /// It shows what an <see cref="ITrophyRecord"/> tells it and changes nothing. Nothing in the game opens it yet; the trial scene does.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class TrophyPage : MonoBehaviour
    {
        private const int OverlayCanvasSortingOrder = short.MaxValue - 13;                         // where the first leaf lies

        // Places in drawn dots, as in Doc/Dev/Achievements/Art/trophy_hall.py.
        private const float Wide = 736f, High = 440f, Margin = 6f;
        private const float ListLeft = 26f, ListTop = 58f, ListStep = 32.4f, RowWide = 142f, RowHigh = 31f;
        private const float HeadLeft = 174f, HeadTop = 58f, BarLong = 280f, ChipTop = 108f, ChipStep = 113f;
        private const float ViewLeft = 174f, ViewTop = 130f, ViewWide = 324f, ViewHigh = 280f, TileWide = 81f, TileStep = 138f;
        private const float PlaqueLeft = 514f, PlaqueTop = 58f, PlaqueWide = 198f, PlaqueMiddle = 613f, WayLong = 158f, ThinLong = 58f;
        private const float RailTop = 134f, RailLong = 272f, KnobHigh = 37f;
        private const int Across = 4, Down = 4, Turns = 4;

        private static readonly Color Gilt = new(1f, .85f, .48f), Asleep = new(.66f, .58f, .68f);
        private static readonly (TrophyFilter filter, string words)[] Chips = { (TrophyFilter.Everything, "Everything"), (TrophyFilter.Earned, "Earned"), (TrophyFilter.NotYet, "Not Yet") };

        private sealed class Tile
        {
            public RectTransform Root;
            public Image Niche, Art, Plate, Bed, Flow;
            public Text Name;
            public int Index = -1;
            public float Born;
        }

        private ITrophyRecord record;
        private Canvas rootCanvas;
        private RectTransform page, view, shown, glintRoom;
        private Image headEmblem, headFlow, knob, chosenFrame, art, state, wayBed, wayFlow, groupEmblem, glint;
        private Text title, total, headName, headCount, nothing, artName, stateWords, tale, wayWords, groupName;
        private readonly List<(Image face, Text name, Text count)> rows = new();
        private readonly List<(Image face, Text words)> chips = new();
        private readonly List<Tile> tiles = new();
        private readonly List<(Image image, float born, Tile on, int number)> sparks = new();
        private List<Trophy> list = new();
        private float dot, age, scroll, target, speed, barShown, wayShown, wayTarget, barTarget, pickedAt, nextSpark;
        private int over = -1;
        private bool open, held;

        /// <summary>The player wants the other leaf. Whoever owns both changes them.</summary>
        public event Action ProgressAsked;

        public bool IsOpen => open;
        public int Group { get; private set; }
        public TrophyFilter Filter { get; private set; }
        public int Chosen { get; private set; } = 1;
        /// <summary>The trophies on the page, in their order.</summary>
        public IReadOnlyList<Trophy> List => list;
        public Canvas Canvas => rootCanvas;
        public float Scrolled => scroll;
        public float Most => Mathf.Max(0f, Mathf.Ceil(list.Count / (float)Across) * TileStep - ViewHigh + 2f);

        public static TrophyPage Make(Transform host, ITrophyRecord record)
        {
            var made = new GameObject("TrophyPage").AddComponent<TrophyPage>();
            if (host) made.transform.SetParent(host, false);
            made.record = record ?? throw new ArgumentNullException(nameof(record));
            record.Changed += made.Refresh;
            GameLanguage.Changed += made.Refresh;
            return made;
        }

        private void Awake()
        {
            rootCanvas = PixelUi.Overlay(transform, "TrophyCanvas", OverlayCanvasSortingOrder);
            rootCanvas.gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            if (record != null) record.Changed -= Refresh;
            GameLanguage.Changed -= Refresh;
            if (open) MenuPause.Release();
        }

        // ---- what can be done with it --------------------------------------------------------------------------------------------------------

        public void Open() => Open(false);

        /// <summary>turned: the other leaf lay open until now, so the page does not spring up again.</summary>
        public void Open(bool turned)
        {
            if (open) return;
            open = true;
            MenuPause.Hold();
            rootCanvas.gameObject.SetActive(true);
            if (!page || !Mathf.Approximately(dot, Dot())) Build();
            age = turned ? 1f : 0f;
            nextSpark = age + .5f;
            barShown = wayShown = 0f;
            Gather(true);
            TrophySounds.Play(turned ? TrophySounds.Group : TrophySounds.Open);
            Move(0f);
        }

        public void Close()
        {
            if (!open) return;
            open = false;
            held = false;
            MenuPause.Release();
            rootCanvas.gameObject.SetActive(false);
        }

        public void Choose(int group, TrophyFilter filter)
        {
            group = Mathf.Clamp(group, 0, TrophyList.Groups);
            if (group == Group && filter == Filter) return;
            Group = group;
            Filter = filter;
            if (!open) return;
            barShown = 0f;
            TrophySounds.Play(TrophySounds.Group);
            Gather(true);
        }

        /// <summary>Puts this one on the plaque.</summary>
        public void Pick(int number)
        {
            if (TrophyList.Get(number) is not { } one || !open) return;
            bool again = Chosen == number;
            Chosen = number;
            pickedAt = age;
            wayShown = 0f;
            Tell(one);
            Lay();
            TrophySounds.Play(again ? TrophySounds.Look : TrophySounds.Choose);
        }

        public void ScrollTo(float dots, bool now = false)
        {
            target = Mathf.Clamp(dots, 0f, Most);
            if (!now && !TrophyInputs.Calm) return;
            scroll = target;
            Lay();
        }

        /// <summary>Everything where it comes to rest, without the show.</summary>
        public void Settle()
        {
            for (int i = 0; i < 80; i++) Move(.05f);
        }

        // ---- what it shows -------------------------------------------------------------------------------------------------------------------

        private void Refresh()
        {
            if (!open) return;
            Gather(false);
        }

        private void Gather(bool anew)
        {
            list = TrophyRules.Pick(Group, Filter, record);
            if (anew)
            {
                scroll = target = speed = 0f;
                over = -1;
                if (list.Count > 0 && list.FindIndex(t => t.Number == Chosen) < 0) Chosen = list[0].Number;
                pickedAt = age;
            }

            (int got, int all) = TrophyRules.Sum(0, record);
            total.text = $"{got} / {all} · {TrophyRules.Percent(got, all)}%";
            title.fontSize = Mathf.RoundToInt((GameLanguage.Code is "zh-Hans" or "zh-Hant" or "ja" or "ko" ? 18f : 20f) * dot);     // their signs fill the whole line and would stand out of the ribbon
            for (int i = 0; i < rows.Count; i++)
            {
                (int some, int of) = TrophyRules.Sum(i, record);
                rows[i].count.text = some + "/" + of;
                rows[i].count.color = some == of ? Gilt : PixelUi.CreamSoft;
                rows[i].name.color = i == Group ? PixelUi.Cream : PixelUi.CreamSoft;
                rows[i].face.sprite = TrophyPictures.Hall(i == Group ? "row-on" : i == over ? "row-over" : "row-off");
            }

            for (int i = 0; i < chips.Count; i++)
            {
                chips[i].face.sprite = TrophyPictures.Hall(Chips[i].filter == Filter ? "chip-on" : "chip-off");
                chips[i].words.color = Chips[i].filter == Filter ? PixelUi.Cream : PixelUi.CreamSoft;
            }

            (got, all) = TrophyRules.Sum(Group, record);
            headEmblem.sprite = TrophyPictures.Trophy("group" + Group);
            Fit(headName, TrophyList.Full[Group], 210f);
            headCount.text = $"{got} / {all} · {TrophyRules.Percent(got, all)}%";
            barTarget = all == 0 ? 0f : got / (float)all;
            nothing.enabled = list.Count == 0;
            nothing.text = Filter == TrophyFilter.NotYet ? TrophyRules.NothingLeft : TrophyRules.NothingYet;
            target = Mathf.Min(target, Most);
            scroll = Mathf.Min(scroll, Most);
            foreach (Tile tile in tiles)
            {
                tile.Index = -1;
                if (anew) tile.Born = age;
            }

            Lay(anew);
            if (TrophyList.Get(Chosen) is { } one) Tell(one);
        }

        private void Tell(Trophy one)
        {
            bool has = record.Has(one.Number), veiled = TrophyRules.Veiled(one, record), way = TrophyRules.ShowsWay(one, record);
            art.sprite = TrophyPictures.Trophy(TrophyRules.PictureOf(one, record));
            art.enabled = art.sprite;
            artName.text = TrophyRules.NameOf(one, record);
            artName.color = has ? Gilt : PixelUi.Cream;
            state.sprite = TrophyPictures.Hall(has ? one.Show == TrophyShow.Plain ? "tick" : "star" : "lock");
            stateWords.text = has ? "Earned" : "Not earned yet";
            stateWords.color = has ? Gilt : Asleep;
            Vector2 mark = state.sprite ? state.sprite.rect.size : Vector2.zero;                     // the mark and the words stand in the middle together
            float both = mark.x + 5f + Mathf.Min(LanguageText.Wide(stateWords) / dot, 130f), from = Mathf.Round(PlaqueMiddle - both * .5f);
            At(state, from, Mathf.Round(257.5f - mark.y * .5f), mark.x, mark.y);
            At(stateWords, from + mark.x + 5f, 250f, 132f, 15f);
            tale.text = TrophyRules.TaleOf(one, record);
            tale.color = veiled ? Asleep : PixelUi.Cream;
            wayBed.enabled = wayFlow.enabled = wayWords.enabled = way;
            wayTarget = TrophyRules.Way(one, record);
            if (way) wayWords.text = TrophyRules.WayWords(one, record);
            groupEmblem.sprite = TrophyPictures.Trophy("group" + one.Group);
            groupName.text = TrophyList.Full[one.Group];
        }

        /// <summary>Only the niches that are in sight exist; they are hung anew as the wall is scrolled.</summary>
        private void Lay(bool anew = false)
        {
            float top = Mathf.Round(scroll);
            int first = Mathf.FloorToInt(top / TileStep) * Across;
            chosenFrame.enabled = false;
            for (int place = 0; place < tiles.Count; place++)
            {
                Tile tile = tiles[place];
                int index = first + (place - first % tiles.Count + tiles.Count) % tiles.Count;
                bool there = index < list.Count;
                tile.Root.gameObject.SetActive(there);
                if (!there)
                {
                    tile.Index = -1;
                    continue;
                }

                if (tile.Index != index)
                {
                    tile.Index = index;
                    if (!anew && tile.Born < age - 1f) tile.Born = age - 1f;
                    Fill(tile, list[index]);
                }

                tile.Root.anchoredPosition = new Vector2((index % Across + .5f) * TileWide * dot, -(index / Across * TileStep + 2f + TileStep * .5f - top) * dot);
                if (list[index].Number != Chosen) continue;
                chosenFrame.enabled = true;
                chosenFrame.rectTransform.SetParent(tile.Root, false);
                At(chosenFrame, 1f, 0f, 78f, 88f);
            }

            float way = Most <= 0f ? 0f : top / Most;
            knob.enabled = Most > 0f;
            At(knob, 498f, Mathf.Round(RailTop + way * (RailLong - KnobHigh)), 13f, KnobHigh);
        }

        private void Fill(Tile tile, Trophy one)
        {
            bool has = record.Has(one.Number), way = TrophyRules.ShowsWay(one, record);
            tile.Niche.sprite = TrophyPictures.Hall(has ? "niche-on" : "niche-off");
            tile.Art.sprite = TrophyPictures.Trophy(TrophyRules.PictureOf(one, record));
            tile.Plate.sprite = TrophyPictures.Hall(has ? "plate-on" : "plate-off");
            tile.Name.text = TrophyRules.NameOf(one, record);
            tile.Name.color = has ? PixelUi.Cream : Asleep;
            tile.Bed.enabled = tile.Flow.enabled = way;
            tile.Flow.fillAmount = Mathf.Round(TrophyRules.Way(one, record) * ThinLong) / ThinLong;
        }

        // ---- how it is put together ----------------------------------------------------------------------------------------------------------

        /// <summary>The dot of every other window, or a smaller one where the whole page would not fit.</summary>
        private float Dot()
        {
            float scale = Mathf.Max(.01f, rootCanvas.scaleFactor);
            Rect screen = rootCanvas.pixelRect;
            return screen.width < 1f || screen.height < 1f ? PixelUi.Dot(rootCanvas) : Mathf.Min(PixelUi.Dot(rootCanvas), screen.width / scale / (Wide + Margin), screen.height / scale / (High + Margin));
        }

        private void Build()
        {
            for (int i = rootCanvas.transform.childCount - 1; i >= 0; i--) Destroy(rootCanvas.transform.GetChild(i).gameObject);
            rows.Clear();
            chips.Clear();
            tiles.Clear();
            sparks.Clear();
            dot = Dot();

            PixelUi.Stretch(PixelUi.Box(rootCanvas.transform, "Dim", PixelUi.Dim).rectTransform);
            page = PixelUi.Node(rootCanvas.transform, "Page");
            page.anchorMin = page.anchorMax = page.pivot = new Vector2(.5f, .5f);
            page.sizeDelta = new Vector2(Wide, High) * dot;
            TrophyTabs.Hang(page, dot, true);
            Image leaf = Picture(page, "Leaf", "leaf", 0f, 0f);
            PixelUiDrag.Hang(leaf, fits: true);                                                     // nothing under the page is pressed through it, and it is pulled aside by it
            TrophyTabs.Press(page, dot, true, () => ProgressAsked?.Invoke());
            title = Words(page, "Title", 228f, 21f, 280f, 28f, 20f, PixelUi.Cream, TextAnchor.MiddleCenter);
            title.text = HeroDetailPanel.Title;
            total = Words(page, "Total", 548f, 42f, 140f, 14f, 10f, Gilt, TextAnchor.MiddleRight);
            Button close = PixelUi.Press(page, "Close", "X", PixelUi.Skin.Red);
            At(close, Wide - 38f, 14f, 30f, 30f);
            close.onClick.AddListener(Close);

            for (int i = 0; i <= TrophyList.Groups; i++) Row(i);
            headEmblem = Trophy(page, "HeadEmblem", "group0", HeadLeft + 2f, HeadTop + 7f, 32f);
            headName = Words(page, "HeadName", HeadLeft + 40f, HeadTop + 4f, 214f, 22f, 15f, PixelUi.Cream);
            headCount = Words(page, "HeadCount", HeadLeft + 256f, HeadTop + 8f, 70f, 14f, 10f, Gilt, TextAnchor.MiddleRight);
            headFlow = Flow(page, "HeadFlow", "flow-gold", HeadLeft + 42f, HeadTop + 29f);
            for (int i = 0; i < Chips.Length; i++) Chip(i);

            view = At(PixelUi.Node(page, "View"), ViewLeft, ViewTop, ViewWide, ViewHigh);
            var ground = view.gameObject.AddComponent<Image>();
            ground.color = Color.clear;
            view.gameObject.AddComponent<RectMask2D>();
            var pull = view.gameObject.AddComponent<TrophyDrag>();
            pull.Pulled = pixels => Pull(pixels / Mathf.Max(.01f, rootCanvas.scaleFactor) / dot);
            pull.Turned = by => ScrollTo(target - Mathf.Clamp(by, -3f, 3f) * TileStep * .5f);
            pull.Held = down => held = down;
            for (int i = 0; i < Across * Down; i++) Hang(i);
            chosenFrame = Picture(view, "Chosen", "chosen-0", 0f, 0f);
            nothing = Words(view, "Nothing", 50f, 90f, ViewWide - 100f, 80f, 10f, PixelUi.CreamSoft, TextAnchor.MiddleCenter);
            Picture(page, "Rail", "rail", 500f, RailTop);
            knob = Picture(page, "Knob", "knob", 498f, RailTop);
            knob.raycastTarget = true;
            var slide = knob.gameObject.AddComponent<TrophyDrag>();
            slide.Pulled = pixels => ScrollTo(target - pixels / Mathf.Max(.01f, rootCanvas.scaleFactor) / dot * Most / (RailLong - KnobHigh), true);
            slide.Turned = pull.Turned;

            shown = Middle(PixelUi.Node(page, "Shown"), PlaqueMiddle, PlaqueTop + 78f, 128f, 128f);
            art = Trophy(shown, "Art", "on1", 0f, 0f, 128f);
            glintRoom = At(PixelUi.Node(shown, "GlintRoom"), 0f, 0f, 128f, 128f);
            glintRoom.gameObject.AddComponent<RectMask2D>();
            glint = Picture(glintRoom, "Glint", "glint", -40f, 0f);
            glint.rectTransform.sizeDelta = new Vector2(30f, 128f) * dot;
            artName = Words(page, "Name", PlaqueLeft + 10f, 212f, PlaqueWide - 20f, 36f, 15f, PixelUi.Cream, TextAnchor.MiddleCenter);
            state = Picture(page, "State", "lock", PlaqueLeft + 12f, 250f);
            stateWords = Words(page, "StateWords", PlaqueLeft + 32f, 250f, PlaqueWide - 64f, 15f, 10f, Gilt);
            tale = Words(page, "Tale", PlaqueLeft + 12f, 286f, PlaqueWide - 24f, 52f, 10f, PixelUi.Cream, TextAnchor.UpperCenter);
            wayWords = Words(page, "WayWords", PlaqueLeft + 12f, 338f, PlaqueWide - 24f, 12f, 10f, Gilt, TextAnchor.MiddleCenter);
            wayBed = Picture(page, "WayBed", "wide-bed", PlaqueLeft + 15f, 350f);
            wayFlow = Flow(page, "WayFlow", "flow-green", PlaqueLeft + 20f, 353f);
            groupEmblem = Trophy(page, "GroupEmblem", "group1", PlaqueLeft + 13f, 367f, 32f);
            groupName = Words(page, "GroupName", PlaqueLeft + 50f, 367f, PlaqueWide - 64f, 33f, 10f, PixelUi.CreamSoft);
        }

        private void Row(int group)
        {
            Image face = Picture(page, "Group" + group, "row-off", ListLeft, Mathf.Round(ListTop + group * ListStep));
            Presses(face, () => Choose(group, Filter));
            HonourPointer.On(face.gameObject, on =>
            {
                over = on ? group : over == group ? -1 : over;
                face.sprite = TrophyPictures.Hall(group == Group ? "row-on" : on ? "row-over" : "row-off");
            });
            Trophy(face.rectTransform, "Emblem", "group" + group, 3f, 0f, 32f);
            Text name = Words(face.rectTransform, "Name", 38f, 2f, group == 0 ? 70f : 74f, RowHigh - 4f, 10f, PixelUi.CreamSoft);
            name.text = TrophyList.Short[group];
            rows.Add((face, name, Words(face.rectTransform, "Count", RowWide - 36f, 2f, 30f, RowHigh - 4f, 10f, PixelUi.CreamSoft, TextAnchor.MiddleRight)));
        }

        private void Chip(int i)
        {
            Image face = Picture(page, "Filter" + i, "chip-off", HeadLeft + i * ChipStep, ChipTop);
            Presses(face, () => Choose(Group, Chips[i].filter));
            Text words = Words(face.rectTransform, "Words", 6f, 2f, 96f, 14f, 10f, PixelUi.CreamSoft, TextAnchor.MiddleCenter);
            words.text = Chips[i].words;
            chips.Add((face, words));
        }

        private void Hang(int i)
        {
            var tile = new Tile { Root = PixelUi.Node(view, "Niche" + i) };
            tile.Root.anchorMin = tile.Root.anchorMax = new Vector2(0f, 1f);
            tile.Root.pivot = new Vector2(.5f, .5f);
            tile.Root.sizeDelta = new Vector2(TileWide, TileStep) * dot;
            tile.Niche = Picture(tile.Root, "Niche", "niche-off", 3f, 0f);
            Presses(tile.Niche, () => Press(tile));
            tile.Art = Trophy(tile.Root, "Art", "off1", 8f, 13f, 64f);
            tile.Plate = Picture(tile.Root, "Plate", "plate-off", 1f, 90f);
            Presses(tile.Plate, () => Press(tile));
            tile.Name = Words(tile.Root, "Name", 3f, 91f, 74f, 38f, 10f, PixelUi.CreamSoft, TextAnchor.MiddleCenter);
            tile.Bed = Picture(tile.Root, "Bed", "thin-bed", 9f, 80f);
            tile.Flow = Flow(tile.Root, "Flow", "flow-thin", 11f, 82f);
            tiles.Add(tile);
        }

        private void Press(Tile tile)
        {
            if (tile.Index >= 0 && tile.Index < list.Count) Pick(list[tile.Index].Number);
        }

        private static void Presses(Image face, Action press)
        {
            face.raycastTarget = true;
            var button = face.gameObject.AddComponent<Button>();
            button.targetGraphic = face;
            PixelUi.Relax(button);
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            button.onClick.AddListener(() => press());
        }

        private RectTransform At(Component node, float x, float y, float w, float h) => PixelUi.At(node, x * dot, y * dot, w * dot, h * dot);

        private RectTransform Middle(RectTransform node, float x, float y, float w, float h)
        {
            At(node, x, y, w, h);
            node.pivot = new Vector2(.5f, .5f);
            return node;
        }

        private Image Picture(RectTransform on, string name, string picture, float x, float y)
        {
            Sprite sprite = TrophyPictures.Hall(picture);
            Image image = PixelUi.Icon(on, name, sprite);
            image.preserveAspect = false;
            Vector2 size = sprite ? sprite.rect.size : Vector2.zero;
            At(image, x, y, size.x, size.y);
            return image;
        }

        private Image Trophy(RectTransform on, string name, string picture, float x, float y, float size)
        {
            Image image = PixelUi.Icon(on, name, TrophyPictures.Trophy(picture));
            image.preserveAspect = false;
            At(image, x, y, size, size);
            return image;
        }

        private Image Flow(RectTransform on, string name, string picture, float x, float y)
        {
            Image flow = Picture(on, name, picture, x, y);
            flow.type = Image.Type.Filled;
            flow.fillMethod = Image.FillMethod.Horizontal;
            flow.fillOrigin = (int)Image.OriginHorizontal.Left;
            return flow;
        }

        private Text Words(RectTransform on, string name, float x, float y, float w, float h, float size, Color color, TextAnchor align = TextAnchor.MiddleLeft)
        {
            Text text = PixelUi.Label(on, name, string.Empty, Mathf.RoundToInt(size * dot), color, align);
            PixelUiInk.Shade(text);
            At(text, x, y, w, h);
            return text;
        }

        /// <summary>Large letters where the words have room in one line, the usual ones in two lines where not.</summary>
        private void Fit(Text text, string words, float wide)
        {
            text.text = words;
            text.fontSize = Mathf.RoundToInt(15f * dot);
            if (text.preferredWidth > wide * dot) text.fontSize = Mathf.RoundToInt(10f * dot);
        }

        // ---- the show ------------------------------------------------------------------------------------------------------------------------

        private void Update()
        {
            if (!open) return;
            if (!Mathf.Approximately(dot, Dot()))                                                   // another window size, another dot
            {
                float kept = target;
                Build();
                Gather(false);
                ScrollTo(kept, true);
            }

            Keys();
            Move(Mathf.Min(.05f, Time.unscaledDeltaTime));
        }

        // After everyone's Update, as on the first leaf: Escape closes this page and nothing behind it.
        private void LateUpdate()
        {
            if (open && Input.GetKeyDown(KeyCode.Escape)) Close();
        }

        private void Keys()
        {
            int step = Input.GetKeyDown(KeyCode.RightArrow) ? 1 : Input.GetKeyDown(KeyCode.LeftArrow) ? -1 : 0;
            if (Input.GetKeyDown(KeyCode.UpArrow)) step = -Across;
            else if (Input.GetKeyDown(KeyCode.DownArrow)) step = Across;
            if (step != 0) Walk(step);
        }

        /// <summary>To the next one, or the one under it, and the wall comes along.</summary>
        public void Walk(int step)
        {
            int now = list.FindIndex(t => t.Number == Chosen), to = now + step;
            if (now < 0 || to < 0 || to >= list.Count) return;
            Pick(list[to].Number);
            float top = to / Across * TileStep;
            if (top < target) ScrollTo(top);
            else if (top + TileStep > target + ViewHigh) ScrollTo(top + TileStep - ViewHigh + 2f);
        }

        private void Pull(float dots)
        {
            speed = Mathf.Lerp(speed, dots / Mathf.Max(.005f, Time.unscaledDeltaTime), .5f);
            ScrollTo(target + dots, true);
        }

        /// <summary>One step of the show. The tests turn it by hand.</summary>
        public void Move(float step)
        {
            bool calm = TrophyInputs.Calm;
            age += step;
            float spring = calm ? 1f : Mathf.Clamp01(age / .18f);
            page.localScale = Vector3.one * (spring >= 1f ? 1f : 1f + .07f * (Mathf.Sin(spring * Mathf.PI * 1.35f) - (1f - spring)));

            if (!held && Mathf.Abs(speed) > 4f && !calm)                                             // let go while it was moving, it runs out
            {
                ScrollTo(target + speed * step, true);
                speed *= Mathf.Exp(-6f * step);
            }
            else if (!held)
            {
                speed = 0f;
                float before = scroll;
                scroll = calm ? target : Mathf.Lerp(scroll, target, 1f - Mathf.Exp(-16f * step));
                if (Mathf.Abs(scroll - target) < .4f) scroll = target;
                if (!Mathf.Approximately(before, scroll)) Lay();
            }

            foreach (Tile tile in tiles)
            {
                float since = age - tile.Born - .02f * (tile.Index % (Across * 2)), t = calm ? 1f : Mathf.Clamp01(since / .22f);
                tile.Root.localScale = Vector3.one * (t >= 1f ? 1f : since < 0f ? .84f : .84f + .16f * Mathf.Sin(t * Mathf.PI * .62f) / Mathf.Sin(Mathf.PI * .62f) * (1f + .05f * Mathf.Sin(t * Mathf.PI)));
            }

            barShown = calm ? barTarget : Mathf.MoveTowards(barShown, barTarget, Mathf.Max(.2f, barTarget) * 2f * step);
            headFlow.fillAmount = Mathf.Round(barShown * BarLong) / BarLong;
            wayShown = calm ? wayTarget : Mathf.MoveTowards(wayShown, wayTarget, Mathf.Max(.2f, wayTarget) * 2.4f * step);
            wayFlow.fillAmount = Mathf.Round(wayShown * WayLong) / WayLong;
            chosenFrame.sprite = TrophyPictures.Hall("chosen-" + (calm ? 0 : (int)(age * 3.2f) % Turns));

            float picked = calm ? 1f : Mathf.Clamp01((age - pickedAt) / .26f);
            shown.localScale = new Vector3(picked >= 1f ? 1f : Mathf.Max(.08f, Mathf.Sin(picked * Mathf.PI * .5f)), 1f + .05f * Mathf.Sin(picked * Mathf.PI), 1f);     // it turns to the front
            bool shines = !calm && record.Has(Chosen);
            float glide = (age - pickedAt - .2f) / .55f;
            glint.enabled = shines && glide is > 0f and < 1f;
            if (glint.enabled) glint.rectTransform.anchoredPosition = new Vector2(Mathf.Round(Mathf.Lerp(-34f, 132f, glide)) * dot, 0f);
            Sparkle(calm);
        }

        /// <summary>Now and then a spark on one of the trophies that are earned.</summary>
        private void Sparkle(bool calm)
        {
            if (!calm && age >= nextSpark)
            {
                nextSpark = age + .45f;
                Tile on = tiles[UnityEngine.Random.Range(0, tiles.Count)];
                if (on.Index >= 0 && on.Index < list.Count && record.Has(list[on.Index].Number)) sparks.Add((Picture(on.Root, "Spark", "spark-0", UnityEngine.Random.Range(6, 58), UnityEngine.Random.Range(8, 60)), age, on, list[on.Index].Number));
            }

            for (int i = sparks.Count - 1; i >= 0; i--)
            {
                (Image image, float born, Tile on, int number) = sparks[i];
                int frame = Mathf.FloorToInt((age - born) / .11f);                                  // below nothing: the page has been opened anew since, and its clock with it
                bool there = on.Index >= 0 && on.Index < list.Count && list[on.Index].Number == number;
                if (image && there && frame is >= 0 and < 4 && !calm)
                {
                    image.sprite = TrophyPictures.Hall("spark-" + frame);
                    continue;
                }

                if (image) Destroy(image.gameObject);
                sparks.RemoveAt(i);
            }
        }
    }
}
