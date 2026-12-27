using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// The look every window of the game shares: walnut frames, old paper, brass corners, raised buttons and the pixel lettering. The pictures
    /// are painted by Doc/Dev/PixelArt/ui.py and font.py. New windows are built with the helpers here; the older ones are dressed by
    /// <see cref="PixelUiDresser"/>.
    /// </summary>
    public static class PixelUi
    {
        public enum Skin { None, Window, Night, Plaque, Ribbon, Card, CardOn, Well, Slot, SlotOn, Field, Green, Red, Gold, Blue, Plum, Wood, Grey, Groove, Fill, Knob, Line, Tick, Tome, Leaf, Cap }

        public readonly struct Patch
        {
            public readonly Rect Area;       // in dots, from the bottom left of the sheet
            public readonly int Edge;        // dots at each side that are never stretched
            public Patch(Rect area, int edge) { Area = area; Edge = edge; }
        }

        public const float DotsPerScreen = 540f;        // a screen is 540 drawn dots high, so a dot is two pixels at 1080
        public const int SmallText = 20, BodyText = 20, HeadText = 30, TitleText = 40;

        public static readonly Color Ink = new(.24f, .14f, .11f), InkSoft = new(.50f, .35f, .24f), InkGold = new(.62f, .37f, .08f), InkRed = new(.68f, .16f, .12f), InkGreen = new(.18f, .42f, .16f);
        public static readonly Color Cream = new(1f, .95f, .81f), CreamSoft = new(.86f, .74f, .60f), Dim = new(.07f, .04f, .08f, .62f);

        private static readonly Dictionary<string, Patch> patches = new();
        private static readonly Dictionary<string, Sprite> sprites = new();
        private static Texture2D sheet;
        private static Font font;
        private static TMP_FontAsset tmpFont;

        public static Texture2D Sheet
        {
            get
            {
                if (sheet) return sheet;
                sheet = Resources.Load<Texture2D>("PixelArt/Ui");
                patches.Clear();
                sprites.Clear();
                var list = Resources.Load<TextAsset>("PixelArt/Ui");
                if (!sheet || !list) return sheet;
                foreach (string line in list.text.Split('\n'))
                {
                    string[] p = line.Trim().Split(' ');
                    if (p.Length != 6) continue;
                    int x = int.Parse(p[1]), y = int.Parse(p[2]), w = int.Parse(p[3]), h = int.Parse(p[4]);
                    patches[p[0]] = new Patch(new Rect(x, sheet.height - y - h, w, h), int.Parse(p[5]));
                }
                return sheet;
            }
        }

        public static Font Font => font ? font : Letter(null);

        /// <summary>The same letters in every language. But Taiwan and Japan draw some of the Chinese signs in a way of their own, so they have a copy each, which asks for theirs first.</summary>
        internal static Font Letter(string code) => font = Resources.Load<Font>("PixelArt/MerchantPixel" + (code is "zh-Hant" or "ja" ? "-" + code : string.Empty));

        public static TMP_FontAsset TmpFont
        {
            get
            {
                if (tmpFont || !Font) return tmpFont;
                tmpFont = TMP_FontAsset.CreateFontAsset(Font, 60, 6, GlyphRenderMode.SDFAA, 1024, 1024);
                if (!tmpFont) return null;
                tmpFont.name = "MerchantPixel";
                var plain = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
                if (plain) tmpFont.fallbackFontAssetTable = new List<TMP_FontAsset> { plain };
                return tmpFont;
            }
        }

        public static bool TryPatch(Skin skin, out Patch patch)
        {
            patch = default;
            return Sheet && patches.TryGetValue(NameOf(skin), out patch);
        }

        private static string NameOf(Skin skin) => skin switch { Skin.CardOn => "card_on", Skin.SlotOn => "slot_on", _ => skin.ToString().ToLowerInvariant() };

        /// <summary>A whole picture from the sheet: "lantern-0", "glow", "rose", "spark" and so on.</summary>
        public static Sprite Picture(string name)
        {
            if (!Sheet || !patches.TryGetValue(name, out Patch patch)) return null;
            if (sprites.TryGetValue(name, out Sprite known) && known) return known;
            return sprites[name] = Sprite.Create(sheet, patch.Area, new Vector2(.5f, .5f), 1f, 0, SpriteMeshType.FullRect);
        }

        /// <summary>One white dot of the sheet, so that an Image draws with the sheet's texture and still asks for no room.</summary>
        internal static Sprite Seed
        {
            get
            {
                if (sprites.TryGetValue("*", out Sprite known) && known) return known;
                if (!Sheet || !patches.TryGetValue("white", out Patch patch)) return null;
                return sprites["*"] = Sprite.Create(sheet, new Rect(patch.Area.x + 1, patch.Area.y + 1, 1, 1), new Vector2(.5f, .5f), 100f, 0, SpriteMeshType.FullRect);
            }
        }

        /// <summary>The size of a drawn dot in the units of this canvas, kept to whole screen pixels where that is close enough.</summary>
        public static float Dot(Canvas canvas)
        {
            if (!canvas) return 2f;
            canvas = canvas.rootCanvas;
            if (canvas.renderMode == RenderMode.WorldSpace) return 2f;                         // 48 units to a tile: as large as the dots of the world
            float height = canvas.pixelRect.height, scale = Mathf.Max(.01f, canvas.scaleFactor);
            if (height < 1f) return 2f;
            float pixels = height / DotsPerScreen, whole = Mathf.Max(1f, Mathf.Round(pixels));
            return (Mathf.Abs(whole / pixels - 1f) < .14f ? whole : pixels) / scale;
        }

        /// <summary>The nearest size at which the letters sit on whole dots, for a size wanted in canvas units.</summary>
        public static float TextSize(Canvas canvas, float wanted)
        {
            float dot = Dot(canvas), steps = Mathf.Max(2f, Mathf.Round(wanted / (dot * 5f)));
            return steps * dot * 5f;
        }

        // ---- colours -------------------------------------------------------------------------------------------------------------------

        /// <summary>Which button a flat colour stands for.</summary>
        public static Skin ButtonFor(Color c)
        {
            Color.RGBToHSV(c, out float h, out float s, out float v);
            h *= 360f;
            if (s < .18f) return v is > .32f and < .80f ? Skin.Grey : Skin.Wood;
            if (v < .30f && s < .45f) return Skin.Wood;
            if (h < 16f || h > 338f) return s > .45f ? Skin.Red : Skin.Plum;
            if (h < 70f) return v < .56f ? Skin.Wood : Skin.Gold;
            if (h < 172f) return Skin.Green;
            return h < 262f ? Skin.Blue : Skin.Plum;
        }

        /// <summary>A text colour as it reads on paper: greys become ink, colours keep their hue and grow dark.</summary>
        public static Color OnPaper(Color c)
        {
            Color.RGBToHSV(c, out float h, out float s, out float v);
            Color ink;
            if (s < .24f) ink = v is > .34f and < .78f ? InkSoft : Ink;
            else
            {
                float turn = h * 360f;
                if (turn is > 28f and < 72f) ink = InkGold;
                else ink = v < .42f ? c : Color.HSVToRGB(h, Mathf.Max(.68f, s), turn is >= 72f and < 175f ? .42f : .62f);
            }
            ink.a = c.a;
            return ink;
        }

        /// <summary>A text colour as it reads on wood, buttons and night.</summary>
        public static Color OnDark(Color c)
        {
            Color.RGBToHSV(c, out float h, out float s, out float v);
            Color light = s < .24f ? v is > .34f and < .78f ? CreamSoft : Cream : v < .34f ? Cream : Color.HSVToRGB(h, Mathf.Min(s, .52f), 1f);
            light.a = c.a;
            return light;
        }

        public static bool IsLight(Skin skin) => skin is Skin.Window or Skin.Card or Skin.CardOn or Skin.Well or Skin.Field or Skin.Line or Skin.Leaf or Skin.Cap;

        // ---- building ------------------------------------------------------------------------------------------------------------------

        public static Canvas Overlay(Transform parent, string name, int order)
        {
            var go = new GameObject(name, typeof(RectTransform));
            if (parent) go.transform.SetParent(parent, false);
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = order;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = .5f;
            go.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        public static RectTransform Node(Transform parent, string name)
        {
            var rt = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rt.SetParent(parent, false);
            return rt;
        }

        public static Image Box(Transform parent, string name, Color color)
        {
            var image = Node(parent, name).gameObject.AddComponent<Image>();
            image.color = color;
            return image;
        }

        public static Image Frame(Transform parent, string name, Skin skin)
        {
            Image image = Box(parent, name, Color.white);
            PixelUiLook.Put(image, skin);
            return image;
        }

        public static Image Icon(Transform parent, string name, Sprite sprite)
        {
            Image image = Box(parent, name, Color.white);
            image.sprite = sprite;
            image.preserveAspect = true;
            image.raycastTarget = false;
            image.enabled = sprite;
            return image;
        }

        public static Text Label(Transform parent, string name, string words, int size, Color color, TextAnchor align = TextAnchor.MiddleLeft, FontStyle style = FontStyle.Normal)
        {
            var text = Node(parent, name).gameObject.AddComponent<Text>();
            text.font = Font ? Font : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = size;
            text.fontStyle = Font ? FontStyle.Normal : style;
            text.color = color;
            text.alignment = align;
            text.text = words;
            text.raycastTarget = false;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            PixelUiInk.Keep(text);
            return text;
        }

        public static Button Press(Transform parent, string name, string label, Skin skin, int size = BodyText)
        {
            Image face = Frame(parent, name, skin);
            var button = face.gameObject.AddComponent<Button>();
            button.targetGraphic = face;
            PixelUiLook.Put(face, skin);
            Relax(button);
            Text text = Label(face.transform, "Label", label, size, Cream, TextAnchor.MiddleCenter);
            Stretch(text.rectTransform, 6f, 2f, 6f, 8f);
            PixelUiInk.Shade(text);
            return button;
        }

        /// <summary>Hover lifts the colour, a press darkens it.</summary>
        public static void Relax(Selectable control)
        {
            ColorBlock colors = control.colors;
            colors.normalColor = new Color(.93f, .93f, .93f);
            colors.highlightedColor = Color.white;
            colors.selectedColor = new Color(.96f, .96f, .96f);
            colors.pressedColor = new Color(.74f, .70f, .70f);
            colors.disabledColor = new Color(.86f, .84f, .84f, .9f);
            colors.fadeDuration = .06f;
            control.colors = colors;
        }

        public static void Stretch(RectTransform rt, float left = 0f, float top = 0f, float right = 0f, float bottom = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
        }

        /// <summary>Places a node by its top left corner, counted from the top left of its parent.</summary>
        public static RectTransform At(Component node, float x, float y, float w, float h)
        {
            var rt = (RectTransform)node.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(x, -y);
            rt.sizeDelta = new Vector2(w, h);
            return rt;
        }
    }
}
