using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>The page of the shortcut keys tells the truth: every key the game listens to stands on it, and none that nobody hears.</summary>
    public sealed class KeysWindowTests
    {
        // Heard as well, but not worth a line of their own.
        private static readonly Dictionary<string, string> Silent = new()
        {
            ["None"] = "no key at all",
            ["LeftShift"] = "held together with the test keys of the editor", ["RightShift"] = "the same",
            ["Return"] = "goes on in a story, as Space does", ["KeypadEnter"] = "the same",
            ["Delete"] = "puts a piece of furniture away, as the right click does", ["Backspace"] = "the same",
            ["U"] = "the old bench, which is switched off where the new one stands",
        };

        private static readonly Dictionary<string, string> Written = new() { ["Escape"] = "Esc", ["PageUp"] = "PgUp", ["PageDown"] = "PgDn" };
        private static readonly string[] Walking = { "W", "A", "S", "D" }, Mouse = { KeysWindow.Click, KeysWindow.RightClick, KeysWindow.Wheel };

        private static HashSet<string> OnThePage => new(KeysWindow.Columns.SelectMany(c => c).SelectMany(g => g.Lines).SelectMany(l => l.keys.Split(' ')));

        [Test]
        public void EveryKeyTheGameListensTo_StandsOnThePage()
        {
            HashSet<string> page = OnThePage;
            foreach (KeyValuePair<string, string> key in Heard())
                Assert.IsTrue(page.Contains(key.Key), $"{key.Value} listens to {key.Key}. Tell the player on the page of the shortcut keys (KeysWindow.Columns) what it does.");
        }

        [Test]
        public void NoKeyOnThePage_IsOneThatNobodyHears()
        {
            Dictionary<string, string> heard = Heard();
            foreach (string key in OnThePage.Except(Walking).Except(Mouse)) Assert.IsTrue(heard.ContainsKey(key), key + " does nothing in the game.");
            Assert.IsTrue(OnThePage.Contains(KeysWindow.Key.ToString()), "The page forgot its own key.");
        }

        [Test]
        public void TheShortListInTheSettings_KnowsNoOtherKeys()
        {
            var other = new Dictionary<string, string> { ["Mouse wheel"] = KeysWindow.Wheel, ["Hold and drag"] = KeysWindow.Click };
            HashSet<string> page = OnThePage;
            foreach ((string key, string does) in SettingsWindow.Keys)
                foreach (string one in other.TryGetValue(key, out string mouse) ? new[] { mouse } : key.Replace("/", " ").Split(' ', System.StringSplitOptions.RemoveEmptyEntries))
                    Assert.IsTrue(page.Contains(one), $"{one} ({does}) stands in the settings only.");
            Assert.IsTrue(SettingsWindow.Keys.Any(k => k.key == KeysWindow.Key.ToString()), "The settings do not tell how the whole page is opened.");
        }

        /// <summary>"Press Y to place" was written on furniture for months, and nothing listened to Y.</summary>
        [Test]
        public void NoSentence_SendsThePlayerToAKeyThatNobodyHears()
        {
            Dictionary<string, string> heard = Heard();
            int seen = 0;
            foreach ((string file, string code) in Sources())
                foreach (string line in code.Split('\n').Where(l => !l.Contains("Debug.Log")))
                    foreach (Match press in Regex.Matches(line, "\\b[Pp]ress \\[?([A-Z])\\]?(?![A-Za-z])"))
                    {
                        seen++;
                        Assert.IsTrue(heard.ContainsKey(press.Groups[1].Value), $"{file}: {line.Trim()}");
                    }
            Assert.Greater(seen, 30, "This looked in the wrong place.");
        }

        /// <summary>The keys the game asks for, as they are written on the page, and where.</summary>
        private static Dictionary<string, string> Heard()
        {
            var heard = new Dictionary<string, string>();
            foreach ((string file, string code) in Sources())
                foreach (Match named in Regex.Matches(code, "KeyCode\\.([A-Za-z0-9]+)"))
                {
                    string key = named.Groups[1].Value;
                    if (!Silent.ContainsKey(key)) heard.TryAdd(Written.TryGetValue(key, out string word) ? word : key, file);
                }
            Assert.Greater(heard.Count, 20, "This looked in the wrong place.");
            return heard;
        }

        // The code a player gets: without the tools, without what only the editor compiles, and without what is only said about it.
        private static IEnumerable<(string file, string code)> Sources()
        {
            foreach (string path in Directory.GetFiles(Path.Combine(Application.dataPath, "Scripts"), "*.cs", SearchOption.AllDirectories))
            {
                string name = path.Replace('\\', '/');
                if (name.Contains("/Tools/") || name.Contains("/Editor/")) continue;
                var code = new StringBuilder();
                bool editor = false;
                foreach (string line in File.ReadAllLines(path))
                {
                    string bare = line.Trim();
                    if (bare.StartsWith("#if UNITY_EDITOR")) editor = true;
                    else if (bare.StartsWith("#else") || bare.StartsWith("#endif")) editor = false;
                    else if (!editor && !bare.StartsWith("//")) code.Append(line).Append('\n');
                }
                yield return (Path.GetFileName(path), code.ToString());
            }
        }
    }
}
