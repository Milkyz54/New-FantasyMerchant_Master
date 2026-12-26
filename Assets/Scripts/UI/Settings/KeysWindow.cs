using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// The page of the shortcut keys (owner 2026-12-26): what every key and every press of the mouse does, in groups and all at one glance.
    /// K opens it, and so do the small keyboard under the map and the Esc menu. It only tells. A key that comes new into the game belongs
    /// on it; KeysWindowTests reads the code and asks for it. The game stands still while it is open.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class KeysWindow : MonoBehaviour
    {
        public const string CanvasName = "KeysCanvas", Click = "Click", RightClick = "RightClick", Wheel = "Wheel";
        public const KeyCode Key = KeyCode.K;
        private const int Order = short.MaxValue - 7;
        private const float High = 774f, Side = 36f, Top = 88f, Between = 18f, Inside = 22f, Beside = 12f, HeadHigh = 40f, RowHigh = 34f, CapHigh = 30f, Apart = 8f;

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
            },
            new[]
            {
                new Group("Windows",
                    ("I", "Bag"), ("Q", "Equipment"), ("J", "Swap hero"), ("B", "Recipe book"), ("H", "Crafting bench, when near"), ("Tab", "Decorations, farm and home"),
                    ("R", "Friends"), ("C", "City"), ("L", "Ledger"), ("K", "This page"), ("Esc", "Close, or open the menu"), ("Click", "Hold and drag: move it")),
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

            float x = Side;
            for (int i = 0; i < Columns.Length; i++)
            {
                (float keys, float words) = Rooms[i];
                Image well = PixelUi.Frame(page, "Column" + i, PixelUi.Skin.Well);
                PixelUi.At(well, x, Top, Wide(keys, words), High - Top - 22f);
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
        private static float Draw(Transform on, string key, float x, float y)
        {
            string picture = key switch { Click => "mouse-left", RightClick => "mouse-right", Wheel => "mouse-wheel", _ => null };
            if (picture != null)
            {
                PixelUi.At(PixelUi.Icon(on, key, PixelUi.Picture(picture)), x, y - 1f, 26f, 32f);
                return 26f;
            }
            if (key == "Home") key += LanguageScript.Joint;                                             // the key, not the place on the map: two rows in the lists of words
            Image cap = PixelUi.Frame(on, "Cap", PixelUi.Skin.Cap);
            Text letter = PixelUi.Label(cap.transform, "Letter", key, PixelUi.BodyText, PixelUi.Ink, TextAnchor.MiddleCenter);
            PixelUi.Stretch(letter.rectTransform, 2f, 1f, 2f, 7f);
            float wide = Mathf.Max(CapHigh + 2f, Mathf.Ceil(LanguageText.Wide(letter)) + 22f);
            PixelUi.At(cap, x, y, wide, CapHigh);
            return wide;
        }
    }
}
