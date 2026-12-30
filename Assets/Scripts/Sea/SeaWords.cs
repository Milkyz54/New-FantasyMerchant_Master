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

        // ---- fishing over the rail (round 7B) -----------------------------------------------------------------------------------

        public const string WhaleRoad = "The Whale Road", RedMargin = "Red Margin Waters", OpenWater = "Open water", WaterLine = "{0} · Waves {1}";

        public const string FishHot = "Too hot to bite much.", FishSunny = "Clear water, calm fish.", FishCloudy = "Grey skies. They come up a little.",
            FishRain = "Rain brings them up.", FishDownpour = "Heavy rain: more rare ones, and a wild bar.", FishStorm = "A storm! Rare ones are up, if you can hold the rod.",
            FishFog = "Fog. Something shines down there.", FishWind = "Strong wind. The bar sways with the boat.", FishCold = "Cold water. They take their time.";

        public const string Special = "Special Catch!", New = "New in the Sea Book", Record = "Longest yet!", Long = "{0} cm", Longest = "Longest {0} cm", Times = "Caught {0}",
            Pays = "Noland pays {0} G", GoOn = "Go on", Litter = "Litter. Noland trades ten for bait.", Tomorrow = "It says: tomorrow, {0}.",
            HoldUp = "[You hold it up. The fish looks proud of you.]", WellDone = "Zzz… well done… zzz… wrong button, though.", ShowWake = "Show Wake";

        /// <summary>What the captain says to a special one that is held under his nose.</summary>
        public static string Shown(string art) => art switch
        {
            "manta" => "Zzz… one star is missing… zzz… I have it.", "receipt" => "Zzz… I never signed that… zzz.", "mirror" => "Zzz… tell him to stop copying me… zzz.",
            "sailfish" => "Zzz… good evening… zzz.", "dragon" => "Zzz… not in front of Ink… zzz.", "oyster" => "Zzz… fare is 100 G, Your Majesty… zzz.", _ => WellDone,
        };

        public const string Book = "Sea Book", ReadBook = "Read the Sea Book", BookCount = "Sea Book {0} of {1}", NotMet = "Not met yet";

        public const string PurseLeft = "Noland has {0} G left until the next tide.", PurseEmpty = "“The money comes in with the tide.”", Traded = "Noland gives you 1 {0}.",
            Trade = "Barter", KelpTrade = "3 Ribbon Kelp", KelpTradeLine = "for 1 Silver Bait", LitterTrade = "10 pieces of litter", LitterTradeLine = "for 1 Basic Bait · {0} in the bag";

        // Things for the house, and sails, that he makes of a fish somebody would rather keep.
        public const string BuiltOfOne = "built from {0} {1}", BuiltOfTwo = "built from {0} {1} and {2} {3}", Built = "Noland sends it home for you: {0}",
            SailsMade = "New sails for the Maybe Tuesday! The evening is sewn in.", Builds = "Noland builds from {0}: {1}", BuildsWith = "Noland needs it for: {0}";

        // ---- who comes by (round 7C) ---------------------------------------------------------------------------------------------

        public const string Redmargin = "Redmargin", TalkSamut = "Talk to Samut", Bells = "[Small bells are coming nearer over the water.]", SamutHail = "Ahoy! Is anybody here punctual?",
            InkGoes = "We must go. If we stay, we’ll be on time for something.", InkSighs = "[Ink sighs at you. It smells of seaweed and reproach.]",
            Favour = "Ink’s Favour", FavourRuns = "Ink’s Favour {0}", FavourRests = "Ink’s Favour {0} (resting)", FavourOver = "[The bells are quiet again.]",
            InkQuote = "“He is looking at your bag.”", InkWants = "He wants", InkShells = "{0} Seashells (you have {1})", InkLasts = "It lasts", InkLastsLine = "1:00, while your line is in the water",
            InkBrings = "It brings", InkBringsLine = "a special fish, 7 times in 10", OfferShells = "Offer 3 Seashells", JustTalk = "Just talk";

        public const string Fleet = "The Overdue Fleet", Accordion = "[An accordion, somewhere out at sea. Every gull remembers an appointment.]", HideReceipts = "Zzz… hide the receipts… zzz.",
            TakeWheelNow = "Take the wheel!", NotTheirs = "Not their district: {0}", TheNarrows = "The Narrows", RowedHome = "The Overdue Fleet rows you home. Very politely.",
            YouAreOverdue = "You are overdue!", OverdueEcho = "Overdue!", NotPirates = "We are not pirates! We are a tax office that floats.", FloatsEcho = "That floats.",
            District = "Different district!", DistrictEcho = "District.", HoursOver = "Office hours are over! We shall remember this!", HoursEcho = "Remember this.";

        // ---- Amberlake's beach, and small things to look at (round 7C) -------------------------------------------------------------

        public const string TalkTully = "Talk to Tully", TullyNews = "News! Fresh news! Some of it happened!", TullyStory = "One story a day. This one is still warm.",
            NewsBelieved = "[The whole beach believes it. Noland pays 10% more for five of them today.]", TullyPrice = "each · {0} in the bag · {1} at Tully’s price";

        /// <summary>The news of a morning on which the boat comes; {0} is the name of a fish.</summary>
        public static readonly string[] News =
        {
            "Buy {0} today! Tomorrow it will be illegal. Or cheaper. One of those.",
            "{0}! A duke asked for it at dawn. He had no shoes on, so it must be true.",
            "The doctor says: {0}, twice a day. Not my doctor. A doctor.",
            "Have you heard? {0} is out of fashion in the city. So everybody here wants it.",
            "{0}! My cousin kept one under the pillow and dreamed of money. Small money. But still.",
        };

        public const string NolandSea = "“The sea and I had a disagreement.”", NolandWriting = "“This one has writing on it. I’ll pay for the fish. I won’t read it.”",
            NolandBoots = "“See any boots out there? Right foot. …No reason.”", NolandBoot = "“That is a right one. …Leave it here. No reason.”",
            NolandIdea = "“Don’t sell that one yet. I have an idea. And nails.”";

        public const string LookWall = "Look at the wall", Dust = "[A clean spot in the dust. It has the shape of a pair of scissors.]", Spyglass = "Look through the spyglass",
            NeverLate = "That boat has never been late. It has never been expected, either.", SkyOn = "Zzz… somebody left the sky on.", OnlyPunctual = "Don’t be afraid! He only bites people who are punctual.",
            FishAreFine = "Your fish are fine. I asked them.", NoFishAtAll = "You lost no fish. You had none.",
            Teacups = "[Two cups on the lighthouse’s window sill. One of them is still steaming.]", FarOff = "[Water, and more water. Far off, a gull is looking back at you.]", TheGull = "Look at the gull";

        /// <summary>The captain's log at the foot of the Sea Book, another line on every trip. The day is always the same.</summary>
        public static readonly string[] Logbook =
        {
            "Captain’s log. Tuesday. The sea was where we left it.",
            "Captain’s log. Tuesday. One passenger. Wide awake. Suspicious.",
            "Captain’s log. Tuesday. A passenger gave the boat its name and knocked twice on the rail.",
            "Captain’s log. Tuesday. The lighthouse has a visitor. The lighthouse denies it.",
            "Captain’s log. Tuesday. Found a boot. A right one. Put it back.",
            "Captain’s log. Tuesday. Interest has grown again.",
            "Captain’s log. Tuesday. Checked my eyelids. No leaks.",
        };

        // What is left of the city's story out here.
        public const string HerTail = "[A tail, as wide as a street. It waves once.]", BigSeal = "Zzz… big seal… zzz.", SongBelow = "[20:59. Far below, a whole town is singing.]",
            FathomTurned = "Fathom turned over last night. We all rolled to the left.", FathomCameBy = "Fathom came by yesterday. The whole street waved.", FloorSighed = "The floor sighed last night. Nobody mentions it.";

        /// <summary>What friends from below call up to the rail.</summary>
        public static readonly string[] Guests =
        {
            "Look who floats! It’s you!",
            FathomTurned,
            "Is it always this bright up here?",
            "Tell your captain: still not seals.",
            "Bring bread next time. Or don’t. We have bread.",
        };

        public static string TierName(SeaTier tier) => tier switch
        {
            SeaTier.Uncommon => "Uncommon", SeaTier.Rare => "Rare", SeaTier.Special => "Special", SeaTier.Trash => "Litter", _ => "Common",
        };

        /// <summary>What the receipt fish has written on it, one line a fish.</summary>
        public static readonly string[] ReceiptLines =
        {
            "ONE MINUTE. PAID IN FULL.",
            "TIME OF SALE: 20:59.",
            "ONE BLANK PAGE. BUYER: [illegible]",
            "BUYER WORE SOMETHING POINTED.",
            "CUSTOMER KNOCKED TWICE.",
            "NO RETURNS. THANK YOU. PLEASE FORGET US.",
        };

        /// <summary>The letters in the isopod's bag. The last one is addressed to the player.</summary>
        public static readonly string[] Letters =
        {
            "“Whoever moved the moon: please put it back where it was.”",
            "“Dear Mother, the sea bed is softer than ours. Send socks.”",
            "“Sir, your ship is parked on my garden. It has been forty years.”",
            "“To the bakery on the old street: one loaf, please. I will wait.”",
            "“To the lighthouse: stop winking. I am married.”",
            "“Dear sister, I looked for your street. It was gone. I looked again.”",
            "“To the captain: you are asleep. This can wait.”",
            "“To the one who went down first: there is always bread now.”",
        };

        /// <summary>What Old Uncle Coelacanth remembers, in turn.</summary>
        public static readonly string[] Uncle =
        {
            "“There was a town down there, grandchild. It had eleven bakers.”",
            "“The mer-folk came up on market days, grandchild. They paid in songs.”",
            "“Then somebody wrote something down, grandchild. That is how it goes.”",
        };

        public static string SkyName(Environment.SkyKind sky) => sky switch
        {
            Environment.SkyKind.Hot => "great heat", Environment.SkyKind.Cloudy => "clouds", Environment.SkyKind.Drizzle => "drizzle", Environment.SkyKind.Rain => "rain",
            Environment.SkyKind.HeavyRain => "heavy rain", Environment.SkyKind.Storm => "a storm", Environment.SkyKind.ThinFog or Environment.SkyKind.ThickFog => "fog",
            Environment.SkyKind.Cool => "a strong wind", Environment.SkyKind.Cold => "frost", Environment.SkyKind.LightSnow or Environment.SkyKind.HeavySnow => "snow", _ => "sun",
        };

        /// <summary>The wind as the boarding card names it.</summary>
        public static string WindName(int waves) => waves switch { >= 4 => Wild, 3 => Strong, 2 => Fresh, _ => Light };
    }
}
