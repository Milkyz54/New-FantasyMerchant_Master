using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// Draws the words of one text in the chosen language. The text goes on holding its English words, so whoever wrote them or reads them notices nothing;
    /// only its letters are laid out anew, in smaller ones where the other words need more room than the label has. Hung on by <see cref="LanguageSweep"/>
    /// and taken off again when English is chosen.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class LanguageText : BaseMeshEffect, ILayoutElement
    {
        private sealed class Teller : ITextPreprocessor
        {
            private readonly LanguageText of;
            public Teller(LanguageText of) => this.of = of;
            public string PreprocessText(string words) => of ? of.Told(words) : words;
        }

        private const float Smallest = .55f, Close = 1f, Dots = 10f;
        private const int Least = 11;

        private static readonly UIVertex[] corners = new UIVertex[4];
        private static TextGenerator rule;

        private Text text;
        private TMP_Text rich;
        private Font usual;
        private TextOverflowModes ends;
        private TextGenerator pen, scale;
        private bool busy;
        private string fitted, laid;
        private Vector2 fittedIn;
        private int fittedFrom, fittedTo;
        private float air = 1f;

        /// <summary>Thai needs more air between its lines for what stands above and below the letters.</summary>
        public static float LineSpacing => GameLanguage.Code switch { GameLanguage.Thai => 1.3f, "zh-Hans" or "zh-Hant" or "ja" or "ko" => 1.1f, _ => 1f };

        /// <summary>
        /// Chinese, Japanese and Korean signs fill the whole line from top to bottom, and Thai letters carry marks above and below; Latin letters fill two
        /// thirds of it. For whoever sets large words close together.
        /// </summary>
        public static bool Tall => GameLanguage.Code is "zh-Hans" or "zh-Hant" or "ja" or "ko" or "th";

        internal static void Put(Graphic on)
        {
            if (!on.TryGetComponent(out LanguageText mine)) mine = on.gameObject.AddComponent<LanguageText>();
            if (mine.text || mine.rich) return;
            mine.text = on as Text;
            mine.rich = on as TMP_Text;
            if (mine.text) mine.usual = mine.text.font;
            if (mine.rich) mine.ends = mine.rich.overflowMode;
            mine.Again();
        }

        /// <summary>The words have changed although the text has not.</summary>
        internal void Again()
        {
            fitted = null;
            if (text)
            {
                if (PixelUi.Font && text.font != PixelUi.Font) text.font = PixelUi.Font;               // only this font has the letters and their signs
                text.SetAllDirty();
            }
            if (!rich) return;
            rich.textPreprocessor ??= new Teller(this);
            if (ends is TextOverflowModes.Truncate or TextOverflowModes.Ellipsis) rich.overflowMode = TextOverflowModes.Overflow;       // letters of other fonts stand higher; the whole line would be left out
            rich.havePropertiesChanged = true;
            rich.SetAllDirty();
        }

        internal void Undo()
        {
            if (text)
            {
                if (usual && !TryGetComponent(out PixelUiInk _)) text.font = usual;
                text.SetAllDirty();
            }
            if (rich)
            {
                rich.textPreprocessor = null;
                rich.overflowMode = ends;
                rich.havePropertiesChanged = true;
                rich.SetAllDirty();
            }
            enabled = false;
            Destroy(this);
        }

        // ---- drawing -------------------------------------------------------------------------------------------------------------------------

        public override void ModifyMesh(VertexHelper vh)
        {
            if (!IsActive() || !text || busy || !GameLanguage.NeedsRedraw || !text.font) return;
            string words = GameLanguage.Drawn(text.text);
            if (words == text.text) return;                                                             // names and numbers are right as they are
            busy = true;
            pen ??= new TextGenerator();
            Vector2 room = text.rectTransform.rect.size;
            TextGenerationSettings set = Settings(text, room);
            set.fontSize = Size(words, room);
            set.lineSpacing *= air / LineSpacing;
            pen.Invalidate();                                                                           // the sheet of letters may have been laid out anew since
            pen.PopulateWithErrors(laid, set, gameObject);                                              // if it is now, other texts are drawn in between, with the same vh
            Lay(vh, text.alignment is TextAnchor.LowerLeft or TextAnchor.LowerCenter or TextAnchor.LowerRight ? 0f : LanguageScript.Down(laid) * set.fontSize / Dots);
            busy = false;
            List<Component> effects = ListPool<Component>.Get();
            GetComponents(typeof(IMeshModifier), effects);
            foreach (Component effect in effects)                                                       // those before this one have done their work on the English letters
            {
                if (ReferenceEquals(effect, this)) break;
                ((IMeshModifier)effect).ModifyMesh(vh);
            }
            ListPool<Component>.Release(effects);
        }

        // The same steps as Text.OnPopulateMesh.
        private void Lay(VertexHelper vh, float down)
        {
            vh.Clear();
            IList<UIVertex> verts = pen.verts;
            if (verts.Count == 0) return;
            float unit = 1f / text.pixelsPerUnit;
            Vector2 at = (Vector2)verts[0].position * unit, aside = text.PixelAdjustPoint(at) - at;
            for (int i = 0; i < verts.Count; i++)
            {
                UIVertex v = verts[i];
                v.position *= unit;
                v.position.x += aside.x;
                v.position.y += aside.y - down;
                corners[i & 3] = v;
                if ((i & 3) == 3) vh.AddUIVertexQuad(corners);
            }
        }

        /// <summary>How the text is laid out in the chosen language; in English as it lays itself out.</summary>
        internal static TextGenerationSettings Settings(Text text, Vector2 room)
        {
            TextGenerationSettings set = text.GetGenerationSettings(room);
            if (GameLanguage.Plain) return set;
            if (PixelUi.Font) set.font = PixelUi.Font;
            set.lineSpacing *= LineSpacing;
            set.verticalOverflow = VerticalWrapMode.Overflow;                                           // a last line that is a little too low is not left out
            set.resizeTextForBestFit = false;                                                           // the size is found below
            return set;
        }

        /// <summary>The words as they are drawn in a text of this width, with the ends of their lines, and how they are laid out.</summary>
        internal static string Laid(Text of, string english, float wide, out TextGenerationSettings set)
        {
            set = Settings(of, new Vector2(wide, 0f));
            string words = GameLanguage.Drawn(english);
            return GameLanguage.Plain || of.horizontalOverflow != HorizontalWrapMode.Wrap ? words : LanguageLines.Broken(words, set, wide, rule ??= new TextGenerator());
        }

        /// <summary>The largest letters, up to the usual ones, at which the words have room in the label, or in what the English ones take if that is more.</summary>
        private int Size(string words, Vector2 room)
        {
            bool free = text.resizeTextForBestFit, wraps = text.horizontalOverflow == HorizontalWrapMode.Wrap;
            int size = free ? text.resizeTextMaxSize : text.fontSize;
            if (Known(words, room, size)) return fittedTo;
            if (room.x < 2f)
            {
                fitted = null;
                laid = words;
                air = LineSpacing;
                return size;
            }
            TextGenerationSettings set = Settings(text, Vector2.zero);
            set.fontSize = size;
            return Fit(words, room, set, text.pixelsPerUnit, wraps, free || wraps ? 0f : text.preferredWidth, free ? 0f : text.preferredHeight, free ? text.resizeTextMinSize : 0);
        }

        private bool Known(string words, Vector2 room, int size) => fitted == words && fittedFrom == size && (fittedIn - room).sqrMagnitude < .25f;

        // First the lines move closer together, then the letters become smaller.
        private int Fit(string words, Vector2 room, TextGenerationSettings set, float perUnit, bool wraps, float usualWidth, float usualHeight, int smallest = 0)
        {
            scale ??= new TextGenerator();
            scale.Invalidate();
            int size = set.fontSize, least = Mathf.Min(size, smallest > 0 ? smallest : Mathf.Max(Least, Mathf.RoundToInt(size * Smallest))), now = size;
            float wide = Mathf.Max(room.x, usualWidth) + 1f, tall = Mathf.Max(room.y, usualHeight) + size * .12f, usualAir = set.lineSpacing / LineSpacing;
            string longest = wraps ? Longest(words) : words;
            for (; ; now--)
            {
                set.fontSize = now;
                set.generationExtents = Vector2.zero;
                air = Close;
                if (now > least && scale.GetPreferredWidth(longest, set) / perUnit > wide) continue;
                laid = wraps ? LanguageLines.Broken(words, set, room.x, scale) : words;
                set.generationExtents = new Vector2(wraps ? room.x : 0f, 0f);
                for (air = LineSpacing; ; air = Mathf.Max(Close, air - .1f))
                {
                    set.lineSpacing = usualAir * air;
                    if (air <= Close || scale.GetPreferredHeight(laid, set) / perUnit <= tall) break;
                }
                if (now <= least || air > Close || scale.GetPreferredHeight(laid, set) / perUnit <= tall) break;
            }
            fitted = words;
            fittedIn = room;
            fittedFrom = size;
            return fittedTo = now;
        }

        // ---- the other kind of text ------------------------------------------------------------------------------------------------------------

        // It lays itself out, so it is only told how large and how far apart: with tags of its own in front of the words.
        private string Told(string english)
        {
            string words = GameLanguage.Drawn(english);
            if (words == english || !rich || !rich.richText || !PixelUi.Font) return words;
            int size = Mathf.RoundToInt(rich.fontSize);
            Vector4 edge = rich.margin;
            Vector2 room = rich.rectTransform.rect.size - new Vector2(edge.x + edge.z, edge.y + edge.w);
            string plain = Untagged(words);
            if (!Known(plain, room, size))
            {
                var set = new TextGenerationSettings
                {
                    font = PixelUi.Font, fontSize = size, fontStyle = FontStyle.Normal, scaleFactor = 1f, lineSpacing = LineSpacing, color = Color.white, pivot = new Vector2(.5f, .5f),
                    horizontalOverflow = HorizontalWrapMode.Wrap, verticalOverflow = VerticalWrapMode.Overflow, generateOutOfBounds = true,
                };
                air = LineSpacing;
                if (rich.enableAutoSizing || room.x < 2f || Follows())
                {
                    fitted = plain;
                    fittedIn = room;
                    fittedFrom = fittedTo = size;
                }
                else
                {
                    bool wraps = rich.textWrappingMode != TextWrappingModes.NoWrap;
                    string was = Untagged(english);
                    scale ??= new TextGenerator();
                    TextGenerationSettings before = set;
                    before.lineSpacing = 1f;
                    float usualWidth = wraps ? 0f : scale.GetPreferredWidth(was, before);
                    before.generationExtents = new Vector2(wraps ? room.x : 0f, 0f);
                    Fit(plain, room, set, 1f, wraps, usualWidth, scale.GetPreferredHeight(was, before));
                }
            }
            if (GameLanguage.Code == "ko") words = LanguageScript.Unbroken(words);
            if (fittedTo < size) words = "<size=" + fittedTo + ">" + words;
            return air > Close && words.IndexOf('\n') >= 0 || air > Close && rich.textWrappingMode != TextWrappingModes.NoWrap ? "<line-height=" + Mathf.RoundToInt(air * 100f) + "%>" + words : words;
        }

        /// <summary>Its label takes the size of the words, so there is always room.</summary>
        private bool Follows() => TryGetComponent(out ContentSizeFitter own) && own.isActiveAndEnabled || transform.parent && transform.parent.TryGetComponent(out HorizontalOrVerticalLayoutGroup row) && row.isActiveAndEnabled && row.childControlWidth && row.childControlHeight;

        private static string Untagged(string s)
        {
            if (s.IndexOf('<') < 0) return s;
            var all = new System.Text.StringBuilder(s.Length);
            for (int i = 0; i < s.Length;)
            {
                int end = LanguageScript.TagEnd(s, i);
                if (end > i) i = end;
                else all.Append(s[i++]);
            }
            return all.ToString();
        }

        private static string Longest(string words)
        {
            int from = 0, best = 0, length = 0;
            for (int i = 0; i <= words.Length; i++)
            {
                if (i < words.Length && !char.IsWhiteSpace(words[i]) && words[i] != LanguageScript.Joint) continue;
                if (i - from > length)
                {
                    best = from;
                    length = i - from;
                }
                from = i + 1;
            }
            return words.Substring(best, length);
        }

        // ---- room ----------------------------------------------------------------------------------------------------------------------------

        /// <summary>How wide the words of a text are as they are drawn, in one line. For whoever cuts something to their length.</summary>
        public static float Wide(Text of)
        {
            if (GameLanguage.Plain) return of.preferredWidth;
            rule ??= new TextGenerator();
            return rule.GetPreferredWidth(GameLanguage.Drawn(of.text), Settings(of, Vector2.zero)) / of.pixelsPerUnit;
        }

        /// <summary>How high they are in the width the text has.</summary>
        public static float High(Text of)
        {
            if (GameLanguage.Plain) return of.preferredHeight;
            rule ??= new TextGenerator();
            string words = Laid(of, of.text, of.GetPixelAdjustedRect().size.x, out TextGenerationSettings set);
            return rule.GetPreferredHeight(words, set) / of.pixelsPerUnit;
        }

        /// <summary>How many Latin letters take as much room as these words, as they are drawn.</summary>
        public static int Letters(string words)
        {
            if (GameLanguage.Plain) return words.Length;
            int all = 0;
            foreach (char c in GameLanguage.Drawn(words)) if (c != LanguageScript.Joint && !LanguageScript.Leans(c)) all += c is >= '\u2e80' and <= '\uffef' && c is not (>= '\ue000' and <= '\uf8ff') ? 2 : 1;
            return all;
        }

        /// <summary>Other fonts are asked from now on, so what was measured is void.</summary>
        internal static void Forget() => rule = null;

        private bool Asks(bool across) => text && isActiveAndEnabled && !GameLanguage.Plain && !(TryGetComponent(out LayoutElement given) && given.isActiveAndEnabled && (across ? given.preferredWidth : given.preferredHeight) >= 0f);

        public float preferredWidth => Asks(true) ? Wide(text) : -1f;
        public float preferredHeight => Asks(false) ? High(text) : -1f;
        public float minWidth => -1f;
        public float minHeight => -1f;
        public float flexibleWidth => -1f;
        public float flexibleHeight => -1f;
        public int layoutPriority => 1;                                                                 // before the text's own wishes
        public void CalculateLayoutInputHorizontal() { }
        public void CalculateLayoutInputVertical() { }
    }
}
