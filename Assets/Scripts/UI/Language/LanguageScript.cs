using System.Text;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// How the letters of a script stand together. Thai vowels and tones have no place of their own: they stand above or below a letter, higher on top of
    /// another sign and a little to the left on a letter with a tall stem or a tail. The font has a drawing for each of these places (Doc/Dev/PixelArt/letters.py)
    /// under the private codes from F700 on, and here the right one is chosen. Chinese and Japanese may be broken almost anywhere, which is marked with
    /// blanks that have no width; in Thai these marks stand in the tables, where a word ends.
    /// </summary>
    internal static class LanguageScript
    {
        public const char Joint = '\u200b';
        private static readonly string Over = new(new[] { '\u0e31', '\u0e34', '\u0e35', '\u0e36', '\u0e37', '\u0e47', '\u0e4c', '\u0e4d' }), Tone = new(new[] { '\u0e48', '\u0e49', '\u0e4a', '\u0e4b' });
        private static readonly string Under = new(new[] { '\u0e38', '\u0e39', '\u0e3a' });
        private static readonly string Tall = new(new[] { '\u0e1b', '\u0e1d', '\u0e1f', '\u0e0a', '\u0e0b', '\u0e28', '\u0e2a', '\u0e2c', '\u0e2e' });          // three stems, then six tails: hidden under a sign, they would be read as other letters
        private const char Silent = '\u0e4c', Am = '\u0e33';
        private const int OverTall = 0xF700, ToneTall = 0xF710, ToneHigh = 0xF720, SilentHigh = 0xF724, ToneHighTall = 0xF730, SilentHighTall = 0xF734, ToneOnRing = 0xF740, Last = 0xF74F;
        private const string NoStart = "、。，．：；？！…‥」』）】〕》〉々％〜～%,.!?:;)]}’”", NoEnd = "「『（【〔《〈([{‘“$#+−";
        private static readonly string[] Tags = { "color", "b", "i", "size", "material", "quad", "s", "u", "sup", "sub", "alpha", "mark", "sprite", "line-height", "cspace", "nobr" };
        private static readonly StringBuilder build = new();

        public static string Set(string words, string code) => string.IsNullOrEmpty(words) ? words : code == GameLanguage.Thai ? Place(words) : code is "zh-Hans" or "zh-Hant" or "ja" ? Loosen(words) : words;

        /// <summary>A sign that leans on the letter before it: the two are never drawn apart.</summary>
        public static bool Leans(char c) => c is > '\u0e30' and < '\u0e32' or > '\u0e33' and < '\u0e3b' or > '\u0e46' and < '\u0e4f' or >= (char)OverTall and <= (char)Last || char.IsLowSurrogate(c);

        /// <summary>Where the tag that begins here ends, or here if none does: &lt;color=#fff&gt;, &lt;/b&gt;, &lt;#ff0&gt;.</summary>
        public static int TagEnd(string s, int at)
        {
            if (s[at] != '<') return at;
            int shut = s.IndexOf('>', at);
            if (shut < 0 || shut - at > 60) return at;
            int from = at + 1;
            if (from < shut && s[from] == '/') from++;
            if (from < shut && s[from] == '#') return shut + 1;
            foreach (string tag in Tags)
            {
                int end = from + tag.Length;
                if (end <= shut && string.CompareOrdinal(s, from, tag, 0, tag.Length) == 0 && s[end] is '>' or '=' or ' ' or '/') return shut + 1;
            }
            return at;
        }

        /// <summary>How many dots a Thai line stands lower to be in the middle of its label, as Latin letters are: signs above it press it down, one below holds it up.</summary>
        public static int Down(string words)
        {
            int last = words.LastIndexOf('\n') + 1, over = 0, under = 0;
            bool any = false, first = true;
            for (int i = 0; i < words.Length; i++)
            {
                char c = words[i];
                if (c == '\n') first = false;
                any |= c is >= '\u0e01' and <= '\u0e4f';
                if (first) over = Mathf.Max(over, c is >= (char)ToneHigh and <= (char)Last ? 2 : Over.IndexOf(c) >= 0 || Tone.IndexOf(c) >= 0 || c is >= (char)OverTall and < (char)ToneHigh ? 1 : 0);
                if (i >= last && Under.IndexOf(c) >= 0) under = 1;
            }
            return !any ? 0 : Mathf.Max(1, over) - under;
        }

        private static string Place(string s)
        {
            bool any = false;
            for (int i = 0; i < s.Length && !any; i++) any = Leans(s[i]);
            if (!any) return s;
            build.Clear();
            for (int i = 0; i < s.Length;)
            {
                char letter = s[i++];
                build.Append(letter);
                if (letter is < 'ก' or > 'ฮ') continue;
                int end = i;
                bool roof = false, tall = Tall.IndexOf(letter) >= 0;
                for (; end < s.Length && (Over.IndexOf(s[end]) >= 0 || Tone.IndexOf(s[end]) >= 0 || Under.IndexOf(s[end]) >= 0); end++) roof |= Over.IndexOf(s[end]) >= 0 && s[end] != Silent;
                bool ring = end < s.Length && s[end] == Am;
                for (; i < end; i++)
                {
                    char sign = s[i];
                    int over = Over.IndexOf(sign), tone = Tone.IndexOf(sign);
                    if (sign == Silent && roof) build.Append((char)(tall ? SilentHighTall : SilentHigh));
                    else if (over >= 0) build.Append(tall ? (char)(OverTall + over) : sign);
                    else if (tone >= 0) build.Append(ring ? (char)(ToneOnRing + tone) : roof ? (char)((tall ? ToneHighTall : ToneHigh) + tone) : tall ? (char)(ToneTall + tone) : sign);
                    else build.Append(sign);
                }
            }
            return build.ToString();
        }

        /// <summary>Korean words for the kind of text that would cut them at any syllable: each one is told to stay whole.</summary>
        public static string Unbroken(string s)
        {
            build.Clear();
            for (int i = 0; i < s.Length;)
            {
                int end = i;
                bool any = false;
                while (end < s.Length && !char.IsWhiteSpace(s[end]))
                {
                    int tag = TagEnd(s, end);
                    if (tag == end) any |= s[end++] is >= '\uac00' and <= '\ud7a3';
                    else end = tag;
                }
                if (any) build.Append("<nobr>").Append(s, i, end - i).Append("</nobr>");
                else build.Append(s, i, end - i);
                if (end < s.Length) build.Append(s[end++]);
                i = end;
            }
            return build.ToString();
        }

        private static string Loosen(string s)
        {
            bool any = false;
            for (int i = 0; i < s.Length && !any; i++) any = Broad(s[i]);
            if (!any) return s;
            build.Clear();
            for (int i = 0; i < s.Length;)
            {
                int tag = TagEnd(s, i);
                if (tag > i)
                {
                    build.Append(s, i, tag - i);
                    i = tag;
                    continue;
                }
                char a = s[i++];
                build.Append(a);
                if (i >= s.Length) break;
                char b = s[i];
                if ((Broad(a) || Broad(b)) && a != Joint && b != Joint && b != '<' && !char.IsWhiteSpace(a) && !char.IsWhiteSpace(b) && NoStart.IndexOf(b) < 0 && !Small(b) && NoEnd.IndexOf(a) < 0) build.Append(Joint);
            }
            return build.ToString();
        }

        private static bool Broad(char c) => c is >= '\u2e80' and <= '\u9fff' or >= '\uf900' and <= '\ufaff' or >= '\uff00' and <= '\uffef';

        /// <summary>The small kana, the dot in the middle and the long stroke belong to the sign before them: no line begins with one.</summary>
        private static bool Small(char c)
        {
            if (c is '\u30fb' or '\u30fc') return true;
            if (c is >= '\u30a1' and <= '\u30ee') c -= (char)0x60;                                       // katakana: the same signs as hiragana, 0x60 further on
            return c is '\u3041' or '\u3043' or '\u3045' or '\u3047' or '\u3049' or '\u3063' or '\u3083' or '\u3085' or '\u3087' or '\u308e';
        }
    }
}
