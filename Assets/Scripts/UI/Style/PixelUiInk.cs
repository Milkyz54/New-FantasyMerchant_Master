using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// Writes a text in the pixel letters and in a colour that reads on what lies under it. The text keeps its own colour and words; only
    /// what is drawn changes. Works for both kinds of text the game uses.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PixelUiInk : BaseMeshEffect
    {
        public enum Ground { Open, Paper, Dark }

        private static readonly List<UIVertex> verts = new();
        private static readonly int[] Fallbacks = { 18, 16, 14, 12 };

        private Text text;
        private TMP_Text tmp;
        private Ground ground;
        private bool own, shade, cuts;
        private TextOverflowModes ends;
        private float wanted, dot, room, tall, drawnAt;
        private string words;

        public Ground On => ground;

        /// <summary>For a text that was made with the kit: it already has its letters and colour.</summary>
        public static void Keep(Text target)
        {
            PixelUiInk ink = On_(target);
            ink.own = true;
        }

        /// <summary>A dark edge under the letters, for words on buttons and wood.</summary>
        public static void Shade(Text target)
        {
            PixelUiInk ink = On_(target);
            ink.own = ink.shade = true;
            target.SetVerticesDirty();
        }

        private static PixelUiInk On_(Component target)
        {
            if (!target.TryGetComponent(out PixelUiInk ink)) ink = target.gameObject.AddComponent<PixelUiInk>();
            ink.text = target as Text;
            ink.tmp = target as TMP_Text;
            return ink;
        }

        internal static PixelUiInk Dress(Graphic target, Ground ground)
        {
            PixelUiInk ink = On_(target);
            if (ink.own) return ink;
            bool first = ink.wanted <= 0f;
            ink.shade = ground != Ground.Paper;
            if (first)
            {
                foreach (Shadow old in target.GetComponents<Shadow>()) old.enabled = false;      // the kit draws its own edge
                if (ink.text)
                {
                    ink.wanted = ink.text.fontSize;
                    ink.cuts = ink.text.verticalOverflow == VerticalWrapMode.Truncate;
                    if (PixelUi.Font)
                    {
                        ink.text.font = PixelUi.Font;
                        ink.text.fontStyle = FontStyle.Normal;
                    }
                }
                else if (ink.tmp)
                {
                    ink.wanted = ink.tmp.fontSize;
                    ink.ends = ink.tmp.overflowMode;
                    ink.cuts = ink.ends is TextOverflowModes.Truncate or TextOverflowModes.Ellipsis;
                    if (PixelUi.TmpFont)
                    {
                        ink.tmp.font = PixelUi.TmpFont;
                        ink.tmp.fontStyle = FontStyles.Normal;
                        ink.tmp.characterSpacing = 0f;
                    }
                    ink.tmp.OnPreRenderText -= ink.Recolour;
                    ink.tmp.OnPreRenderText += ink.Recolour;
                }
            }
            if (first || ink.ground != ground)
            {
                ink.ground = ground;
                target.SetAllDirty();
            }
            return ink;
        }

        protected override void OnDestroy()
        {
            if (tmp) tmp.OnPreRenderText -= Recolour;
            base.OnDestroy();
        }

        /// <summary>Called every frame by the dresser; picks the letter size again when the words or the room for them changed.</summary>
        internal bool Check()
        {
            if (!text && !tmp) return false;
            Graphic g = text ? text : tmp;
            if (!g.isActiveAndEnabled || !g.canvas) return true;
            float scale = g.canvas.rootCanvas.scaleFactor;
            if (Mathf.Abs(scale - drawnAt) > .001f)
            {
                drawnAt = scale;                                                                // letters are drawn for one screen size; another needs new ones
                g.SetAllDirty();
            }
            if (own || wanted <= 0f) return true;
            string now = GameLanguage.Drawn(text ? text.text : tmp.text);
            Rect r = g.rectTransform.rect;
            float d = PixelUi.Dot(g.canvas);
            if (ReferenceEquals(now, words) && Mathf.Abs(r.width - room) < .5f && Mathf.Abs(r.height - tall) < .5f && Mathf.Abs(d - dot) < .001f) return true;
            words = now;
            room = r.width;
            tall = r.height;
            dot = d;
            Fit(g.canvas);
            return true;
        }

        private void Fit(Canvas canvas)
        {
            if (text && text.resizeTextForBestFit || tmp && tmp.enableAutoSizing) return;
            float best = PixelUi.TextSize(canvas, wanted);
            bool freeWide = Free(true), freeTall = Free(false);
            float size = best;
            bool whole = Fits(size, freeWide, freeTall);
            if (!whole)
            {
                size = 0f;
                for (float s = best - dot * 5f; s >= dot * 10f - .01f && size <= 0f; s -= dot * 5f) if (Fits(s, freeWide, freeTall)) size = s;
                for (int i = 0; i < Fallbacks.Length && size <= 0f; i++) if (Fallbacks[i] * dot * .5f < best && Fits(Fallbacks[i] * dot * .5f, freeWide, freeTall)) size = Fallbacks[i] * dot * .5f;
                whole = size > 0f;
                if (!whole) size = Mathf.Min(best, Mathf.Max(wanted, dot * 6f));                         // it never fitted; stay near the size it was drawn for
            }
            if (text) { int full = Mathf.Max(1, Mathf.RoundToInt(size)); if (text.fontSize != full) text.fontSize = full; }
            else if (Mathf.Abs(tmp.fontSize - size) > .05f) tmp.fontSize = size;
            // Letters that fit may stand a hair higher than their label. Labels that cut would leave out the whole line then, and a button had no words.
            if (!cuts) return;
            if (text) text.verticalOverflow = whole ? VerticalWrapMode.Overflow : VerticalWrapMode.Truncate;
            else if (whole || GameLanguage.Plain) tmp.overflowMode = whole ? TextOverflowModes.Overflow : ends;
        }

        // Room that follows the text itself cannot be too small for it.
        private bool Free(bool wide)
        {
            Component me = text ? text : tmp;
            if (me.TryGetComponent(out ContentSizeFitter fit) && (wide ? fit.horizontalFit : fit.verticalFit) != ContentSizeFitter.FitMode.Unconstrained) return true;
            Transform over = me.transform.parent;
            return over && over.TryGetComponent(out HorizontalOrVerticalLayoutGroup row) && (wide ? row.childControlWidth && row is HorizontalLayoutGroup : row.childControlHeight);
        }

        private bool Fits(float size, bool freeWide, bool freeTall)
        {
            if (string.IsNullOrEmpty(words) || room < 2f) return true;
            float w, h;
            bool wrap;
            if (text)
            {
                wrap = text.horizontalOverflow == HorizontalWrapMode.Wrap;
                TextGenerationSettings set = text.GetGenerationSettings(new Vector2(room, 0f));
                set.fontSize = Mathf.Max(1, Mathf.RoundToInt(size));
                set.horizontalOverflow = wrap ? HorizontalWrapMode.Wrap : HorizontalWrapMode.Overflow;
                set.verticalOverflow = VerticalWrapMode.Overflow;
                set.updateBounds = false;
                set.lineSpacing *= LanguageText.LineSpacing;
                w = text.cachedTextGeneratorForLayout.GetPreferredWidth(words, set) / text.pixelsPerUnit;
                h = text.cachedTextGeneratorForLayout.GetPreferredHeight(wrap ? LanguageLines.Broken(words, set, room, text.cachedTextGeneratorForLayout) : words, set) / text.pixelsPerUnit;
            }
            else
            {
                wrap = tmp.textWrappingMode != TextWrappingModes.NoWrap;
                float was = tmp.fontSize;
                tmp.fontSize = size;
                Vector2 need = tmp.GetPreferredValues(words, wrap ? room : 100000f, 100000f);
                tmp.fontSize = was;
                w = need.x;
                h = need.y;
            }
            if (!freeTall && h > tall + size * .35f && h > size * 1.6f) return false;
            return freeWide || wrap && h > size * 1.6f || w <= room + 1f;
        }

        private Color Tone(Color c) => own ? c : ground switch { Ground.Paper => PixelUi.OnPaper(c), Ground.Dark => PixelUi.OnDark(c), _ => c };

        public override void ModifyMesh(VertexHelper vh)
        {
            if (!IsActive() || !text || own && !shade) return;
            verts.Clear();
            vh.GetUIVertexStream(verts);
            int n = verts.Count;
            Color32 last = default, turned = default;
            for (int i = 0; i < n; i++)
            {
                UIVertex v = verts[i];
                if (i == 0 || !Same(v.color, last)) { last = v.color; turned = Tone(v.color); }
                v.color = turned;
                verts[i] = v;
            }
            if (shade)
            {
                float drop = PixelUi.Dot(text.canvas);
                verts.AddRange(verts);
                for (int i = 0; i < n; i++)
                {
                    UIVertex v = verts[i];
                    v.position.y -= drop;
                    v.color = new Color32(28, 14, 16, (byte)(v.color.a * .72f));
                    verts[i] = v;
                }
            }
            vh.Clear();
            vh.AddUIVertexTriangleStream(verts);
        }

        private static bool Same(Color32 a, Color32 b) => a.r == b.r && a.g == b.g && a.b == b.b && a.a == b.a;

        private void Recolour(TMP_TextInfo info)
        {
            if (own || ground == Ground.Open || info?.meshInfo == null) return;
            for (int m = 0; m < info.materialCount && m < info.meshInfo.Length; m++)
            {
                Color32[] cols = info.meshInfo[m].colors32;
                if (cols == null) continue;
                Color32 last = default, turned = default;
                for (int i = 0; i < info.meshInfo[m].vertexCount && i < cols.Length; i++)
                {
                    if (i == 0 || !Same(cols[i], last)) { last = cols[i]; turned = Tone(cols[i]); }
                    cols[i] = turned;
                }
            }
        }
    }
}
