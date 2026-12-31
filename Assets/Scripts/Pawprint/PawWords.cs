using System;
using System.Collections.Generic;
using System.Reflection;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.Sea;
using UnityEngine;

namespace FantasyMerchant.Pawprint
{
    /// <summary>What is said in Pawprint Harbor. The talks are in Resources/Data/Pawprint.txt, the short words of the panels here.</summary>
    public static class PawWords
    {
        public const string File = "Data/Pawprint";

        private static Dictionary<string, List<PearlLine>> talks;

        public static IReadOnlyDictionary<string, List<PearlLine>> Talks
        {
            get
            {
                if (talks != null) return talks;
                var text = Resources.Load<TextAsset>(File);
                return talks = PearlWords.Read(text ? text.text : "");
            }
        }

        public static bool Has(string talk) => Talks.ContainsKey(talk);

        /// <summary>The lines of a talk, in a list of its own that others may be added to.</summary>
        public static List<PearlLine> Lines(string talk) => Talks.TryGetValue(talk, out var lines) ? new List<PearlLine>(lines) : new List<PearlLine>();

        /// <summary>One talk after another in the box with the faces, in the game's own dark wood.</summary>
        public static void Say(Action done, params string[] names)
        {
            var all = new List<PearlLine>();
            foreach (string one in names) all.AddRange(Lines(one));
            // Once he has said it himself, he is called by his name.
            if (SeaSaveBridge.Now.Paw.nibNamed) for (int i = 0; i < all.Count; i++) if (all[i].Who == PawPeople.Kitten) all[i] = new PearlLine { Who = PawPeople.Nib, Mood = all[i].Mood, Words = all[i].Words };
            if (all.Count > 0) PearlTalk.Play(all, done, null, true);
            else done?.Invoke();
        }

        /// <summary>A short line that is only told, without its brackets.</summary>
        public static string Told(string talk) => Talks.TryGetValue(talk, out var lines) && lines.Count > 0 ? lines[0].Words : "";

        // ---- places ---------------------------------------------------------------------------------------------------------------------

        public const string Harbor = "Pawprint Harbor", HarborPage = "Harbor Page", Kitten = "Little kitten", Nib = "Nib";

        // ---- the pier of the lake ----------------------------------------------------------------------------------------------------------

        public const string LookPrints = "Look at the wet prints", LookPlank = "Step on the pale plank", PutOut = "Put out the lamp", Prints = "[Someone walked up out of the lake. The planks are still wet this morning.]",
            TicketGot = "Wet Print Ticket. It is good until seven this evening.", TicketDry = "[The print on the ticket has dried. It is only paper now.]", WaitThree = "[Nothing but mist yet. The boat comes from three in the afternoon.]",
            BoardTitle = Harbor, BoardAsk = "“In you get. Mind your shoes.”", Fare = "Fare, there and back", FirstFree = "The first one is free", Hours = "Back by", HoursLine = "23:00 at the latest", GetIn = "Get in", NotToday = "Not today",
            NoGold = "Not enough gold.", WagonLeaves = "Nightpaw’s wagon leaves without you tonight.", Other = "Tonight", LampAgain = "[You light the lamp again.]", RaidLost = "[Everybody has other worries today. The print on the ticket has dried.]";

        // ---- the bells --------------------------------------------------------------------------------------------------------------------

        public const string BellsTitle = "Don’t look. Listen.", BellLeft = "[Bell, to the left.]", BellAhead = "[Bell, straight ahead.]", BellRight = "[Bell, to the right.]", Left = "Left", Ahead = "Straight on", Right = "Right", Again = "Hear it again",
            HoldSkip = "Hold {0} to let Oar find the way";

        public static string Bell(int way) => way == 0 ? BellLeft : way == 1 ? BellAhead : BellRight;

        // ---- in the town --------------------------------------------------------------------------------------------------------------------

