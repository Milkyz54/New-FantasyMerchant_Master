using System;
using UnityEngine;

namespace FantasyMerchant.Pearlmere
{
    /// <summary>One thing to do in the story. When it is met, what it does is played in order, and the save remembers the next one.</summary>
    public sealed class PearlStep
    {
        public readonly string Id, Goal;
        public readonly int Round;
        /// <summary>Where one has to go. With somebody to talk to, their place counts.</summary>
        public Vector2 At;
        public float Reach = 3f;
        /// <summary>It is in the throne room.</summary>
        public bool Hall;
        /// <summary>Whom to talk to: one of them, or as many as <see cref="Need"/> says. Empty: being there is enough.</summary>
        public string[] Who = Array.Empty<string>();
        public int Need = 1;
        /// <summary>What happens, one word and its value each: talk, stage, song, catch, hand, hush, clue, paid, back, ask, choose, to, gate, hall, quake, end, gift, rest.</summary>
        public string[] Do = Array.Empty<string>();
        /// <summary>For more than one person: what each of them does.</summary>
        public string[][] Each;
        /// <summary>Who stands somewhere else than at home meanwhile: "who x y", or "who" alone for nowhere.</summary>
        public string[] Cast = Array.Empty<string>();
        /// <summary>The step waits for another day.</summary>
        public bool Rest;

        public PearlStep(int round, string id, string goal) => (Round, Id, Goal) = (round, id, goal);
    }

    /// <summary>
    /// The five evenings of Pearlmere, as a list. <see cref="PearlTale"/> plays it. The first steps are at sea, beside Mermaid Shoal.
    /// </summary>
    public static class PearlStory
    {
        public const string Listen = "shoal", Pearl = "pearl", Dive = "dive";

        private const string AtSquare = "Stand by the fountain on Lantern Square.";

        /// <summary>Everybody round the fountain.</summary>
        private static readonly string[] Gathered =
        {
            "pip -3.4 -2.6", "bibb 3.2 -2.8", "murrow -5 -.6", "brine 5.2 -.8", "cowrie -6.4 1.6", "puff 6.6 1.4", "post 1.8 -4.2", "ottoline 7.6 3.2", "veil -7.4 3.6", "dulse -2.2 -4.4", "galen 5 5.4", "glim -5 5.2", "lune 2.8 -5.8", "silk 6 -4.4", "eelkid 4.6 -4.8",
        };

        private static string[] Also(params string[] more)
        {
            var all = new string[more.Length + Gathered.Length];
            more.CopyTo(all, 0);
            Gathered.CopyTo(all, more.Length);
            return all;
        }

