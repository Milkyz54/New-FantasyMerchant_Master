using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using FantasyMerchant.UI;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using UnityEngine;
using UnityEngine.TestRunner;

[assembly: TestRunCallback(typeof(FantasyMerchant.Tests.Editor.PlainEnglish))]

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>The tests read and measure the English words, whatever language is chosen on this machine. The choice itself is left alone.</summary>
    public sealed class PlainEnglish : ITestRunCallback
    {
        private int chosen;

        public void RunStarted(ITest tests)
        {
            chosen = GameLanguage.Now;
            GameLanguage.Speak(0);
        }

        public void RunFinished(ITestResult results) => GameLanguage.Speak(chosen);
        public void TestStarted(ITest test) { }
        public void TestFinished(ITestResult result) { }
    }

    /// <summary>The ten languages: the tables are whole, every letter can be drawn, and what the game says is found in them (owner, 2026-12-27).</summary>
    public sealed class LanguageTests
    {
        private const string HowTo = " Write it into a list in Doc/Dev/Languages/words and run tables.py there.";
        /// <summary>Stops, closing brackets and the small Japanese signs never begin a line.</summary>
        private const string NoStart = "、。，！？：；」』）・ー々ぁぃぅぇぉっゃゅょゎァィゥェォッャュョヮ";
        private static readonly string[] Codes = GameLanguage.All.Select(l => l.Code).ToArray();
        private static readonly Dictionary<string, LanguageBook> books = new();
        private List<(string table, string[] cells)> rows;

        private static LanguageBook Book(string code) => books.TryGetValue(code, out LanguageBook b) ? b : books[code] = LanguageBook.Read(code);
        private static string Told(string code, string english) => Book(code).Drawn(english).Replace("\u200b", string.Empty);

        [OneTimeSetUp]
        public void Read()
        {
            books.Clear();
            rows = new List<(string, string[])>();
            TextAsset[] tables = Resources.LoadAll<TextAsset>(LanguageBook.Folder);
            Assert.Greater(tables.Length, 10, "The tables of the languages are gone.");
            foreach (TextAsset table in tables)
            {
                List<string[]> all = LanguageBook.Cells(table.text);
                CollectionAssert.AreEqual(Codes, all[0], table.name + ": other columns than the languages of the game.");
                rows.AddRange(all.Skip(1).Select(r => (table.name, r)));
            }
        }

        [OneTimeTearDown]
        public void Shut() => books.Clear();

        // ---- the tables ------------------------------------------------------------------------------------------------------------------------

        [Test]
        public void EveryText_IsSaidInEveryLanguage_WithTheSamePlaces()
        {
            string Places(string s) => string.Join(" ", Regex.Matches(s, @"\{\d\}").Cast<Match>().Select(m => m.Value).Distinct().OrderBy(p => p));
            foreach ((string table, string[] cells) in rows)
            {
                Assert.AreEqual(Codes.Length, cells.Length, $"{table}: \"{cells[0]}\" has not one cell for each language.");
                for (int i = 1; i < cells.Length; i++)
                {
                    Assert.IsNotEmpty(cells[i].Trim(), $"{table}: \"{cells[0]}\" is not said in {Codes[i]}.");
                    Assert.AreEqual(Places(cells[0]), Places(cells[i]), $"{table}: \"{cells[0]}\" has other places in {Codes[i]}: \"{cells[i]}\"");
                }
            }
        }

        [Test]
        public void NoText_StandsInTheTablesTwice()
        {
            foreach (IGrouping<string, (string table, string[] cells)> same in rows.GroupBy(r => r.cells[0]).Where(g => g.Count() > 1))
                Assert.Fail($"\"{same.Key}\" stands in {string.Join(" and ", same.Select(r => r.table))}: which one counts?");
        }

        /// <summary>Git writes the tables with other line ends on Windows than on a Mac, also inside a cell.</summary>
        [Test]
        public void ATable_ReadsTheSame_WithTheLineEndsOfWindows()
        {
            const string table = "en,de\n\"Dawn\nSunny\",\"Morgen, \"\"hell\"\"\nSonnig\"\nDay,Tag\n";
            string[][] want = { new[] { "en", "de" }, new[] { "Dawn\nSunny", "Morgen, \"hell\"\nSonnig" }, new[] { "Day", "Tag" } };
            foreach (string text in new[] { table, table.Replace("\n", "\r\n"), "\ufeff" + table })
            {
                List<string[]> read = LanguageBook.Cells(text);
                Assert.AreEqual(want.Length, read.Count);
                for (int i = 0; i < want.Length; i++) CollectionAssert.AreEqual(want[i], read[i]);
            }
            Assert.IsFalse(rows.Any(r => r.cells.Any(c => c.Contains("\r"))));
        }

        private const string Fonts = "Assets/Resources/PixelArt/";
        private static HashSet<int> LettersOf(string font) => Letters(File.ReadAllBytes(Fonts + font + ".ttf"));

        /// <summary>Drawn by hand in Doc/Dev/PixelArt/letters.py, or taken from Fusion Pixel Font by Doc/Dev/Languages/fonts.py. No word needs a font of the machine.</summary>
        [Test]
        public void EveryLetter_HasADrawing()
        {
            HashSet<int> own = LettersOf("MerchantPixel"), signs = LettersOf("FusionPixel-zh-Hans");
            Assert.Greater(own.Count, 300);
            Assert.Greater(signs.Count, 30000);
            foreach (string code in Codes.Skip(1))
            {
                var drawn = new HashSet<int>(own);
                if (code is "zh-Hans" or "zh-Hant" or "ja" or "ko") drawn.UnionWith(signs);
                if (code is "zh-Hant" or "ja") drawn.UnionWith(LettersOf("FusionPixel-" + code));
                int column = System.Array.IndexOf(Codes, code);
                LanguageBook book = Book(code);
                foreach ((string table, string[] cells) in rows)
                    foreach (char c in book.Drawn(cells[0]) + cells[column])
                        Assert.IsTrue(c == '\n' || cells[0].IndexOf(c) >= 0 || drawn.Contains(c), $"{table}, {code}: the font has no '{c}' (U+{(int)c:X4}) for \"{cells[column]}\".");
            }
        }

        /// <summary>The same Chinese sign is drawn in one way in China and in others in Taiwan and Japan. Each of them gets its own, and all of them get the dots of the game.</summary>
        [Test]
        public void ChineseSigns_ComeFromTheFontOfTheirLanguage_InDotsAsLargeAsTheGames()
        {
            string Guid(string font) => Regex.Match(File.ReadAllText(Fonts + font + ".ttf.meta"), @"guid: (\w+)").Groups[1].Value;
            string[] sheets = { "FusionPixel-zh-Hans", "FusionPixel-zh-Hant", "FusionPixel-ja" };
            foreach ((string font, string[] asked) in new[] { ("MerchantPixel", new[] { "zh-Hans" }), ("MerchantPixel-zh-Hant", new[] { "zh-Hant", "zh-Hans" }), ("MerchantPixel-ja", new[] { "ja", "zh-Hans" }) })
            {
                CollectionAssert.AreEqual(File.ReadAllBytes(Fonts + "MerchantPixel.ttf"), File.ReadAllBytes(Fonts + font + ".ttf"), font + ": other letters than the game's. Run Doc/Dev/PixelArt/font.py.");
                string[] lent = Regex.Matches(File.ReadAllText(Fonts + font + ".ttf.meta"), @"guid: (\w+), type: 3").Select(m => m.Groups[1].Value).ToArray();
                CollectionAssert.AreEqual(asked.Select(a => Guid("FusionPixel-" + a)), lent, font);
                Font letters = Resources.Load<Font>("PixelArt/" + font);
                CollectionAssert.AreEqual(asked.Select(a => "Fusion Pixel " + a).Prepend("Merchant Pixel"), letters.fontNames, font);

                const string some = "\u76f4\u845b\u9aa8\ud55c\u3042";                                       // straight, kudzu, bone, a Korean and a Japanese syllable
                letters.RequestCharactersInTexture(some + "M", 20);
                foreach (char c in some)
                {
                    Assert.IsTrue(letters.GetCharacterInfo(c, out CharacterInfo sign, 20));
                    Assert.AreEqual(24, sign.advance, $"{font}: {(int)c:X4} is not twelve dots wide, so another font has drawn it");
                }
                Assert.IsTrue(letters.GetCharacterInfo('M', out CharacterInfo capital, 20));
                Assert.AreEqual(12, capital.advance);
            }

            // What Taiwan and Japan draw differently is in their own font, and only that.
            HashSet<int> china = LettersOf(sheets[0]), taiwan = LettersOf(sheets[1]), japan = LettersOf(sheets[2]);
            foreach (char c in "\u76f4\u9aa8") Assert.IsTrue(china.Contains(c) && japan.Contains(c), $"{(int)c:X4}");
            Assert.Less(taiwan.Count, china.Count / 4);
            Assert.Less(japan.Count, china.Count / 4);
            StringAssert.Contains("SIL OPEN FONT LICENSE", File.ReadAllText(Fonts + "FusionPixel-LICENSE.txt"));
        }

        // The table of a font that tells which letters it has. Font.HasCharacter also counts what other fonts on this machine lend.
        private static HashSet<int> Letters(byte[] b)
        {
            int U(int at) => b[at] << 8 | b[at + 1];
            int L(int at) => U(at) << 16 | U(at + 2);
            var have = new HashSet<int>();
            for (int i = 0; i < U(4); i++)
            {
                int head = 12 + 16 * i;
                if (System.Text.Encoding.ASCII.GetString(b, head, 4) != "cmap") continue;
                int map = L(head + 8);
                for (int k = 0; k < U(map + 2); k++)
                {
                    int o = map + L(map + 8 + 8 * k);
                    if (U(o) != 4) continue;
                    int n = U(o + 6), ends = o + 14, starts = ends + n + 2, moves = starts + n, aways = moves + n;
                    for (int j = 0; j < n; j += 2)
                        for (int c = U(starts + j); c <= U(ends + j) && c < 0xffff; c++)
                            if (U(aways + j) == 0 ? (c + U(moves + j) & 0xffff) != 0 : U(aways + j + U(aways + j) + 2 * (c - U(starts + j))) != 0) have.Add(c);
                }
            }
            return have;
        }

        // ---- the words of the game ----------------------------------------------------------------------------------------------------------------

        /// <summary>Things, buildings, people and what they say: whoever adds one also says it in the other languages.</summary>
        [Test]
        public void EverythingInTheDataFiles_IsKnown()
        {
            LanguageBook book = LanguageBook.Read(GameLanguage.Thai);
            var texts = new HashSet<string>();
            foreach (string file in Directory.GetFiles("Assets/Resources/Data", "*.json"))
                foreach (Match m in Regex.Matches(File.ReadAllText(file), "\"(?<key>\\w+)\"\\s*:\\s*\"(?<text>(?:\\\\.|[^\"\\\\])*)\"|(?<=[\\[,]\\s*)\"(?<text>(?:\\\\.|[^\"\\\\])*)\"(?=\\s*[,\\]])"))
                {
                    string key = m.Groups["key"].Value, text = Regex.Unescape(m.Groups["text"].Value);
                    if (key == "nameEn" || key != "source" && text.Contains(" ")) texts.Add(Regex.Replace(text, @"\{\w+\}", "7"));
                }
            foreach ((string file, string column) in new[] { ("ApeWarningMessages", "message_en"), ("ApeWarningMessages", "later_en"), ("HouseCorgiLines", "line"), ("BossIntros", "Title"), ("DungeonFloorBosses", "BossName") })
            {
                string[] lines = File.ReadAllLines($"Assets/Resources/Data/{file}.csv");
                int at = System.Array.FindIndex(lines[0].Split(','), h => h.Trim('\ufeff', ' ') == column);
                if (at < 0) continue;
                bool rest = at == lines[0].Split(',').Length - 1;                          // the last column may have commas of its own
                foreach (string line in lines.Skip(1))
                {
                    string[] cells = rest ? line.Split(new[] { ',' }, at + 1) : line.Split(',');
                    if (cells.Length > at && cells[at].Trim().Length > 0) texts.Add(Regex.Replace(cells[at].Trim(), @"\{\w+\}", "7"));
                }
            }
            texts.RemoveWhere(t => t.Contains("[Deprecated]") || t.Any(c => c is >= '\u0e00' and <= '\u0e7f'));
            Assert.Greater(texts.Count, 1100, "The data files were not read.");
            foreach (string text in texts) book.Say(text);
            CollectionAssert.IsEmpty(book.Missing.Take(12), $"{book.Missing.Count} texts are not said in the other languages." + HowTo);
        }

        // As the game puts them together: a thing and how many, a key before the words, a list, a line behind a bullet, a thing with what it gives.
        [TestCase("Tomato x3")]
        [TestCase("Tomato +3")]
        [TestCase("Steel Sword  x3  [ATK +15]")]
        [TestCase("[E] Wardrobe")]
        [TestCase("Day 1/40")]
        [TestCase("Summer\nDay 1/40\nSunny\nDawn\n06:03")]
        [TestCase("Chicken Meat ×1  ·  Tomato ×1  ·  Cucumber ×1  ·  Red Bean ×1  ·  Chili Pepper ×1  ·  Bell Pepper ×1  ·  Apple ×1")]
        [TestCase("• Requires hero level 7 (yours: 5)")]
        [TestCase("<color=#ff0000>Not enough gold.</color> <b>Sell</b>")]
        [TestCase("Tourism x1.05")]
        [TestCase("Repaired Steel Sword to 100/100.")]
        [TestCase("Need Stone x5")]
        [TestCase("The well is in the way here")]
        [TestCase("No room to grow: the Market Hall is in the way")]
        [TestCase("[Romantic]")]
        [TestCase("House decoration · Sofa")]
        [TestCase("[DEF +5]")]
        [TestCase("Next, Lv.5: 5% chance of a double harvest")]
        public void WhatTheGamePutsTogether_IsFound(string english)
        {
            foreach (string code in Codes.Skip(1))
            {
                LanguageBook book = LanguageBook.Read(code);
                string said = book.Say(english);
                CollectionAssert.IsEmpty(book.Missing, $"{code}: \"{said}\"");
                Assert.AreNotEqual(english, said, code);
                foreach (Match number in Regex.Matches(english, @"\d[\d.:/]*\d|\d")) StringAssert.Contains(number.Value, said, code);
            }
        }

        [Test]
        public void WhatStandsAroundTheWords_StaysAsItIs()
        {
            StringAssert.StartsWith("[E] ", Told("de", "[E] Wardrobe"));
            StringAssert.StartsWith("• ", Told("ru", "• Requires hero level 7 (yours: 5)"));
            StringAssert.StartsWith("<color=#ff0000>", Told("th", "<color=#ff0000>Not enough gold.</color> <b>Sell</b>"));
            StringAssert.EndsWith("</b>", Told("th", "<color=#ff0000>Not enough gold.</color> <b>Sell</b>"));
            Assert.AreEqual(4, Told("ja", "Summer\nDay 1/40\nSunny\nDawn\n06:03").Count(c => c == '\n'));
        }

        /// <summary>"Day · Day" was read as day number "· Day", and the whole of "Next Lv.5: 5%" as the chance of a double harvest.</summary>
        [Test]
        public void APlaceInARow_HoldsOneThing_NotTheNextSentence()
        {
            foreach (string code in Codes.Skip(1))
            {
                Assert.AreEqual(Told(code, "Day") + " · " + Told(code, "Day"), Told(code, "Day · Day"), code);
                string next = Told(code, "Next Lv.5: 5% chance of a double harvest"), chance = Told(code, "5% chance of a double harvest");
                StringAssert.EndsWith(chance, next, code);
                StringAssert.StartsWith(Told(code, "Next Lv.5"), next, code);
            }
        }

        /// <summary>One English word may be two in other languages: on the page of the shortcut keys "Home" is a key. Its row ends with a mark nobody sees.</summary>
        [Test]
        public void TheKeyCalledHome_IsNotTheHouse()
        {
            foreach (string code in Codes.Skip(1))
            {
                string key = Told(code, "Home\u200b");
                CollectionAssert.Contains(new[] { "Home", "Inicio", "Pos1" }, key, code);
                Assert.AreNotEqual(key, Told(code, "Home"), code);
            }
        }

        [Test]
        public void WordsNobodyWroteDown_StayEnglish_AndAreNoted()
        {
            LanguageBook book = LanguageBook.Read("es");
            Assert.AreEqual("Wobblegong of Frumious", book.Say("Wobblegong of Frumious"));
            CollectionAssert.Contains(book.Missing, "Wobblegong of Frumious");
            Assert.AreEqual("1,250", book.Say("1,250"));
            Assert.AreEqual(string.Empty, book.Say(string.Empty));
            Assert.AreEqual(1, book.Missing.Count, "A number is no word that is missing.");
        }

        [Test]
        public void LoudWords_StayLoud()
        {
            string calm = Told("de", "Warehouse"), loud = Told("de", "WAREHOUSE");
            Assert.AreEqual(calm.ToUpperInvariant(), loud);
        }

        /// <summary>A hero called Summer is not called Sommer in German; the season is.</summary>
        [Test]
        public void TheNameThePlayerWrote_IsLeftAlone_InsideASentence()
        {
            const string line = "{0}, my house in Amberlake is yours now.";
            string Letter(string name)
            {
                FieldInfo field = typeof(OnboardingCharacterCreateSaveBridge).GetField("s_displayName", BindingFlags.Static | BindingFlags.NonPublic);
                object kept = field.GetValue(null);
                try
                {
                    field.SetValue(null, name);
                    string page = IntroStoryRules.Pages.First(p => p.Id == "letter").Text;
                    StringAssert.Contains(line, page, "The story has changed; the test needs another line.");
                    return LanguageBook.Read("de").Say(page.Replace("{0}", "Summer"));
                }
                finally { field.SetValue(null, kept); }
            }
            StringAssert.Contains("Summer", Letter("Summer"));
            Assert.IsFalse(Letter("Rose").Contains("Summer"), "Without such a name it is only a word.");
            Assert.AreEqual("Sommer", Told("de", "Summer"));
        }

        // ---- how the letters stand ------------------------------------------------------------------------------------------------------------------

        [Test]
        public void ThaiSigns_AreMovedToTheirPlaces()
        {
            // A tone above another sign stands higher, on a tall letter it moves aside; alone on a low letter it stays.
            string Set(string s) => (string)typeof(LanguageBook).Assembly.GetType("FantasyMerchant.UI.LanguageScript").GetMethod("Set", BindingFlags.Static | BindingFlags.Public).Invoke(null, new object[] { s, "th" });
            Assert.AreEqual("ก่", Set("ก่"));
            Assert.AreEqual("ที" + (char)0xF720, Set("ที่"));
            Assert.AreEqual("ป" + (char)0xF710 + "า", Set("ป่า"));
            Assert.AreEqual("ฮ" + (char)0xF702 + "โร่", Set("ฮีโร่"), "the tail of a letter stays in sight too");
            Assert.AreEqual("ซ" + (char)0xF704 + (char)0xF731 + "อ", Set("ซื้อ"));
            Assert.AreEqual("น" + (char)0xF741 + "ำ", Set("น้ำ"));
            Assert.AreEqual("Bread 3", Set("Bread 3"));
        }

        [Test]
        public void LongLines_CanBeBroken_InScriptsWithoutBlanks()
        {
            const string english = "You grew up on the road. Grandfather's wagon was your home, and every market town was your playground.";
            foreach (string code in new[] { "zh-Hans", "zh-Hant", "ja", "th" })
            {
                string drawn = Book(code).Drawn(english);
                Assert.Greater(drawn.Count(c => c is '\u200b' or ' '), 8, code + ": " + drawn);
                Assert.IsFalse(Regex.IsMatch(drawn, "\u200b[" + NoStart + "]"), code + ": a stop begins a line: " + drawn);
                Assert.IsFalse(Regex.IsMatch(drawn, "\u200b(\u200b|$)"), code + ": " + drawn);
            }
        }

        /// <summary>Unity ends a line at blanks only and cuts elsewhere: every fifth Thai line inside a word, and Chinese full stops began a line.</summary>
        [Test]
        public void EveryLine_EndsWhereAWordEnds_AndNoStopBeginsOne()
        {
            MethodInfo broken = typeof(LanguageBook).Assembly.GetType("FantasyMerchant.UI.LanguageLines").GetMethod("Broken", BindingFlags.Static | BindingFlags.Public);
            var pen = new TextGenerator();
            var ruler = new TextGenerator();
            string[] texts = rows.Select(r => r.cells[0]).Where(t => t.Length > 40).ToArray();
            Assert.Greater(texts.Length, 400);
            foreach (string code in new[] { "th", "zh-Hans", "zh-Hant", "ja" })
            {
                int lines = 0;
                foreach (string text in texts)
                {
                    string drawn = Book(code).Drawn(text);
                    foreach (float wide in new[] { 260f, 420f })
                    {
                        var set = new TextGenerationSettings
                        {
                            font = PixelUi.Font, fontSize = 30, richText = true, scaleFactor = 1f, lineSpacing = 1f, color = Color.white, generationExtents = new Vector2(wide, 100f),
                            horizontalOverflow = HorizontalWrapMode.Wrap, verticalOverflow = VerticalWrapMode.Overflow, generateOutOfBounds = true,
                        };
                        string laid = (string)broken.Invoke(null, new object[] { drawn, set, wide, ruler });
                        Assert.AreEqual(drawn.Length, laid.Length, code);
                        pen.Populate(laid, set);
                        for (int i = 1; i < pen.lineCount; i++)
                        {
                            int at = pen.lines[i].startCharIdx;
                            if (at <= 0 || at >= laid.Length) continue;
                            lines++;
                            Assert.IsTrue(laid[at - 1] is '\n' or ' ' or '-' or '/' or '\u200b', $"{code}, {wide}: cut inside a word: \"{laid.Substring(0, at)}|{laid.Substring(at)}\"");
                            Assert.IsFalse(NoStart.Contains(laid[at]), $"{code}, {wide}: a stop begins a line: \"{laid.Substring(0, at)}|{laid.Substring(at)}\"");
                        }
                    }
                }
                Assert.Greater(lines, 500, code);
            }
        }

        [Test]
        public void ThaiLines_StandALittleLower_WhereSignsPressThemUp()
        {
            int Down(string s) => (int)typeof(LanguageBook).Assembly.GetType("FantasyMerchant.UI.LanguageScript").GetMethod("Down", BindingFlags.Static | BindingFlags.Public).Invoke(null, new object[] { Book("th").Drawn(s) });
            Assert.AreEqual(2, Down("Buy"), "ซื้อ has a tone on top of a vowel");
            Assert.AreEqual(1, Down("Sell"), "ขาย has nothing above it");
            Assert.AreEqual(0, Down("Grape"), "องุ่น has something below as well");
            Assert.AreEqual(0, Down("Zzz 12"), "Latin letters stay where they are");
        }

        /// <summary>What a speaker says appears letter by letter: the rest is there already, but clear.</summary>
        [Test]
        public void AHalfWrittenLine_IsHalfWrittenInEveryLanguage()
        {
            const string clear = "<color=#00000000>", end = "</color>";
            string known = rows.First(r => r.cells[0].Length > 60 && !r.cells[0].Contains("{") && !r.cells[0].Contains("\n") && !r.cells[0].Contains("<")).cells[0];
            foreach (string code in Codes.Skip(1))
            {
                string all = Book(code).Drawn(known);
                int last = -1;
                for (int cut = 0; cut <= known.Length; cut += 7)
                {
                    string part = Book(code).Drawn(known.Substring(0, cut) + clear + known.Substring(cut) + end);
                    int now = part.IndexOf(clear, System.StringComparison.Ordinal);
                    if (now < 0) now = part.Length;
                    Assert.GreaterOrEqual(now, last, code + ": it goes back.");
                    Assert.AreEqual(all, part.Replace(clear, string.Empty).Replace(end, string.Empty), code);
                    last = now;
                }
            }
        }

        // ---- choosing --------------------------------------------------------------------------------------------------------------------------------

        [Test]
        public void EnglishIsPlain_AndTheChoiceIsRemembered()
        {
            bool had = PlayerPrefs.HasKey(GameLanguage.Key);
            string kept = PlayerPrefs.GetString(GameLanguage.Key, GameLanguage.English);
            int told = 0;
            void Count() => told++;
            GameLanguage.Changed += Count;
            try
            {
                Assert.IsTrue(GameLanguage.Plain, "The tests speak English.");
                Assert.AreSame("Tomato", GameLanguage.Say("Tomato"));
                Assert.IsNull(GameLanguage.Book);

                GameLanguage.Choose(System.Array.IndexOf(Codes, "ru"));
                Assert.AreEqual("ru", PlayerPrefs.GetString(GameLanguage.Key));
                Assert.AreEqual("ru", GameLanguage.Code);
                Assert.AreNotEqual("Tomato", GameLanguage.Say("Tomato"));

                GameLanguage.Speak(System.Array.IndexOf(Codes, "de"));
                Assert.AreEqual("ru", PlayerPrefs.GetString(GameLanguage.Key), "Speaking is not choosing.");
                Assert.AreEqual(2, told);

                GameLanguage.Choose(0);
                Assert.AreEqual("Tomato", GameLanguage.Say("Tomato"));
            }
            finally
            {
                GameLanguage.Changed -= Count;
                GameLanguage.Speak(0);
                if (had) PlayerPrefs.SetString(GameLanguage.Key, kept);
                else PlayerPrefs.DeleteKey(GameLanguage.Key);
            }
        }

        [Test]
        public void EveryLanguage_CallsItselfByItsOwnName()
        {
            CollectionAssert.AreEqual(new[] { "en", "zh-Hans", "zh-Hant", "th", "ko", "ja", "es", "ru", "nl", "de" }, Codes);
            CollectionAssert.AreEqual(new[] { "English", "简体中文", "繁體中文", "ไทย", "한국어", "日本語", "Español", "Русский", "Nederlands", "Deutsch" }, GameLanguage.All.Select(l => l.Name));
        }
    }
}