        public const string TalkTo = "Talk to {0}", Pet = "Pet", Knock = "Knock", Look = "Look", Listen = "Listen", GoBack = "Ring for the boat", Enter = "Go in", Leave = "Go out", PickDew = "Pick up the word", LookDoor = "Look at the print",
            RegisterSpot = "Read the Landing Register", Drawer = "Open the drawer", Drink = "Drink from the fountain", RideWheel = "Ride the Whisker Wheel", RideRound = "Ride the swan", JoinDance = "Join the dance", Clap = "Clap along", Programme = "Read the board", FairStill = "[Nothing turns tonight. There is soot in every cup.]", BackTitle = "Home by boat", BackAsk = "“Sit facing me. As always.”", BackRow = "At Amberlake", BackGo = "Row home", Stay = "Stay a little",
            LastBoat = "[The harbor bell rings by itself. Oar has already cast off.]", Asleep = "[Smudge is asleep on the roof. One of his ears is not.]", MilkCold = "[Milk, cold and sweet. It does not get less.]", BottleFull = "[The bottle is full.]",
            ShutGrey = "[The stove is cold. Kettle is sitting in front of it, drying the same bowl again.]", ShutSoot = "[The scale is covered with a cloth. Biscuit is keeping watch over it.]", TallyShut = "[Nobody answers. Somebody inside turns a page.]",
            MoonSmall = "Moon with a sleeping cat", Sneeze = "[Achoo, somewhere in the fog.]", MeowAbove = "[Meow, from above.]", Purrs = "[It purrs.]", Silent = "[It is silent.]", Creak = "[Creak.]";

        public const string OneDoor = "[A wet paw print on the door, very straight and very neat.]", NinthRings = "[Nine.]", RegisterAgain = "[Arrived. Arrived. Arrived. The other column is clean.]", RegisterNames = "[New prints, all of them crooked. No two are alike.]",
            DrawerShut = "[The drawer sticks. It would be polite to ask Tansy first.]", DrawerEmpty = "[The drawer is empty. It smells of warm wood.]", FromFriend = "A present", TallyHouse = "Tally House";

        // ---- goals ------------------------------------------------------------------------------------------------------------------------

        public const string GoalMeet = "Meet the cats of the harbor", GoalBells = "Count the bells on Nine Bell Walk", GoalDoors = "Look at the prints on the doors", GoalDew = "Pick up the words that stay in the air", GoalJoin = "Harbor Page: put two words together",
            GoalBye = "Say goodbye to the little kitten", GoalShop = "Visit the smallest shop of the harbor", GoalSmudge = "Find Smudge", GoalSmudgeWakes = "Smudge wakes at seven in the evening", GoalAsk1 = "Harbor Page: what made the prints?",
            GoalAsk2 = "Harbor Page: why does Smudge wipe them?", GoalAsk3 = "Harbor Page: who signed first?", GoalTansy = "Talk to Tansy", GoalDrawer = "Look around in the Tally House", GoalSal = "Ask Sal about that night", GoalPepper = "Ask Pepper about that night",
            GoalThimble = "Listen to Thimble in her sleep", GoalSame = "Go to the kitchen with the little kitten", GoalOar = "Talk to Oar at the pier", GoalCircle = "Go to the square", GoalFinal = "Go to Kettle’s Galley", GoalNext = "Come back with the next fog",
            GoalTomorrow = "Think about it until tomorrow", GoalPrints = "Look at the prints on the pier", GoalLater = "Tansy is waiting for your answer";

        // ---- walking as a cat ---------------------------------------------------------------------------------------------------------------

        public const string PawWalk = "Paw Walk", WalkFollow = "Follow Smudge", WalkJump = "Jump", WalkListen = "Listen", WalkLook = "Look", WalkHold = "Hold {0} to listen", WalkLeave = "Esc: give the shadow back for now", WalkReturn = "Give the shadow back";

        // ---- the dream --------------------------------------------------------------------------------------------------------------------

        public const string DreamPush = "Push the three boxes under the bell", DreamClimb = "Climb up", DreamNames = "Whose step is it?", DreamNext = "Go on", DreamLeave = "Esc: wake up for now", DreamSit = "Go to her", DreamEnter = "Go into the dream", DreamNot = "Not yet",
            DreamTitle = "Tansy’s dream", DreamAsk = "Wake her gently", DreamRoom = "Room {0} of 3";

        // ---- the choice -------------------------------------------------------------------------------------------------------------------