        public static readonly PearlStep[] Steps =
        {
            new(0, Listen, "Somebody is singing at Mermaid Shoal."),
            new(0, Pearl, "Bring Nerissa two Crystals, a Starfish and a Seashell."),
            new(0, Dive, "Take Nerissa’s hand, between 15:00 and 20:00."),

            // ---- the first evening: the eleventh laugh ----
            new(1, "r1_gate", "Follow the old road to the Sea Gate.")
            {
                At = new Vector2(0f, -19.6f), Reach = 2.6f, Cast = new[] { "needle 0 -15.6" }, Do = new[] { "talk gate", "stage gate", "gate", "to 0 -9.2" },
            },
            new(1, "r1_sisters", "Go up to Lantern Square.")
            {
                At = new Vector2(0f, -4.6f), Reach = 3.4f, Cast = Also("maelis 0 -2.2"), Do = new[] { "talk sisters" },
            },
            new(1, "r1_feast", "Talk to five people of the city.")
            {
                Who = new[] { "pip", "cowrie", "murrow", "bibb", "ottoline", "post", "veil", "dulse", "lune", "galen" }, Need = 5,
            },
            new(1, "r1_glim", "Find Glim on the western road.") { Who = new[] { "glim" }, Cast = new[] { "glim -28 3.4" }, Do = new[] { "talk glim" } },
            new(1, "r1_hush", AtSquare)
            {
                At = new Vector2(-.6f, -4.2f), Reach = 3.4f, Cast = Gathered, Do = new[] { "talk glimthere", "hush 0", "talk hush1", "rest" },
            },
            new(1, "r1_rest", "Go up the Stair of Air. Come back on another evening.") { Rest = true },

            // ---- the second: the page thief ----
            new(2, "r2_market", "Ask at the market why it is closed.")
            {
                Who = new[] { "galen" }, Cast = new[] { "galen 18.8 5.8", "silk 20.2 6.6", "ottoline 21.4 8.6" }, Do = new[] { "talk market" },
            },
            new(2, "r2_silk1", "Catch Silk!") { At = new Vector2(28.4f, -9f), Reach = 1.9f, Cast = new[] { "silk 28.4 -9 dash" }, Do = new[] { "catch 1", "talk silk1" } },
            new(2, "r2_silk2", "Catch Silk! She went to the kelp.") { At = new Vector2(14.6f, -8f), Reach = 1.9f, Cast = new[] { "silk 14.6 -8 dash" }, Do = new[] { "catch 2", "talk silk2" } },
            new(2, "r2_silk3", "Catch Silk! She went to the bakery.")
            {
                At = new Vector2(-12.2f, -6.9f), Reach = 1.9f, Cast = new[] { "silk -12.2 -6.9 dash", "eelkid -10 -7.6", "ottoline -14.2 -8.2" }, Do = new[] { "catch 3", "clue Page", "talk silk3", "hush 1", "talk hush2" },
            },
            new(2, "r2_book", "Look into Ottoline’s sales book.") { Who = new[] { "ottoline" }, Do = new[] { "clue SalesBook", "talk salesbook", "ask 7", "talk asked7", "rest" } },
            new(2, "r2_rest", "Go up the Stair of Air. Come back on another evening.") { Rest = true },

            // ---- the third: two chairs ----
            new(3, "r3_door", "Ask Sir Needle to let you into the Tide Palace.") { Who = new[] { "needle" }, Cast = new[] { "needle 1.8 11.8" }, Do = new[] { "talk palacedoor", "hall" } },
            new(3, "r3_painting", "Look at the old painting in the throne room.") { Hall = true, At = new Vector2(-5f, 68.4f), Reach = 1.9f, Do = new[] { "clue Painting", "talk painting" } },
            new(3, "r3_queen", "Talk to Queen Maelis.") { Hall = true, Who = new[] { "maelis" }, Do = new[] { "talk queen" } },
            new(3, "r3_pool", "Find Lune at the Quiet Pool.")
            {
                Who = new[] { "lune" }, Cast = new[] { "lune -31 3.6" }, Do = new[] { "talk pool", "song 3", "stage eye", "talk poolsung" },
            },
            new(3, "r3_page", "The bell rang in the palace. Go to the Queen.")
            {
                Hall = true, Who = new[] { "maelis" }, Cast = new[] { "brine 3.4 66.8" }, Do = new[] { "talk line", "stage page", "clue Line", "paid Name", "ask 8", "talk asked8", "stage " + PearlSeat.Chair, "talk scales", "rest" },
            },
            new(3, "r3_rest", "Go up the Stair of Air. Come back on another evening.") { Rest = true },

            // ---- the fourth: the blue pan ----
            new(4, "r4_brine", "Talk to Brine at the tide board.") { Who = new[] { "brine" }, Do = new[] { "talk brine" } },
            new(4, "r4_debts", "Buy back what was paid: Bibb, Brine, Queen Maelis.")
            {
                Who = new[] { "bibb", "brine", "maelis" }, Need = 3, Cast = new[] { "bibb -10.5 5.2", "pip -8.4 3.9", "cowrie -12.8 3.8", "post -6.4 5.4", "silk -4.2 -4.4", "eelkid -1.8 -4.6" },
                Each = new[] { new[] { "talk joke", "back Laughter" }, new[] { "talk pan", "stage " + PearlSeat.Pan, "back Blue", "talk panafter" }, new[] { "talk name", "hand 3", "back Name", "talk nameafter" } },
            },
            new(4, "r4_balance", AtSquare) { At = new Vector2(0f, -4.6f), Reach = 3.4f, Cast = Also("maelis 0 -2.4"), Do = new[] { "talk balance", "rest" } },
            new(4, "r4_rest", "Go up the Stair of Air. Come back on another evening.") { Rest = true },

            // ---- the fifth: the night the lake stood up ----
            new(5, "r5_waking", AtSquare)
            {
                At = new Vector2(0f, -4.6f), Reach = 3.4f, Cast = Also("maelis 0 -2.4"),
                Do = new[] { "quake", "talk waking", "talk " + PearlSeat.Promise, "choose", "stage rise", "stage ending", "stage loaf", "end", "stage " + PearlSeat.Morning, "stage " + PearlSeat.Rings, "talk after", "talk burn", "gift" },
            },
        };

        public static PearlStep Of(string id) => Array.Find(Steps, one => one.Id == id);

        public static int Index(string id) => Array.FindIndex(Steps, one => one.Id == id);

        /// <summary>The step a log is at; null when the story is told.</summary>
        public static PearlStep Now(PearlLog log) => log.Told ? null : string.IsNullOrEmpty(log.at) ? Steps[0] : Of(log.at) ?? Steps[0];

        /// <summary>On to the next step.</summary>
        public static void Next(PearlLog log)
        {
            var now = Now(log);
            if (now == null) return;
            int i = Index(now.Id) + 1;
            log.at = i < Steps.Length ? Steps[i].Id : now.Id;
        }

        /// <summary>Whether the story has come at least this far.</summary>
        public static bool Past(PearlLog log, string id) => log.Told || Index(Now(log).Id) > Index(id);

        /// <summary>The Sea Gate stands open from the first evening on.</summary>
        public static bool GateOpen(PearlLog log) => Past(log, "r1_gate");

        /// <summary>A round that was finished on an earlier day lets the next one begin. Called when somebody comes into the city.</summary>
        public static bool Wake(PearlLog log, int day)
        {
            if (Now(log) is not { Rest: true } || day <= log.restDay) return false;
            Next(log);
            return true;
        }

        // ---- the two questions ----

        public static readonly PearlQuestion[] Questions =
        {
            new() { Number = 7, Words = PearlWords.Question7, Hint = PearlWords.Hint7, Names = new[] { "silk", "brine", "maelis", "nerissa" }, Right = "maelis", First = PearlClue.Receipt, Second = PearlClue.SalesBook },
            new() { Number = 8, Words = PearlWords.Question8, Hint = PearlWords.Hint8, Names = new[] { "pip", "nerissa", "lune", PearlWords.You }, Right = "nerissa", First = PearlClue.Line, Second = PearlClue.Painting },
        };
    }

    public sealed class PearlQuestion
    {
        public int Number;
        public string Words, Hint, Right;
        public string[] Names;
        public PearlClue First, Second;

        public bool Fits(string name, PearlClue one, PearlClue other) => name == Right && (one == First && other == Second || one == Second && other == First);
    }
}
