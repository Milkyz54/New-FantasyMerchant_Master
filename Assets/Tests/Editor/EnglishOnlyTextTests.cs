using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// Everything the player can read is English (owner, 2026-12-24); other languages come later, as translations of it.
    /// The Thai names in the data ("nameTh") are kept for that and are shown nowhere.
    /// </summary>
    public sealed class EnglishOnlyTextTests
    {
        private static readonly Regex Other = new(@"[\u0E00-\u0E7F\u3040-\u30FF\u3400-\u9FFF\uAC00-\uD7AF]");
        private static readonly Regex Literal = new("\"((?:[^\"\\\\\\n]|\\\\.)*)\"");

        [Test]
        public void NoTextInTheGamesCode_IsInAnotherLanguage()
        {
            var found = new List<string>();
            foreach (string file in Directory.GetFiles(Path.Combine(Application.dataPath, "Scripts"), "*.cs", SearchOption.AllDirectories))
            {
                int number = 0;
                foreach (string line in File.ReadLines(file))
                {
                    number++;
                    string code = line.TrimStart();
                    if (code.StartsWith("//")) continue;
                    int remark = code.IndexOf(" // ", System.StringComparison.Ordinal);
                    if (remark >= 0) code = code.Substring(0, remark);
                    if (Literal.Matches(code).Any(m => Other.IsMatch(Regex.Unescape(Safe(m.Groups[1].Value))))) found.Add($"{Path.GetFileName(file)}:{number}");
                }
            }

            Assert.IsEmpty(found, string.Join("\n", found));
        }

        [Test]
        public void NoTextInTheGamesData_IsInAnotherLanguage()
        {
            var found = new List<string>();
            foreach (TextAsset data in Resources.LoadAll<TextAsset>("Data"))
            {
                int number = 0;
                foreach (string line in data.text.Split('\n'))
                {
                    number++;
                    if (line.StartsWith("#") || line.Contains("\"nameTh\"") || data.name == "CropData") continue;      // CropData: a column of notes
                    if (Other.IsMatch(line)) found.Add($"{data.name}:{number} {line.Trim()}");
                }
            }

            Assert.IsEmpty(found, string.Join("\n", found));
        }

        /// <summary>Only \u escapes matter here; everything else C# allows is left as it is.</summary>
        private static string Safe(string literal) => Regex.Replace(literal, @"\\(?!u[0-9A-Fa-f]{4})", "/");
    }
}