        public const string ChooseTitle = "The stamp is in your hand", BreakIt = "Break the stamp", BreakLine = "Everybody gets their own name back. The fog grows thin, and the harbor can be seen from far away.",
            LetThem = "Let them choose", LetLine = "Everybody is asked, one by one. Some will be found again, and some would rather not be.", KeepIt = "Keep the stamp", KeepLine = "The harbor stays hidden. You keep the stamp, and you can give it back.",
            NotTonight = "Not tonight", NotLine = "Nothing changes. The question waits for another night.", Sure = "Is that your answer?", Yes = "Yes", StillThinking = "Still thinking";

        // ---- panels ----------------------------------------------------------------------------------------------------------------------

        public const string Give = "Give something", Trade = "Look at the counter", Nap = "Nap here  ({0} tokens)", NapAgain = "Nap here again", Bye = "See you", Back = "Back", Close = "Close", NothingToGive = "There is nothing in your bag that a cat would want.",
            GiveTitle = "What will it be?", Likes = "likes", Tokens = "Sprat tokens", Galley = "Kettle’s Galley", Exchange = "Sprat Exchange", ExchangeSign = "Biscuit, Master of Scales", LoftShop = "Net Loft", Buy = "Buy", Weigh = "Weigh one", SoldOut = "Yours already",
            Broth = "Fog Broth", BrothLine = "Stamina +{0}. One bowl for each visit.", Snack = "Sprat Snack", SnackLine = "A present every cat takes. {0} left tonight.", SnackHave = "You have {0}", ScaleLeft = "The scale holds {0} more tokens tonight", NoFish = "No fish in your bag that Biscuit weighs.",
            EachToken = "{0} tokens", OneToken = "1 token", BoughtFor = "It is waiting at home.", Knots = "Braids", NoGoldShort = "Not enough gold.", NoTokens = "Not enough tokens.";

        // ---- the page in the journal ------------------------------------------------------------------------------------------------------

        public const string TabWords = "Words", TabClues = "Clues", TabFriends = "Friends", TabLetters = "Letters", Bottle = "The bottle", BottleHint = "Choose two words that belong together.", Bounce = "They do not belong together. Nothing is lost.", Truths = "What the fog knew",
            Unknown = "?", PourBack = "Pour it back", ClueHint = "Two clues and one answer.", Answer = "That is my answer", NotIt = "That does not fit. Sleep on it, and try again tomorrow.", TryTomorrow = "Try again tomorrow.", Solved = "Solved", NoLetters = "No letter yet. Look into the box when it has rained.",
            StampKept = "The stamp is still warm.", NoFriends = "You have not met anybody yet.", Boats = "The boat has come for you {0} times.", NewClue = "New clue", NewWord = "A word in the bottle", NewTruth = "Now it is clear", Bag = "Sprat tokens: {0}";

        // ---- at the shelter ---------------------------------------------------------------------------------------------------------------

        public const string LookBox = "Look into the box", LookShelter = "Sit down for a moment", BoxEmpty = "[Only a dry blanket. It is warm.]", BoxWord = "[A word has kept dry in the box.]", BoxShut = "[The box is closed. Somebody inside is breathing.]", BoxLetter = "[There is a letter in the box. The paw print on it is crooked.]";

        // ---- naps -----------------------------------------------------------------------------------------------------------------------

        public const string NapSlide = "Slide the bowl to him", NapRow = "Row on the beat", NapKnot = "Tie three knots", NapCount = "Count them by ear", NapMatch = "Slide the two halves until they fit", NapLook = "Look up", NapSkip = "Esc: wake up", NapNight = "After the third bell", NapSun = "It was Tuesday", NapPlace = "Behind the Tally House",
            NapOne = "“Too hot. Wait with me.”", NapTwo = "“If I can see it, so can they.”", NapThree = "“One more knot, then sleep.”", NapFour = "“Don’t make me say it.”", NapFive = "“Oh. It was the same night.”", NapSix = "“Press here, she said. Or someone did.”";

        public static readonly string[] NapEnds = { NapOne, NapTwo, NapThree, NapFour, NapFive, NapSix };

