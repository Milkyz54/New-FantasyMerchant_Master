using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// The language the player reads (owner 2026-12-27). The game itself goes on thinking, saving and testing in English; only what is drawn is said in the
    /// chosen language, so nothing in a save or in the rules changes with it. Kept on this machine beside the other settings. While English is chosen
    /// none of this does anything. The words stand in Resources/Languages, how they are drawn in <see cref="LanguageText"/>.
    /// </summary>
    public static class GameLanguage
    {
        public const string Key = "FantasyMerchant_Language_v1", English = "en", Thai = "th";

        public readonly struct Tongue
        {
            /// <summary>The head of its column in the tables.</summary>
            public readonly string Code;

            public Tongue(string code) => Code = code;

            /// <summary>What it is called in itself, for the one who reads nothing else.</summary>
            public string Name => Called(Code);
        }

        public static readonly Tongue[] All = { new(English), new("zh-Hans"), new("zh-Hant"), new(Thai), new("ko"), new("ja"), new("es"), new("ru"), new("nl"), new("de") };

        private static int now = -1;
        private static LanguageBook book;
        private static Dictionary<string, string> called;

        /// <summary>Another language was chosen; windows that were cut to the length of their words have to be made anew.</summary>
        public static event Action Changed;

        /// <summary>The place of the chosen language in <see cref="All"/>.</summary>
        public static int Now
        {
            get
            {
                if (now < 0) Open(Place(PlayerPrefs.GetString(Key, English)));
                return now;
            }
        }

        public static string Code => All[Now].Code;

        /// <summary>English: the words are drawn as they are.</summary>
        public static bool Plain => Now == 0;

        /// <summary>The tables of the chosen language, or nothing for English.</summary>
        public static LanguageBook Book => Now == 0 ? null : book;

        /// <summary>The player has chosen this one. It is remembered.</summary>
        public static void Choose(int place)
        {
            place = Mathf.Clamp(place, 0, All.Length - 1);
            PlayerPrefs.SetString(Key, All[place].Code);
            Speak(place);
        }

        /// <summary>Speaks it until the game is closed, without a word to the settings.</summary>
        public static void Speak(int place)
        {
            place = Mathf.Clamp(place, 0, All.Length - 1);
            if (place == Now) return;
            Open(place);
            LanguageSweep.Turn();
            Changed?.Invoke();
        }

        /// <summary>These English words in the chosen language, or as they are if no table knows them.</summary>
        public static string Say(string english) => Plain ? english : book.Say(english);

        /// <summary>The words as they are drawn: said, and with every sign of the script in its place.</summary>
        public static string Drawn(string english) => ShortcutKeys.Prompt(english, Plain ? english : book.Drawn(english));

        internal static bool NeedsRedraw => !Plain || ShortcutKeys.Custom;

        // Words that are not English stand in the tables only, these too: a row among the menus that no text of the game says.
        private static string Called(string code)
        {
            if (code == English) return "English";
            called ??= LanguageBook.Across("Menus", "This language");
            return called.TryGetValue(code, out string name) ? name : code;
        }

        private static int Place(string code)
        {
            for (int i = 0; i < All.Length; i++) if (All[i].Code == code) return i;
            return 0;
        }

        private static void Open(int place)
        {
            now = place;
            book = place == 0 ? null : LanguageBook.Read(All[place].Code);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Begin()
        {
            if (NeedsRedraw) LanguageSweep.Turn();
        }
    }
}
