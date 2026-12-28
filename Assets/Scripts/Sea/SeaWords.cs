namespace FantasyMerchant.Sea
{
    /// <summary>Everything that is said on and around the Maybe Tuesday (round 7A). Doc/Dev/Languages/words/Sea.txt holds the same lines in the other languages.</summary>
    public static class SeaWords
    {
        public const string Wake = "Captain Wake", You = "You", Boat = "Maybe Tuesday";

        public static readonly (string, string)[] FirstMeeting =
        {
            (Wake, "Zzz… fare is 100 G… zzz."),
            (You, "Are you asleep?"),
            (Wake, "Only the parts I’m not using."),
            (You, "Who steers?"),
            (Wake, "Press E and find out."),
        };

        public const string Private = "Private. Even from me.", Leaving = "Zzz… mind the island… zzz.", Late = "Zzz… supper soon… zzz.",
            Homeward = "Zzz… home. I know the way with my eyes shut.", Closed = "Zzz… eight to six… zzz.", Raid = "Zzz… not today. Something large is in town… zzz.",
            Poor = "Zzz… that is not 100 G… zzz.", Storm = "ZZZZ… ZZZZ… big ones coming… ZZZZ.", BowOn = "Zzz… nicely done… zzz.", Edge = "Zzz… the map ends there… zzz.";

        public static readonly string[] Mumbles =
        {
            "I don’t sleep. I check my eyelids for leaks.",
            "Zzz… left is the other right… zzz.",
            "Zzz… the lighthouse is winking at me… zzz.",
        };

        public const string TakeWheel = "Take the wheel", LetGo = "Let go of the wheel", WatchSunset = "Watch the sunset", KeepWatching = "Keep watching", Back = "Back to the boat",
            Interest = "[Interest looks at the sunset. Then at your lunch.]";

        public const string ClimbAboard = "Climb aboard", LetSleep = "Let him sleep", Quote = "Zzz… 100 G… zzz.", Sea = "Sea", Wind = "Wind", Fare = "Fare", Home = "Back by",
            Waves = "Waves {0}", FareLine = "100 G (way back included)", HomeLine = "22:00", Light = "Calm wind", Fresh = "Fresh wind", Strong = "Strong wind", Wild = "Wild wind",
            Nightpaw = "Nightpaw calls today, 14:00–17:00.", SailHome = "Sail home", HomeAsk = "Zzz… home already?… zzz.";

        /// <summary>The wind as the boarding card names it.</summary>
        public static string WindName(int waves) => waves switch { >= 4 => Wild, 3 => Strong, 2 => Fresh, _ => Light };
    }
}