        // ---- clues and questions --------------------------------------------------------------------------------------------------------------

        public static readonly string[] Clues = { "Twin Prints", "Smudged Net", "The Silent Print", "Return Column", "Warm Handle", "Old Mark" };

        public static readonly string[] ClueLines =
        {
            "Same tilt. Same gap. To the hair.", "Ink in the knots. Someone has been wiping.", "This one does not purr.", "Arrived. Arrived. Arrived. Never left.", "Worn where a paw would hold it.", "Her name was here. She scratched it out first.",
        };

        public static readonly string[] Questions = { "What made the prints on the doors?", "Why does Smudge wipe them away?", "Who signed first?" };

        public static readonly string[][] Answers =
        {
            new[] { "A cat from the sea", "A carved stamp", "Smudge", "The fog" }, new[] { "To hide what he did", "He likes ink", "So that no name is entered", "Biscuit pays him" }, new[] { "The little kitten", "Oar", "Smudge", "Tansy" },
        };

        /// <summary>The right answer of each question, and the two clues that show it.</summary>
        public static readonly (int Answer, PawClue One, PawClue Other)[] Keys = { (1, PawClue.TwinPrints, PawClue.SilentPrint), (2, PawClue.SmudgedNet, PawClue.ReturnColumn), (3, PawClue.WarmHandle, PawClue.OldMark) };

        /// <summary>What the houses are called, by the names of their rooms.</summary>
        public static readonly Dictionary<string, string> Rooms = new()
        {
            ["tally"] = TallyHouse, ["exchange"] = Exchange, ["loft"] = LoftShop, ["kitchen"] = Galley, ["light"] = "Dry Lighthouse", ["sun"] = "The Sunny Parlour", ["moon"] = "The Moon Bedroom", ["garden"] = "The Glass Garden", ["pearls"] = "The Pearl Tea Bar", ["wool"] = "The Yarn Library",
            ["bread"] = "The Warm Loaf", ["tower"] = "The Climbing House", ["box"] = "The Best Box", ["hulla"] = "Under the Red Boat", ["hullb"] = "Under the Green Boat", ["cup"] = "The Cupcake House", ["shells"] = "The Macaron House", ["ices"] = "The Ice Cream House",
            ["cake"] = "The Layer Cake House", ["cocoa"] = "The Éclair Bakery", ["flan"] = "The Caramel Bath", ["tea"] = "The Pouring Pot",
        };

        /// <summary>Every short word of this list, for the translations and their test.</summary>
        public static IEnumerable<string> Short
        {
            get
            {
                foreach (var field in typeof(PawWords).GetFields(BindingFlags.Public | BindingFlags.Static))
                    if (field.IsLiteral && field.FieldType == typeof(string) && field.Name != nameof(File) && field.Name != nameof(HeroLine) && (string)field.GetRawConstantValue() != Unknown) yield return (string)field.GetRawConstantValue();
                foreach (var list in new[] { Clues, ClueLines, Questions, Answers[0], Answers[1], Answers[2] }) foreach (string one in list) yield return one;
                foreach (var (name, _) in PawMap.Places) yield return name;
                foreach (string name in Rooms.Values) yield return name;
                foreach (var one in PawNeighbours.All) yield return one.Name;
                for (int i = 1; i <= PawDew.Drops; i++) yield return PawDew.Words(i);
                for (int i = 0; i < PawDew.Drops / 2; i++) yield return PawDew.Truth(i);
                yield return PawDew.NamedBowl;
            }
        }

        /// <summary>Every sentence of every talk, for the translations and their test.</summary>
        public static IEnumerable<string> Sentences()
        {
            foreach (var talk in Talks.Values)
                foreach (var line in talk)
                {
                    if (line.Answers == null)
                    {
                        if (line.Words != HeroLine) yield return line.Words;
                        continue;
                    }
                    foreach (var answer in line.Answers)
                    {
                        yield return answer.Words;
                        foreach (var then in answer.Then) yield return then.Words;
                    }
                }
        }

        /// <summary>Where the last talk has room for the player's own answer.</summary>
        public const string HeroLine = "[HERO]";
    }
}
