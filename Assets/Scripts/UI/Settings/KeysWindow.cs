using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Default shortcut codes identify actions, including shared actions such as fishing and gifts.</summary>
    public static class ShortcutKeys
    {
        private const string Preference = "FantasyMerchant.Shortcuts.v1";
        private static readonly Dictionary<KeyCode, KeyCode> bindings = new();
        private static bool loaded;
        private static int consumed = -1;
        public static bool Custom { get { Load(); return bindings.Count != 0; } }

        internal static KeyCode Parse(string label)
        {
            if (label == "PgUp") return KeyCode.PageUp;
            if (label == "PgDn") return KeyCode.PageDown;
            return System.Enum.TryParse(label, out KeyCode code) && Allowed(code) ? code : KeyCode.None;
        }

        private static bool Allowed(KeyCode key) => key is KeyCode.Space or KeyCode.Tab or KeyCode.PageUp or KeyCode.PageDown or KeyCode.Home
            || key >= KeyCode.A && key <= KeyCode.Z && key != KeyCode.U || (int)key >= '0' && (int)key <= '9';

        private static readonly HashSet<KeyCode> defaults = Defaults();
        private static HashSet<KeyCode> Defaults()
        {
            var all = new HashSet<KeyCode>();
            foreach (var column in KeysWindow.Columns)
                foreach (var group in column)
                    foreach (var line in group.Lines)
                        foreach (string key in line.keys.Split(' '))
                            if (Parse(key) != KeyCode.None) all.Add(Parse(key));
            return all;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reload()
        {
            loaded = false;
            consumed = -1;
            bindings.Clear();
        }

        private static void Load()
        {
            if (loaded) return;
            loaded = true;
            string saved = PlayerPrefs.GetString(Preference, "");
            if (saved.Length == 0) return;
            foreach (string pair in saved.Split(','))
            {
                string[] parts = pair.Split('=');
                if (parts.Length != 2 || !System.Enum.TryParse(parts[0], out KeyCode action) ||
                    !System.Enum.TryParse(parts[1], out KeyCode key) || !Valid(action, key) || bindings.ContainsKey(action))
                {
                    bindings.Clear();
                    return;
                }
                bindings[action] = key;
            }
            // Older profiles could assign O before the journal existed. Keep those bindings.
            if (!bindings.ContainsKey(KeyCode.O) && bindings.ContainsValue(KeyCode.O))
                for (KeyCode free = KeyCode.A; free <= KeyCode.Z; free++)
                    if (Valid(KeyCode.O, free) && !bindings.ContainsValue(free) &&
                        (!defaults.Contains(free) || bindings.ContainsKey(free)))
                    {
                        bindings[KeyCode.O] = free;
                        break;
                    }
            var used = new HashSet<KeyCode>();
            foreach (var action in defaults)
                if (!used.Add(For(action))) { bindings.Clear(); return; }
        }

        public static KeyCode For(KeyCode action)
        {
            Load();
            return bindings.TryGetValue(action, out var key) ? key : action;
        }

        // Keep long names on their original rows. U belongs to the legacy upgrade bench.
        private static bool Valid(KeyCode action, KeyCode key) => defaults.Contains(action) && Allowed(key) &&
            (action == key || key >= KeyCode.A && key <= KeyCode.Z || (int)key >= '0' && (int)key <= '9');

        public static bool TryBind(KeyCode action, KeyCode key)
        {
            if (!Valid(action, key)) return false;
            foreach (var other in defaults) if (other != action && For(other) == key) return false;
            if (action == key) bindings.Remove(action);
            else bindings[action] = key;
            Save();
            return true;
        }

        public static void Reset()
        {
            loaded = true;
            bindings.Clear();
            Save();
        }

        private static void Save()
        {
            var pairs = new List<string>();
            foreach (var pair in bindings) pairs.Add(pair.Key + "=" + pair.Value);
            if (pairs.Count == 0) PlayerPrefs.DeleteKey(Preference);
            else PlayerPrefs.SetString(Preference, string.Join(",", pairs));
            PlayerPrefs.Save();
            LanguageSweep.Turn();
            HudMenuButtons.RefreshKeys();
        }

        internal static void Consume() => consumed = Time.frameCount;
        public static bool Listening => !KeysWindow.Capturing && consumed != Time.frameCount;
        public static bool Down(KeyCode action) => Listening && Input.GetKeyDown(For(action));

        public static float Axis(string axis, KeyCode minus, KeyCode plus, string backwards, string forwards)
        {
            if (!Listening) return 0f;
            float raw = Input.GetAxisRaw(axis);
            if (For(minus) == minus && For(plus) == plus) return raw;
            bool negative = Input.GetKey(For(minus)) || Input.GetKey(backwards);
            bool positive = Input.GetKey(For(plus)) || Input.GetKey(forwards);
            if (negative || positive || Input.GetKey(minus) || Input.GetKey(plus))
                return (positive ? 1f : 0f) - (negative ? 1f : 0f);
            return raw;
        }

        public static string Label(string original)
        {
            var action = Parse(original);
            var key = For(action);
            if (key == action) return original;
            return (int)key >= '0' && (int)key <= '9' ? ((char)key).ToString() : key.ToString();
        }

        private static readonly Regex tokens = new(@"(?<![A-Za-z0-9])(?:[A-Z]|Tab|Space|Home|PgUp|PgDn)(?![A-Za-z0-9])");
        public static string Labels(string keys) => Custom ? tokens.Replace(keys, m => Label(m.Value)) : keys;

        // Only replace keys in a shortcut context. A grade, the pronoun I and amounts in G are ordinary text.
        private static readonly Regex hints = new(
            @"(?:(?<=\b[Pp]ress )|(?<=[\[(])|(?<=\bE or ))[A-Z](?![a-zA-Z0-9])|\b[A-Z](?= (?:or ESC|/ ESC|closes|to open|or G to borrow))|\b(?:WASD|W A S D|Space|Tab)\b");

        public static string Prompt(string source, string translated)
        {
            if (!Custom || string.IsNullOrEmpty(source) || string.IsNullOrEmpty(translated)) return translated;
            string Replace(string key) => key switch
            {
                "WASD" => Labels("W A S D").Replace(" ", ""),
                "W A S D" => Labels(key),
                _ => Label(key)
            };
            if (source == translated) return hints.Replace(source, m => Replace(m.Value));
            if (!hints.IsMatch(source)) return translated;
            var keys = new HashSet<string>();
            foreach (Match m in hints.Matches(source)) keys.Add(m.Value);
            // Resolve all original keys in one pass so a newly assigned letter is never remapped twice.
            string result = tokens.Replace(translated, m => keys.Contains(m.Value) ? Replace(m.Value) : m.Value);
            if (keys.Contains("WASD")) result = result.Replace("WASD", Replace("WASD"));
            if (keys.Contains("Space") && For(KeyCode.Space) != KeyCode.Space)
            {
                // Chinese and Japanese captions already contain the script's invisible word breaks.
                string local = LanguageScript.Set(GameLanguage.Say("Space"), GameLanguage.Code);
                if (local != "Space") result = result.Replace(local, Label("Space"), System.StringComparison.OrdinalIgnoreCase);
            }
            return result;
        }
    }

    /// <summary>
    /// The page of the shortcut keys (owner 2026-12-26): what every key and every press of the mouse does, in groups and all at one glance.
    /// K opens it, and so do the small keyboard under the map and the Esc menu. Click a key to change all its uses. A key that comes new into the game belongs
    /// on it; KeysWindowTests reads the code and asks for it. The game stands still while it is open.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class KeysWindow : MonoBehaviour
    {
        public const string CanvasName = "KeysCanvas", Click = "Click", RightClick = "RightClick", Wheel = "Wheel";
        public const KeyCode Key = KeyCode.K;
        private const int Order = short.MaxValue - 7;
        private const float High = 846f, Side = 36f, Top = 88f, Between = 18f, Inside = 22f, Beside = 12f, HeadHigh = 40f, RowHigh = 34f, CapHigh = 30f, Apart = 8f;

        public readonly struct Group
        {
            public readonly string Name;
            /// <summary>The keys, with a blank between them, and what they do.</summary>
            public readonly (string keys, string does)[] Lines;

            public Group(string name, params (string keys, string does)[] lines)
            {
                Name = name;
                Lines = lines;
            }
        }

        /// <summary>What stands on the page, column by column.</summary>
        public static readonly Group[][] Columns =
        {
            new[]
            {
                new Group("On foot",
                    ("W A S D", "Walk (arrow keys too)"), ("Space Click", "Attack"), ("E", "Use, open or pick up"), ("T", "Talk"), ("F", "Give a gift"),
                    ("Z", "Sit and rest, or get up"), ("P", "Propose marriage"), ("G", "Borrow gold from Ape"), ("Wheel PgUp PgDn", "Look closer or further"),
                    ("Home", "See as far as usual")),
                new Group("At the lake", ("F", "Cast the line"), ("Space", "Pull in the green"), ("Esc", "Stop fishing")),
                new Group("In a story", ("Space Click", "Go on"), ("Esc", "Skip")),
                new Group("At the nine bells", ("A W D", "Ring a bell (arrow keys too)")),
            },
            new[]
            {
                new Group("Windows",
                    ("I", "Bag"), ("Q", "Equipment"), ("J", "Swap hero"), ("B", "Recipe book"), ("H", "Crafting bench, when near"), ("Tab", "Decorations, farm and home"),
                    ("R", "Friends"), ("C", "City"), ("L", "Ledger"), ("O", "Merchant's Journal"), ("K", "This page"), ("Esc", "Close, or open the menu"), ("Click", "Hold and drag: move it")),
                new Group("Placing a building", ("RightClick", "Put it there"), ("Esc", "Back into the bag")),
            },
            new[]
            {
                new Group("With the mouse",
                    ("Click", "Bag: see what it is"), ("RightClick", "Bag: hold, wear or place it"), ("Click Click", "Bag: eat it, if it is food"),
                    ("RightClick", "Shop: see what it is"), ("Click", "At Robin's: see what it is"), ("RightClick", "Wardrobe: put in, take out"),
                    ("Click", "Crop or building: how it is")),
                new Group("Farm decorations", ("Click", "Put it there"), ("RightClick", "Turn it"), ("Click", "With a shovel: take it away")),
                new Group("Furniture at home", ("Click", "Pick it up, put it down"), ("Q R", "Turn it"), ("RightClick", "Put it away")),
            },
        };

        // Room for the keys and for the words of each column.
        private static readonly (float keys, float words)[] Rooms = { (168f, 236f), (84f, 284f), (72f, 284f) };
        private static KeysWindow window;

        private const string Hint = "Click a key to change it. Shared keys change together.";
        private KeyCode selected;
        private Text instruction;
        private readonly List<(string name, Text letter, Image cap)> caps = new();
        public static bool Capturing => IsOpen && window.selected != KeyCode.None;

        internal static void CancelOrClose()
        {
            if (Capturing) window.SelectKey(KeyCode.None);
            else Close();
        }

        private void SelectKey(KeyCode action)
        {
            selected = action;
            instruction.text = selected == KeyCode.None ? Hint : "Press a letter or number. Esc cancels.";
            foreach (var cap in caps)
            {
                bool chosen = selected == ShortcutKeys.Parse(cap.name);
                string key = ShortcutKeys.Label(cap.name);
                cap.letter.text = chosen ? "?" : key == "Home" ? key + LanguageScript.Joint : key;
                cap.cap.color = chosen ? new Color(1f, .78f, .35f) : Color.white;
            }
        }

        private void Update()
        {
            if (!Capturing || !Input.anyKeyDown) return;
            for (int code = 'a'; code <= 'z'; code++) if (Input.GetKeyDown((KeyCode)code)) { Accept((KeyCode)code); return; }
            for (int code = '0'; code <= '9'; code++) if (Input.GetKeyDown((KeyCode)code)) { Accept((KeyCode)code); return; }
            if (Input.GetKeyDown(selected)) Accept(selected);
            else if (!Input.GetKeyDown(KeyCode.Escape) && !Input.GetMouseButtonDown(0))
                instruction.text = "Key unavailable. Try another key or Esc.";
        }

        internal void Accept(KeyCode key)
        {
            ShortcutKeys.Consume();
            if (ShortcutKeys.TryBind(selected, key)) SelectKey(KeyCode.None);
            else instruction.text = "Key unavailable. Try another key or Esc.";
        }

        private Canvas canvas;

        public static bool IsOpen => window && window.canvas.gameObject.activeSelf;

        public static void Open()
        {
            if (IsOpen) return;
            if (!window)
            {
                var host = new GameObject(nameof(KeysWindow));
                DontDestroyOnLoad(host);
                window = host.AddComponent<KeysWindow>();
                window.Build();
            }
            MenuPause.Hold();
            window.canvas.gameObject.SetActive(true);
            window.SelectKey(KeyCode.None);
        }

        public static void Close()
        {
            if (!IsOpen) return;
            window.canvas.gameObject.SetActive(false);
            MenuPause.Release();
        }

        private void OnDestroy()
        {
            GameLanguage.Changed -= Renew;
            if (canvas && canvas.gameObject.activeSelf) MenuPause.Release();
        }

        /// <summary>The keys and lines are cut to the length of the words, so another language needs another page.</summary>
        private void Renew()
        {
            window = null;
            Destroy(gameObject);
        }

        private void Build()
        {
            GameLanguage.Changed += Renew;
            canvas = PixelUi.Overlay(transform, CanvasName, Order);
            canvas.gameObject.SetActive(false);
            PixelUi.Stretch(PixelUi.Box(canvas.transform, "Dim", PixelUi.Dim).rectTransform);
            float wide = Side * 2f - Between;
            foreach ((float keys, float words) in Rooms) wide += Wide(keys, words) + Between;

            Image sheet = PixelUi.Frame(canvas.transform, "Sheet", PixelUi.Skin.Window);
            RectTransform page = sheet.rectTransform;
            page.anchorMin = page.anchorMax = page.pivot = new Vector2(.5f, .5f);
            page.sizeDelta = new Vector2(wide, High);
            PixelUiWindow.Hang(sheet);
            Image ribbon = PixelUi.Frame(page, "Ribbon", PixelUi.Skin.Ribbon);
            PixelUi.At(ribbon, 0f, 0f, wide, 72f);
            Text title = PixelUi.Label(ribbon.transform, "Title", "Shortcut Keys", PixelUi.TitleText, PixelUi.Cream, TextAnchor.MiddleCenter);
            PixelUi.Stretch(title.rectTransform, 0f, 0f, 0f, 4f);
            PixelUiInk.Shade(title);
            Button close = PixelUi.Press(page, "Close", "X", PixelUi.Skin.Red);
            PixelUi.At(close, wide - 70f, 8f, 52f, 52f);
            close.onClick.AddListener(Close);
            instruction = PixelUi.Label(page, "Instruction", Hint, PixelUi.BodyText, PixelUi.Ink, TextAnchor.MiddleLeft);
            PixelUi.At(instruction, Side, High - 86f, wide - Side * 2f - 300f, 54f);
            Button reset = PixelUi.Press(page, "ResetKeys", "Restore default keys", PixelUi.Skin.Green);
            PixelUi.At(reset, wide - Side - 282f, High - 86f, 282f, 54f);
            reset.onClick.AddListener(() => { ShortcutKeys.Reset(); SelectKey(KeyCode.None); });

            float x = Side;
            for (int i = 0; i < Columns.Length; i++)
            {
                (float keys, float words) = Rooms[i];
                Image well = PixelUi.Frame(page, "Column" + i, PixelUi.Skin.Well);
                PixelUi.At(well, x, Top, Wide(keys, words), High - Top - 94f);
                x += Wide(keys, words) + Between;
                float y = 10f;
                foreach (Group group in Columns[i])
                {
                    Head(well.transform, group.Name, y, Wide(keys, words));
                    y += HeadHigh;
                    foreach ((string these, string does) in group.Lines)
                    {
                        float at = Inside;
                        foreach (string key in these.Split(' ')) at += Draw(well.transform, key, at, y + 2f) + 4f;
                        PixelUi.At(PixelUi.Label(well.transform, "Does", does, PixelUi.BodyText, PixelUi.Ink), Inside + keys + Beside, y, words, RowHigh);
                        y += RowHigh;
                    }
                    y += Apart;
                }
            }
        }

        private static float Wide(float keys, float words) => Inside + keys + Beside + words + Inside;

        private static void Head(Transform on, string words, float y, float wide)
        {
            Text head = PixelUi.Label(on, "Group", words, PixelUi.HeadText, PixelUi.InkGold);
            float length = LanguageText.Wide(head);
            PixelUi.At(head, Inside, y, length + 8f, HeadHigh);
            PixelUi.At(PixelUi.Frame(on, "Line", PixelUi.Skin.Line), Inside + length + 14f, y + HeadHigh * .5f - 1f, wide - Inside * 2f - length - 14f, 6f);
        }

        /// <summary>One raised key with its letter, or the mouse with the part that is meant lit up; returns how wide it is.</summary>
        private float Draw(Transform on, string key, float x, float y)
        {
            string picture = key switch { Click => "mouse-left", RightClick => "mouse-right", Wheel => "mouse-wheel", _ => null };
            if (picture != null)
            {
                PixelUi.At(PixelUi.Icon(on, key, PixelUi.Picture(picture)), x, y - 1f, 26f, 32f);
                return 26f;
            }
            string original = key;
            if (key == "Home") key += LanguageScript.Joint;                                             // the key, not the place on the map: two rows in the lists of words
            Image cap = PixelUi.Frame(on, "Cap", PixelUi.Skin.Cap);
            Text letter = PixelUi.Label(cap.transform, "Letter", key, PixelUi.BodyText, PixelUi.Ink, TextAnchor.MiddleCenter);
            PixelUi.Stretch(letter.rectTransform, 2f, 1f, 2f, 7f);
            float wide = Mathf.Max(CapHigh + 2f, Mathf.Ceil(LanguageText.Wide(letter)) + 22f);
            PixelUi.At(cap, x, y, wide, CapHigh);
            KeyCode action = ShortcutKeys.Parse(original);
            if (action != KeyCode.None)
            {
                caps.Add((original, letter, cap));
                cap.raycastTarget = true;
                var button = cap.gameObject.AddComponent<Button>();
                button.targetGraphic = cap;
                button.navigation = new Navigation { mode = Navigation.Mode.None };
                button.onClick.AddListener(() => SelectKey(action));
            }
            return wide;
        }
    }
}
