using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// The words of the game in one other language, read from the tables in Resources/Languages (a column for each language). Most texts are put together
    /// while the game runs, so a row may have places, {0} and {1}, for what changes: "Sold {0} x{1} for {2} gold". What stands in a place is looked up as
    /// well. What no row knows as a whole is taken apart at its lines, tags and stops, and what is unknown then stays English.
    /// </summary>
    public sealed class LanguageBook
    {
        public const string Folder = "Languages";
        /// <summary>The rest of a line that is written letter by letter is there already, only clear.</summary>
        private const string Clear = "<color=#00000000>", End = "</color>";
        private const char Number = '\u0001';
        private const int Deepest = 6, Most = 4000;

        private sealed class Row
        {
            public string English, Other;
            public string[] Around;                     // the words around the places, one more than there are places
            public int[] Places;                        // which place comes after each of them; -1 is a number the row names itself
            public string[] Named;                      // that number
            public int Own;                             // how many letters are its own
        }

        private readonly struct Said
        {
            public readonly string Words;
            public readonly int Left;                   // letters no row knew

            public Said(string words, int left)
            {
                Words = words;
                Left = left;
            }
        }

        private static readonly string[] Joints = { " · ", " — ", " – ", " | ", "   ", "  ", " → ", " / ", ": ", "; ", ". ", "! ", "? ", "… ", " + ", " & ", ", ", " - " };

        private readonly Dictionary<string, Row> whole = new(StringComparer.Ordinal), anyCase = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, List<Row>> byShape = new(StringComparer.OrdinalIgnoreCase);
        private readonly List<Row> moulds = new();
        private readonly Dictionary<string, (Said said, int deep)> pieces = new(StringComparer.Ordinal);
        private readonly Dictionary<string, string> drawn = new(StringComparer.Ordinal);
        private readonly HashSet<string> given = new(StringComparer.Ordinal);
        private readonly List<string> numbers = new();
        private readonly StringBuilder build = new();

        /// <summary>Which language it is, as at the head of its column.</summary>
        public readonly string Code;
        /// <summary>Texts of which some words were not in any table. Only the editor writes them down.</summary>
        public readonly HashSet<string> Missing = new(StringComparer.Ordinal);

        private readonly bool wide;                     // Chinese and Japanese have no blanks between words and stops of their own

        private LanguageBook(string code)
        {
            Code = code;
            wide = code.StartsWith("zh") || code == "ja";
        }

        public int Count => whole.Count;

        public static LanguageBook Read(string code)
        {
            var book = new LanguageBook(code);
            foreach (TextAsset table in Resources.LoadAll<TextAsset>(Folder))
            {
                List<string[]> rows = Cells(table.text);
                int column = rows.Count == 0 ? -1 : Array.IndexOf(rows[0], code);
                if (column < 1) continue;
                for (int i = 1; i < rows.Count; i++) if (rows[i].Length > column && rows[i][0].Length > 0 && rows[i][column].Length > 0) book.Add(rows[i][0], rows[i][column]);
            }
            book.moulds.Sort((a, b) => b.Own.CompareTo(a.Own));
            return book;
        }

        /// <summary>One row of one table in every language, by the heads of the columns. Empty if there is no such row.</summary>
        public static Dictionary<string, string> Across(string table, string english)
        {
            var said = new Dictionary<string, string>(StringComparer.Ordinal);
            TextAsset words = Resources.Load<TextAsset>(Folder + "/" + table);
            if (!words) return said;
            List<string[]> rows = Cells(words.text);
            string[] row = rows.Find(r => r[0] == english);
            for (int i = 0; row != null && i < row.Length && i < rows[0].Length; i++) said[rows[0][i]] = row[i];
            return said;
        }

        /// <summary>A table as spreadsheets write it: commas between the cells, quotes around a cell that has commas, quotes or lines of its own.</summary>
        public static List<string[]> Cells(string table)
        {
            var rows = new List<string[]>();
            var row = new List<string>();
            var cell = new StringBuilder();
            bool quoted = false;
            for (int i = table.Length > 0 && table[0] == '\ufeff' ? 1 : 0; i < table.Length; i++)
            {
                char c = table[i];
                if (c == '\r') continue;                                                                // git puts one before every line end on Windows, inside the cells as well
                if (quoted)
                {
                    if (c != '"') cell.Append(c);
                    else if (i + 1 < table.Length && table[i + 1] == '"') { cell.Append('"'); i++; }
                    else quoted = false;
                }
                else if (c == '"') quoted = true;
                else if (c == ',') { row.Add(cell.ToString()); cell.Clear(); }
                else if (c == '\n')
                {
                    row.Add(cell.ToString());
                    cell.Clear();
                    if (row.Count > 1 || row[0].Length > 0) rows.Add(row.ToArray());
                    row.Clear();
                }
                else cell.Append(c);
            }
            if (cell.Length > 0 || row.Count > 0) { row.Add(cell.ToString()); rows.Add(row.ToArray()); }
            return rows;
        }

        private void Add(string english, string other)
        {
            var row = new Row { English = english, Other = other };
            whole[english] = row;
            if (!anyCase.ContainsKey(english)) anyCase[english] = row;
            Cut(row);
            if (row.Places.Length == 0) return;
            string shape = string.Join(Number.ToString(), row.Around);
            if (!byShape.TryGetValue(shape, out List<Row> same)) byShape[shape] = same = new List<Row>();
            same.Add(row);
            if (Array.IndexOf(row.Places, -1) < 0) moulds.Add(row);
        }

        // "Sold {0} x{1}" is "Sold ", " x" and nothing around the places 0 and 1. A number that stands in the row itself counts as a place, too.
        private void Cut(Row row)
        {
            var around = new List<string>();
            var places = new List<int>();
            var named = new List<string>();
            string s = row.English;
            int from = 0;
            for (int i = 0; i < s.Length;)
            {
                int end;
                if (s[i] == '{' && i + 2 < s.Length && char.IsDigit(s[i + 1]) && s[i + 2] == '}')
                {
                    around.Add(s.Substring(from, i - from));
                    places.Add(s[i + 1] - '0');
                    named.Add(null);
                    from = i += 3;
                }
                else if ((end = NumberEnd(s, i)) > i)
                {
                    around.Add(s.Substring(from, i - from));
                    places.Add(-1);
                    named.Add(s.Substring(i, end - i));
                    from = i = end;
                }
                else i++;
            }
            around.Add(s.Substring(from));
            row.Around = around.ToArray();
            row.Places = places.ToArray();
            row.Named = named.ToArray();
            foreach (string part in around) row.Own += Letters(part) * 2 + part.Trim().Length;
        }

        /// <summary>Where the number that begins here ends: "1,250", "2.5" and "07:30" are one number.</summary>
        private static int NumberEnd(string s, int at)
        {
            if (!char.IsDigit(s[at])) return at;
            int end = at + 1;
            while (end < s.Length && (char.IsDigit(s[end]) || s[end] is ',' or '.' or ':' && end + 1 < s.Length && char.IsDigit(s[end + 1]))) end++;
            return end;
        }

        // ---- looking up ----------------------------------------------------------------------------------------------------------------------

        public string Say(string english)
        {
            if (string.IsNullOrEmpty(english) || Mine(english)) return english;
            if (pieces.Count > Most) pieces.Clear();
            Said said = Look(english, 0);
#if UNITY_EDITOR
            if (said.Left > 0) Missing.Add(english);
#endif
            return said.Words;
        }

        /// <summary>These words came out of this book before, and are no English ones as well: a boat is "Boot" in German, but a boot is not.</summary>
        private bool Mine(string words) => given.Contains(words) && !whole.ContainsKey(words);

        public string Drawn(string english)
        {
            if (string.IsNullOrEmpty(english)) return english;
            if (drawn.TryGetValue(english, out string known)) return known;
            if (Mine(english)) return english;
            int cut = english.IndexOf(Clear, StringComparison.Ordinal);
            if (cut >= 0 && english.EndsWith(End, StringComparison.Ordinal)) return Partly(english, cut);
            string shown = LanguageScript.Set(Say(english), Code);
            if (drawn.Count > Most)
            {
                drawn.Clear();
                given.Clear();
            }
            given.Add(shown);
            return drawn[english] = shown;
        }

        // So much of the English line is written; the same share of the other one is.
        private string Partly(string english, int cut)
        {
            string all = english.Substring(0, cut) + english.Substring(cut + Clear.Length, english.Length - cut - Clear.Length - End.Length), other = Drawn(all);
            if (all.Length == 0) return other;
            int now = other.Length == all.Length ? cut : Mathf.Clamp(Mathf.CeilToInt(other.Length * (float)cut / all.Length), 0, other.Length);
            while (now > 0 && now < other.Length && LanguageScript.Leans(other[now])) now++;
            return now >= other.Length ? other : other.Substring(0, now) + Clear + other.Substring(now) + End;
        }

        private Said Look(string s, int deep)
        {
            int from = 0, to = s.Length;
            while (from < to && char.IsWhiteSpace(s[from])) from++;
            while (to > from && char.IsWhiteSpace(s[to - 1])) to--;
            string core = from == 0 && to == s.Length ? s : s.Substring(from, to - from);
            if (Letters(core) == 0 || deep > 0 && Written(core)) return new Said(s, 0);
            // What was not found deep down may only have been too deep to be taken apart; nearer to the top it is tried again.
            if (!pieces.TryGetValue(core, out (Said said, int deep) known) || known.said.Left > 0 && known.deep > deep) pieces[core] = known = (Work(core, deep), deep);
            Said said = known.said;
            return from == 0 && to == s.Length ? said : new Said(s.Substring(0, from) + said.Words + s.Substring(to), said.Left);
        }

        /// <summary>What the player wrote on the character screen is a name inside a sentence, whatever else the word may mean: Summer, Baker, Rich.</summary>
        private static bool Written(string s) => s == OnboardingCharacterCreateSaveBridge.DisplayName || s == OnboardingCharacterCreateSaveBridge.Surname || s == OnboardingCharacterCreateSaveBridge.FarmName;

        private Said Work(string s, int deep)
        {
            if (Find(s, deep, out Said found)) return found;
            var best = new Said(s, Letters(s));
            if (deep >= Deepest) return best;
            if (s.IndexOf('\n') >= 0) return Together(s.Split('\n'), "\n", deep);
            if (Tagged(s, deep, out Said tagged)) return tagged;
            if (Fill(s, deep, false, ref best) && best.Left == 0) return best;
            if (Bare(s, deep, out Said bare) && bare.Left < best.Left) best = bare;
            foreach (string joint in Joints)
            {
                if (best.Left == 0) break;
                if (s.IndexOf(joint, StringComparison.Ordinal) <= 0) continue;
                string stop = joint.Trim();
                bool ends = stop.Length == 1 && ".!?…".Contains(stop);
                string[] parts = s.Split(new[] { joint }, StringSplitOptions.None);
                if (ends) for (int i = 0; i < parts.Length - 1; i++) parts[i] += stop;                  // the stop belongs to what it ends
                Said all = Together(parts, ends ? wide ? string.Empty : " " : wide && joint == ": " ? "：" : joint, deep);
                if (all.Left < best.Left) best = all;
            }
            if (best.Left > 0) Fill(s, deep, true, ref best);
            return best;
        }

        private Said Together(string[] parts, string with, int deep)
        {
            int left = 0;
            for (int i = 0; i < parts.Length; i++)
            {
                Said part = Look(parts[i], deep + 1);
                parts[i] = part.Words;
                left += part.Left;
            }
            return new Said(string.Join(with, parts), left);
        }

        /// <summary>A row for the whole of it: as it stands, in other capitals, without its last stop, or with numbers in the places.</summary>
        private bool Find(string s, int deep, out Said said)
        {
            if (whole.TryGetValue(s, out Row row) || anyCase.TryGetValue(s, out row))
            {
                said = new Said(LikeIt(s, row), 0);
                return true;
            }
            if (Shaped(s, out string shaped))
            {
                said = new Said(shaped, 0);
                return true;
            }
            char last = s[^1];
            if (s.Length > 2 && last is '.' or '!' or '?' or ':' or '…' or ',' && s[^2] != last)
            {
                string rest = s.Substring(0, s.Length - 1);
                if (whole.TryGetValue(rest, out row) || anyCase.TryGetValue(rest, out row))
                {
                    said = new Said(LikeIt(rest, row) + Stop(last), 0);
                    return true;
                }
                if (Shaped(rest, out shaped))
                {
                    said = new Said(shaped + Stop(last), 0);
                    return true;
                }
            }
            said = default;
            return false;
        }

        private string Stop(char c) => !wide ? c == '.' && Code == GameLanguage.Thai ? string.Empty : c.ToString()
            : c switch { '.' => "。", '!' => "！", '?' => "？", ':' => "：", ',' => "，", _ => c.ToString() };

        private bool Shaped(string s, out string said)
        {
            said = null;
            numbers.Clear();
            build.Clear();
            int from = 0;
            for (int i = 0; i < s.Length;)
            {
                int end = NumberEnd(s, i);
                if (end == i) { i++; continue; }
                build.Append(s, from, i - from).Append(Number);
                numbers.Add(s.Substring(i, end - i));
                from = i = end;
            }
            if (numbers.Count == 0) return false;
            build.Append(s, from, s.Length - from);
            if (!byShape.TryGetValue(build.ToString(), out List<Row> rows)) return false;
            foreach (Row row in rows)
            {
                bool fits = row.Places.Length == numbers.Count;
                for (int i = 0; i < numbers.Count && fits; i++) fits = row.Places[i] >= 0 || row.Named[i] == numbers[i];
                if (!fits) continue;
                string words = LikeIt(s, row);
                for (int i = 0; i < numbers.Count; i++) if (row.Places[i] >= 0) words = words.Replace("{" + row.Places[i] + "}", numbers[i]);
                said = words;
                return true;
            }
            return false;
        }

        /// <summary>
        /// A row whose words stand around something else; what stands there is looked up in its turn. At first only one thing may stand in a place:
        /// "Day · Day" is not the "{0}" of "Day {0}", and "Next Lv.5: 5%" not that of "{0} chance of a double harvest".
        /// </summary>
        private bool Fill(string s, int deep, bool anything, ref Said best)
        {
            bool any = false;
            int own = 0;
            foreach (Row row in moulds)
            {
                string first = row.Around[0], last = row.Around[^1];
                if (s.Length < first.Length + last.Length + row.Places.Length || !s.StartsWith(first, StringComparison.OrdinalIgnoreCase) || !s.EndsWith(last, StringComparison.OrdinalIgnoreCase)) continue;
                if (any && row.Own < own && best.Left == 0) break;                                      // the rows that say the most themselves come first
                var parts = new string[row.Places.Length];
                if (!Lay(s, row, 0, first.Length, parts) || !anything && !Array.TrueForAll(parts, One)) continue;
                int left = 0;
                string words = LikeIt(s, row);
                for (int i = 0; i < parts.Length; i++)
                {
                    Said part = Look(parts[i], deep + 1);
                    left += part.Left;
                    words = words.Replace("{" + row.Places[i] + "}", part.Words);
                }
                if (any ? left >= best.Left : left >= best.Left && left > 0) continue;
                best = new Said(words, left);
                own = row.Own;
                any = true;
            }
            return any;
        }

        private static bool One(string part) => part[0] is not ('·' or '—' or ':' or ',') && part.IndexOf(" · ", StringComparison.Ordinal) < 0 && part.IndexOf(": ", StringComparison.Ordinal) < 0 && part.IndexOf(" — ", StringComparison.Ordinal) < 0 && part.IndexOf(". ", StringComparison.Ordinal) < 0;

        private static bool Lay(string s, Row row, int place, int from, string[] parts)
        {
            string next = row.Around[place + 1];
            if (place == parts.Length - 1)
            {
                int to = s.Length - next.Length;
                if (to <= from) return false;
                parts[place] = s.Substring(from, to - from);
                return true;
            }
            for (int at = next.Length == 0 ? from + 1 : s.IndexOf(next, from + 1 > s.Length ? s.Length : from + 1, StringComparison.OrdinalIgnoreCase); at > from; at = at + 1 < s.Length && next.Length > 0 ? s.IndexOf(next, at + 1, StringComparison.OrdinalIgnoreCase) : -1)
            {
                parts[place] = s.Substring(from, at - from);
                if (Lay(s, row, place + 1, at + next.Length, parts)) return true;
            }
            return false;
        }

        /// <summary>"[E] Wardrobe", "[ATK +5]", "(empty)" and "• Bread" without what stands around the words.</summary>
        private bool Bare(string s, int deep, out Said said)
        {
            int from = 0, to = s.Length, shut = s[0] == '[' ? s.IndexOf(']') : -1;
            if (shut > 0 && shut == to - 1) { from = 1; to--; }
            else if (shut is > 0 and < 12) from = shut + 1;                                              // the key to press stays as it is
            while (from < to && !char.IsLetterOrDigit(s[from]) && s[from] != '[' && s[from] != '{') from++;
            while (to > from && !char.IsLetterOrDigit(s[to - 1]) && s[to - 1] is not (']' or '%' or '}' or '.' or '!' or '?' or '…')) to--;
            said = default;
            if (from == 0 && to == s.Length || from >= to) return false;
            if (from > 0 && to < s.Length && shut != to && Look(s.Substring(from), deep + 1) is { Left: 0 } all)      // "• Food (hot)" ends as it should
            {
                said = new Said(s.Substring(0, from) + all.Words, 0);
                return true;
            }
            Said core = Look(s.Substring(from, to - from), deep + 1);
            said = new Said(s.Substring(0, from) + core.Words + s.Substring(to), core.Left);
            return true;
        }

        private bool Tagged(string s, int deep, out Said said)
        {
            said = default;
            if (s.IndexOf('<') < 0) return false;
            var all = new StringBuilder();
            int from = 0, left = 0;
            bool any = false;
            for (int i = 0; i < s.Length;)
            {
                int end = LanguageScript.TagEnd(s, i);
                if (end == i) { i++; continue; }
                any = true;
                if (i > from) Piece(from, i);
                all.Append(s, i, end - i);
                from = i = end;
            }
            if (!any) return false;
            if (from < s.Length) Piece(from, s.Length);
            said = new Said(all.ToString(), left);
            return true;

            void Piece(int a, int b)
            {
                Said part = Look(s.Substring(a, b - a), deep + 1);
                all.Append(part.Words);
                left += part.Left;
            }
        }

        // ---- letters -------------------------------------------------------------------------------------------------------------------------

        /// <summary>English letters that make words; a single one is a key, a grade or the sign for gold.</summary>
        private static int Letters(string s)
        {
            int all = 0, run = 0;
            for (int i = 0; i <= s.Length; i++)
            {
                if (i < s.Length && s[i] is >= 'a' and <= 'z' or >= 'A' and <= 'Z') { run++; continue; }
                if (run > 1) all += run;
                run = 0;
            }
            return all;
        }

        /// <summary>The other words in the capitals the English ones came in.</summary>
        private string LikeIt(string s, Row row)
        {
            if (wide || Code is "th" or "ko") return row.Other;
            bool loud = Letters(s) > 3 && s == s.ToUpperInvariant() && row.English != row.English.ToUpperInvariant();
            if (loud) return Loud(row.Other);
            char a = s[0], b = row.English[0], c = row.Other[0];
            if (char.IsLower(a) && char.IsUpper(b) && char.IsUpper(c) && Code != "de" && row.Other.Length > 1 && !char.IsUpper(row.Other[1])) return char.ToLowerInvariant(c) + row.Other.Substring(1);
            if (char.IsUpper(a) && char.IsLower(b) && char.IsLower(c)) return char.ToUpperInvariant(c) + row.Other.Substring(1);
            return row.Other;
        }

        private static string Loud(string words)
        {
            var all = new StringBuilder(words.Length);
            for (int i = 0; i < words.Length;)
            {
                int end = LanguageScript.TagEnd(words, i);
                if (end > i) all.Append(words, i, end - i);
                else all.Append(char.ToUpperInvariant(words[end++]));
                i = end;
            }
            return all.ToString();
        }
    }
}
