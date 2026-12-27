using System;
using FantasyMerchant.Farm;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// The window with the details of one thing: a jeweller's case where it stands in the light of its grade, its name on a gilt plate, and below
    /// it a sheet of paper as long as there is something to say. ItemDetailPanel and FurnitureDetailPanel open and close it and write the words;
    /// this shows them. It is pulled aside by any place that is no button, and the wheel turns what does not fit on the paper.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ItemCardPage : MonoBehaviour, IScrollHandler
    {
        // Places in drawn dots, as in Doc/Dev/PixelArt/showcase.py.
        private const float Wide = 256f, Crest = 15f, Case = 150f, Piece = 48f, Foot = 22f, Middle = 128f, Stand = 120f, Paper = 17f, PaperWide = 222f;
        private const float RowsAt = 196f, MostRows = 134f, Below = 3f, NoRows = 185f, Tallest = RowsAt + MostRows + Below + Foot, Margin = 6f;
        private const float Left = 10f, Right = 212f, BesideKnob = 206f, Icon = 16f, Large = 20f, Usual = 15f, Small = 10f;
        private const float ThingWide = 108f, ThingHigh = 82f, ThingTimes = 3f, SpringFor = .18f, HopFor = .34f, HaloTurns = 3f;

        private static ItemCardPage latest;

        private Action close;
        private Canvas canvas;
        private RectTransform page, body, content;
        private Image sheet, foot, gem, halo, shadow, thing, ribbon, tag, rule, touch;
        private readonly Image[] pieces = new Image[4], sparks = new Image[3];
        private readonly Sprite[] halos = new Sprite[3];
        private Text title, sort, grade, count;
        private ScrollRect list;
        private Scrollbar bar;
        private (string id, string name, string words) shown;
        private string told;
        private Vector2 stands;
        private float dot, age, came;
        private int level;
        private bool shut = true;

        /// <summary>Puts the card in a window that has its own code and its own canvas. Nothing is made while the pictures are missing.</summary>
        public static ItemCardPage Hang(RectTransform host, Action close)
        {
            if (!ItemCardPictures.Has("top")) return null;
            if (host.TryGetComponent(out Image old)) old.enabled = false;
            for (int i = 0; i < host.childCount; i++) host.GetChild(i).gameObject.SetActive(false);
            RectTransform node = PixelUi.Node(host, "Card");
            node.anchorMin = node.anchorMax = node.pivot = new Vector2(0f, .5f);
            node.sizeDelta = Vector2.zero;
            node.gameObject.AddComponent<PixelUiKeep>();
            var made = node.gameObject.AddComponent<ItemCardPage>();
            made.canvas = host.GetComponentInParent<Canvas>(true).rootCanvas;
            made.close = close;
            return made;
        }

        /// <summary>Another thing on the plinth. The window must be open by now, so that the letters know their size.</summary>
        public void Show(string id, string name, string words)
        {
            if (latest && latest != this && latest.canvas.enabled) latest.close?.Invoke();          // goods and furniture have a window each, in the same place
            latest = this;
            shown = (id, name, words);
            if (shut) age = 0f;
            shut = false;
            came = 0f;
            if (!page || !Mathf.Approximately(dot, Dot())) Build();
            Fill();
            Move(0f);
        }

        // ---- how it is put together --------------------------------------------------------------------------------------------------------

        /// <summary>The dot of every other window, a whole pixel in a low one, or smaller where a full card would not fit.</summary>
        private float Dot()
        {
            float scale = Mathf.Max(.01f, canvas.scaleFactor);
            Rect screen = canvas.pixelRect;
            if (screen.width < 1f || screen.height < 1f) return PixelUi.Dot(canvas);
            return Mathf.Min(Mathf.Max(PixelUi.Dot(canvas), 1f / scale), screen.width / scale / (Wide + Margin), screen.height / scale / (Tallest + Margin));
        }

        private void Build()
        {
            if (page) Destroy(page.gameObject);
            dot = Dot();
            page = PixelUi.Node(transform, "Page");
            page.anchorMin = page.anchorMax = page.pivot = new Vector2(0f, 1f);
            page.anchoredPosition = new Vector2(0f, Tallest * .5f * dot);                            // the head stays where it is, however long the paper gets
            body = PixelUi.Node(page, "Body");
            PixelUi.Stretch(body);

            sheet = PixelUi.Box(body, "Sheet", Color.clear);                                        // nothing under the card is pressed through it, and it is pulled aside by it
            for (int i = 0; i < pieces.Length; i++) pieces[i] = Picture(body, "Paper", "mid", 0f, Case);
            foot = Picture(body, "Foot", "foot", 0f, NoRows);
            Picture(body, "Case", "top", 0f, 0f);
            halo = Picture(body, "Halo", "halo-1-0", Middle - 75f, 34f);
            Picture(body, "Curtains", "front", 0f, 0f);
            gem = Picture(body, "Gem", "gem-0", Middle - 11f, 5f);
            shadow = Picture(body, "Shadow", "under", Middle, Stand);
            shadow.rectTransform.pivot = new Vector2(.5f, .5f);
            thing = PixelUi.Icon(body, "Thing", null);
            At(thing, Middle, Stand, 0f, 0f).pivot = new Vector2(.5f, 0f);
            for (int i = 0; i < sparks.Length; i++)
            {
                sparks[i] = Picture(body, "Spark", "twinkle-0", 0f, 0f);
                sparks[i].rectTransform.pivot = new Vector2(.5f, .5f);
            }

            Picture(body, "Plate", "plate", 0f, 137f);
            title = Words(body, "Name", 34f, 142f, 188f, 20f, Large, PixelUi.Cream, TextAnchor.MiddleCenter);
            PixelUiInk.Shade(title);
            ribbon = Picture(body, "Ribbon", "grade-1", 12f, 108f);
            grade = Words(ribbon.rectTransform, "Grade", 3f, 0f, 54f, 17f, Small, PixelUi.Cream, TextAnchor.MiddleCenter);
            PixelUiInk.Shade(grade);
            tag = Picture(body, "Tag", "count", 196f, 104f);
            count = Words(tag.rectTransform, "Count", 2f, 5f, 31f, 17f, Usual, PixelUi.Ink, TextAnchor.MiddleCenter);
            sort = Words(body, "Sort", Paper, 169f, PaperWide, 16f, Usual, PixelUi.InkGold, TextAnchor.MiddleCenter);
            rule = Picture(body, "Rule", "rule", 26f, 184f);
            BuildList();

            Button x = PixelUi.Press(body, "Close", "X", PixelUi.Skin.Red, Mathf.RoundToInt(Large * dot));
            At(x, Wide - 27f, 12f, 24f, 24f);
            x.onClick.AddListener(() =>
            {
                if (EventSystem.current) EventSystem.current.SetSelectedGameObject(null);           // the game goes on: Space must not press it again
                close?.Invoke();
            });
            Lengthen(NoRows);
            PixelUiDrag.Hang(sheet, page, fits: true);
        }

        /// <summary>The rows, with a brass knob at their right side while there are more than can be seen.</summary>
        private void BuildList()
        {
            RectTransform view = At(PixelUi.Node(body, "Rows"), Paper, RowsAt, PaperWide, MostRows);
            view.gameObject.AddComponent<RectMask2D>();
            touch = view.gameObject.AddComponent<Image>();                                          // the hand and the wheel find the list by it
            touch.color = Color.clear;
            content = At(PixelUi.Node(view, "Content"), 0f, 0f, PaperWide, MostRows);
            list = view.gameObject.AddComponent<ScrollRect>();
            list.viewport = view;
            list.content = content;
            list.horizontal = false;
            list.movementType = ScrollRect.MovementType.Clamped;
            list.scrollSensitivity = 26f * dot;

            Image groove = PixelUi.Frame(body, "Groove", PixelUi.Skin.Groove);
            At(groove, Paper + PaperWide - 10f, RowsAt + 1f, 8f, MostRows - 2f);
            Image knob = PixelUi.Frame(groove.transform, "Knob", PixelUi.Skin.Knob);
            PixelUi.Stretch(knob.rectTransform);
            bar = groove.gameObject.AddComponent<Scrollbar>();
            bar.handleRect = knob.rectTransform;
            bar.targetGraphic = knob;
            bar.direction = Scrollbar.Direction.BottomToTop;
            PixelUi.Relax(bar);
            list.verticalScrollbar = bar;
        }

        // ---- what it shows -----------------------------------------------------------------------------------------------------------------

        private void Fill()
        {
            told = GameLanguage.Code;
            ItemCardRules.Card card = ItemCardRules.Read(shown.words);
            level = card.Level;
            gem.sprite = ItemCardPictures.Get("gem-" + level);
            halo.enabled = level > 0;
            for (int i = 0; i < halos.Length; i++) halos[i] = ItemCardPictures.Get($"halo-{level}-{i}");
            ribbon.gameObject.SetActive(level > 0);
            if (level > 0) ribbon.sprite = ItemCardPictures.Get("grade-" + level);
            grade.text = card.Grade;
            tag.gameObject.SetActive(card.Count.Length > 0);
            count.text = card.Count;
            Fit(count, 29f, Usual, Small);
            title.text = shown.name;
            Fit(title, 184f, Large, Usual, Small);
            sort.text = card.Sort;
            Fit(sort, 204f, Usual, Small);
            StandUp(ShopPlaceholderSprites.GetOrCreate(shown.id));

            float tall = Lay(card, Right);
            bool turns = tall > MostRows;
            if (turns) tall = Lay(card, BesideKnob);
            float seen = Mathf.Min(tall, MostRows);
            At(content, 0f, 0f, PaperWide, tall);
            list.viewport.sizeDelta = new Vector2(PaperWide, seen) * dot;
            list.enabled = touch.enabled = turns;                                                   // a card that shows everything is pulled aside by its rows too
            list.StopMovement();
            bar.gameObject.SetActive(turns);
            rule.enabled = tall > 0f;
            Lengthen(tall > 0f ? RowsAt + seen + Below : NoRows);
        }

        /// <summary>The paper ends here; the foot of the frame follows.</summary>
        private void Lengthen(float to)
        {
            page.sizeDelta = new Vector2(Wide, to + Foot) * dot;
            At(sheet, 0f, Crest, Wide, to + Foot - Crest);
            At(foot, 0f, to, Wide, Foot);
            for (int i = 0; i < pieces.Length; i++)
            {
                float from = to - Piece * (i + 1);
                pieces[i].enabled = from + Piece > Case;                                            // the rest would lie under the case, or above it
                At(pieces[i], 0f, from, Wide, Piece);
            }
        }

        private void StandUp(Sprite picture)
        {
            thing.sprite = picture;
            thing.enabled = shadow.enabled = picture;
            if (!picture) return;
            RectInt drawn = ItemCardPictures.Drawn(picture);
            float unit = dot * Mathf.Max(.01f, canvas.scaleFactor), pixels = Mathf.Min(ThingTimes, ThingWide / drawn.width, ThingHigh / drawn.height) * unit, whole = Mathf.Floor(pixels + .001f);
            if (whole >= 1f && whole / pixels > .74f) pixels = whole;                               // as many screen pixels for one dot of it as for the next
            float times = pixels / unit;
            stands = new Vector2(Middle - (drawn.center.x - picture.rect.width * .5f) * times, -Stand - drawn.yMin * times);      // on its own feet, not on the edge of its picture
            thing.rectTransform.sizeDelta = picture.rect.size * times * dot;
            shadow.rectTransform.sizeDelta = new Vector2(Mathf.Clamp(drawn.width * times * .86f, 16f, 80f), 7f) * dot;
        }

        private float Lay(ItemCardRules.Card card, float right)
        {
            for (int i = content.childCount - 1; i >= 0; i--)
            {
                GameObject old = content.GetChild(i).gameObject;
                old.SetActive(false);                                                               // Destroy waits for the end of the frame
                Destroy(old);
            }

            float y = 0f;
            foreach (ItemCardRules.Row row in card.Rows) y += Lay(row, y, right);
            return y;
        }

        private float Lay(ItemCardRules.Row row, float y, float right)
        {
            RectTransform line = PixelUi.Node(content, row.Shape.ToString());
            float from = Left + Icon, high;
            switch (row.Shape)
            {
                case ItemCardRules.Shape.Head:
                    high = 19f;
                    Picture(line, "Icon", "ic-" + row.Icon, Left, 5f);
                    Words(line, "Words", from, 3f, right - from, 16f, Small, PixelUi.InkGold).text = row.Words;
                    break;
                case ItemCardRules.Shape.Note or ItemCardRules.Shape.Warning:
                    Picture(line, "Icon", "ic-" + row.Icon, Left, 3f);
                    Text note = Words(line, "Words", from, 0f, right - from, 16f, Usual, row.Shape == ItemCardRules.Shape.Warning ? PixelUi.InkRed : PixelUi.InkSoft, TextAnchor.UpperLeft);
                    note.lineSpacing = .94f;
                    note.text = row.Words;
                    high = Mathf.Ceil(LanguageText.High(note) / dot) + 2f;
                    note.rectTransform.sizeDelta = new Vector2(right - from, high) * dot;
                    break;
                default:
                    high = LayFact(line, row, from, right);
                    break;
            }

            At(line, 0f, y, PaperWide, high);
            return high;
        }

        /// <summary>A word at the left, its number at the right, and a line of dots that leads from the one to the other.</summary>
        private float LayFact(RectTransform line, ItemCardRules.Row row, float from, float right)
        {
            bool point = row.Shape == ItemCardRules.Shape.Point, scale = row.Shape == ItemCardRules.Shape.Bar;
            float high = point ? 13f : 18f, size = point ? Small : Usual;
            Text words = Words(line, "Words", from, 0f, right - from, high, size, PixelUi.InkSoft), value = Words(line, "Value", from, 0f, right - from, high, size, PixelUi.Ink, TextAnchor.MiddleRight);
            words.text = row.Words;
            value.text = row.Value;
            if (!point && Across(words) + Across(value) + (scale ? 62f : 12f) > right - from)
                words.fontSize = value.fontSize = Mathf.RoundToInt((size = Small) * dot);
            if (point) Picture(line, "Icon", "point", Left + 6f, 4f);
            else Picture(line, "Icon", "ic-" + row.Icon, Left, 3f);

            float a = Mathf.Ceil((from + Across(words) + 3f) / 4f) * 4f, b = right - Across(value) - 4f;
            if (scale)
            {
                Image groove = PixelUi.Frame(line, "Bar", PixelUi.Skin.Groove);
                At(groove, b - 53f, 5f, 52f, 9f);
                Image full = PixelUi.Frame(groove.transform, "Full", PixelUi.Skin.Fill);
                full.color = FarmToolDurabilityRules.ResolveBarColor(row.Share);
                full.enabled = row.Share > 0f;
                At(full, 2f, 2f, Mathf.Max(3f, 48f * row.Share), 5f);
                b -= 57f;
            }
            if (b - a < 6f) return high;
            Image dots = Picture(line, "Leader", "leader", a, Mathf.Round(high * .5f + size * .2f));
            dots.type = Image.Type.Filled;
            dots.fillMethod = Image.FillMethod.Horizontal;
            dots.fillAmount = Mathf.Floor(b - a) / dots.sprite.rect.width;
            return high;
        }

        // ---- small helpers -----------------------------------------------------------------------------------------------------------------

        private RectTransform At(Component node, float x, float y, float w, float h) => PixelUi.At(node, x * dot, y * dot, w * dot, h * dot);

        private Image Picture(RectTransform on, string name, string picture, float x, float y)
        {
            Sprite sprite = ItemCardPictures.Get(picture);
            Image image = PixelUi.Icon(on, name, sprite);
            image.preserveAspect = false;
            Vector2 size = sprite ? sprite.rect.size : Vector2.zero;
            At(image, x, y, size.x, size.y);
            return image;
        }

        private Text Words(RectTransform on, string name, float x, float y, float w, float h, float size, Color color, TextAnchor align = TextAnchor.MiddleLeft)
        {
            Text text = PixelUi.Label(on, name, string.Empty, Mathf.RoundToInt(size * dot), color, align);
            At(text, x, y, w, h);
            return text;
        }

        /// <summary>How many dots wide the words are in one line.</summary>
        private float Across(Text text) => LanguageText.Wide(text) / dot;

        /// <summary>The largest of these sizes at which the words stay in one line in this much room.</summary>
        private void Fit(Text text, float room, params float[] sizes)
        {
            foreach (float size in sizes)
            {
                text.fontSize = Mathf.RoundToInt(size * dot);
                if (Across(text) <= room) return;
            }
        }

        // ---- while it is open --------------------------------------------------------------------------------------------------------------

        private void Update()
        {
            if (!page) return;
            if (!canvas.enabled)
            {
                shut = true;
                return;
            }

            if (!Mathf.Approximately(dot, Dot()) || told != GameLanguage.Code)                      // another window size, another dot; other words, other rows
            {
                float read = list.enabled ? list.verticalNormalizedPosition : 1f;
                Build();
                Fill();
                if (list.enabled)
                {
                    Canvas.ForceUpdateCanvases();
                    list.verticalNormalizedPosition = read;
                }
            }

            Move(Mathf.Min(.05f, Time.unscaledDeltaTime));
        }

        /// <summary>The wheel turns the rows wherever the mouse is on the card.</summary>
        public void OnScroll(PointerEventData e)
        {
            if (list && list.enabled) list.OnScroll(e);
        }

        private void Move(float step)
        {
            age += step;
            came += step;
            float spring = Mathf.Clamp01(age / SpringFor), hop = Mathf.Clamp01(came / HopFor);
            body.localScale = Vector3.one * (spring >= 1f ? 1f : 1f + .05f * (Mathf.Sin(spring * Mathf.PI * 1.35f) - (1f - spring)));
            body.anchoredPosition = ToWholePixels();
            thing.rectTransform.anchoredPosition = (stands + Vector2.up * (9f * (1f - hop) * (1f - hop) * Mathf.Abs(Mathf.Cos(hop * Mathf.PI * 1.5f)))) * dot;
            if (level > 0)
            {
                halo.sprite = halos[(int)(age * HaloTurns) % halos.Length];
                halo.color = new Color(1f, 1f, 1f, hop);
            }

            // The better the grade, the more often something glitters: once for rare, three times for legendary.
            for (int i = 0; i < sparks.Length; i++)
            {
                float time = age * .8f + i * .37f;
                int turn = Mathf.FloorToInt(time), beat = Mathf.FloorToInt((time - turn) * 10f);
                sparks[i].enabled = i < level - 2 && beat < 4 && hop >= 1f;
                if (!sparks[i].enabled) continue;
                sparks[i].sprite = ItemCardPictures.Get("twinkle-" + beat);
                float round = Chance(turn * 3 + i) * Mathf.PI * 2f, far = .55f + .45f * Chance(turn * 7 + i + 50);
                sparks[i].rectTransform.anchoredPosition = new Vector2(Middle + Mathf.Round(Mathf.Cos(round) * far * 46f), Mathf.Round(Mathf.Sin(round) * far * 32f) - 82f) * dot;
            }
        }

        /// <summary>Between two pixels of the screen the small pictures would lose a row at one side and have it twice at the other.</summary>
        private Vector2 ToWholePixels()
        {
            float scale = Mathf.Max(.01f, canvas.scaleFactor);
            Vector2 at = (Vector2)canvas.transform.InverseTransformPoint(page.position) * scale + canvas.pixelRect.size * .5f;
            return new Vector2(Mathf.Round(at.x) - at.x, Mathf.Round(at.y) - at.y) / scale;
        }

        private static float Chance(int of) => Mathf.Repeat(Mathf.Sin(of * 12.9898f + 4.1414f) * 43758.547f, 1f);
    }
}
