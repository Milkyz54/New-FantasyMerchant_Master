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
        [Test]
        public void Bindings_PersistWithoutOverwritingAnotherAction_AndReset()
        {
            const string pref = "FantasyMerchant.Shortcuts.v1";
            string was = PlayerPrefs.GetString(pref, "");
            try
            {
                PlayerPrefs.SetString(pref,"I=O,E=X");
                ShortcutKeys.Reload();
                Assert.AreEqual(KeyCode.O,ShortcutKeys.For(KeyCode.I));
                Assert.AreEqual(KeyCode.X,ShortcutKeys.For(KeyCode.E));
                Assert.AreNotEqual(KeyCode.O,ShortcutKeys.For(KeyCode.O));
                ShortcutKeys.Reset();
                Assert.IsTrue(ShortcutKeys.TryBind(KeyCode.O,KeyCode.Alpha9));
                Assert.AreEqual("9",ShortcutKeys.Label("O"));
                ShortcutKeys.Reset();
                Assert.IsFalse(ShortcutKeys.TryBind(KeyCode.I, KeyCode.B));
                Assert.IsFalse(ShortcutKeys.TryBind(KeyCode.I, KeyCode.Escape));
                Assert.IsFalse(ShortcutKeys.TryBind(KeyCode.Escape, KeyCode.X));
                Assert.IsTrue(ShortcutKeys.TryBind(KeyCode.E, KeyCode.X));
                Assert.IsTrue(ShortcutKeys.TryBind(KeyCode.W, KeyCode.Alpha1));
                Assert.IsTrue(ShortcutKeys.TryBind(KeyCode.K, KeyCode.E));
                ShortcutKeys.Reload();
                Assert.AreEqual(KeyCode.X, ShortcutKeys.For(KeyCode.E));
                Assert.AreEqual("1 A S D", ShortcutKeys.Labels("W A S D"));
                Assert.AreEqual("Press X to plant", ShortcutKeys.Prompt("Press E to plant", "Press E to plant"));
                Assert.AreEqual("E", ShortcutKeys.Label("K"));
                Assert.AreEqual("Walk (1ASD)", ShortcutKeys.Prompt("Walk (WASD)", "Walk (WASD)"));
                Assert.IsTrue(ShortcutKeys.TryBind(KeyCode.I, KeyCode.V));
                Assert.AreEqual("I have a bag (V)", ShortcutKeys.Prompt("I have a bag (I)", "I have a bag (I)"));
                Assert.AreEqual("X to open / ESC to close", ShortcutKeys.Prompt("E to open / ESC to close", "E to open / ESC to close"));
                Assert.AreEqual("Rank E", ShortcutKeys.Prompt("Rank E", "Rank E"));
                Assert.IsFalse(ShortcutKeys.TryBind(KeyCode.P, KeyCode.X));
                Assert.IsTrue(ShortcutKeys.TryBind(KeyCode.Space, KeyCode.Alpha8));
                int language = GameLanguage.Now;
                try
                {
                    for (int i = 0; i < GameLanguage.All.Length; i++)
                    {
                        GameLanguage.Speak(i);
                        StringAssert.Contains("8", GameLanguage.Drawn("A bite! Press Space in the green"), GameLanguage.Code);
                        StringAssert.Contains("X", GameLanguage.Drawn("Press E to plant"), GameLanguage.Code);
                    }
                }
                finally { GameLanguage.Speak(language); }
                ShortcutKeys.Reset();
                Assert.IsFalse(ShortcutKeys.Custom);
                Assert.AreEqual(KeyCode.E, ShortcutKeys.For(KeyCode.E));
                PlayerPrefs.SetString(pref, "E=K");
                ShortcutKeys.Reload();
                Assert.IsFalse(ShortcutKeys.Custom, "Ignore a corrupted binding that shadows another key");
            }
            finally
            {
                if (was.Length == 0) PlayerPrefs.DeleteKey(pref);
                else PlayerPrefs.SetString(pref, was);
                PlayerPrefs.Save();
                ShortcutKeys.Reload();
            }
        }

        // Heard as well, but not worth a line of their own.
        private static readonly Dictionary<string, string> Silent = new()
        {
            ["None"] = "no key at all",
            ["LeftShift"] = "held together with the test keys of the editor", ["RightShift"] = "the same",
            ["Return"] = "goes on in a story, as Space does", ["KeypadEnter"] = "the same",
            ["Delete"] = "puts a piece of furniture away, as the right click does", ["Backspace"] = "the same",
            ["U"] = "the old bench, which is switched off where the new one stands",
            ["LeftArrow"] = "the same as A at the nine bells, and the line on the page says so", ["UpArrow"] = "the same as W there", ["RightArrow"] = "the same as D there",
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
                    // Local navigation in the grid uses the four existing arrow keys, like walking.
                    if (file == "TrophyPage.cs" && key is "LeftArrow" or "RightArrow" or "UpArrow" or "DownArrow")
                    {
                        Assert.IsTrue(KeysWindow.Columns.SelectMany(c => c).SelectMany(g => g.Lines)
                            .Any(line => line.keys == "W A S D" && line.does.Contains("arrow keys")));
                        continue;
                    }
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
