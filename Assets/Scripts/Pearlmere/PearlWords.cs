using System;
using System.Collections.Generic;
using FantasyMerchant.Environment;
using FantasyMerchant.Sea;
using UnityEngine;

namespace FantasyMerchant.Pearlmere
{
    /// <summary>One line of a talk, or a choice of answers.</summary>
    public sealed class PearlLine
    {
        public string Who = "", Mood = "", Words = "";
        public List<PearlAnswer> Answers;
    }

    public sealed class PearlAnswer
    {
        public string Words;
        public readonly List<PearlLine> Then = new();
        /// <summary>That was not it: the same question is asked once more.</summary>
        public bool Again;
    }

    /// <summary>What is said in Pearlmere. The talks are in Resources/Data/Pearlmere.txt, the short words of the panels here.</summary>
    public static class PearlWords
    {
        public const string File = "Data/Pearlmere", You = "you", Grandfather = "grandfather";

        /// <summary>Everybody with a name. The place in this list is what a save remembers of a meeting, so new ones go to the end.</summary>
        public static readonly string[] Cast =
        {
            "nerissa", "maelis", "lune", "pip", "galen", "cowrie", "murrow", "dulse", "puff", "glim", "needle", "bibb", "post", "silk", "veil", "ottoline", "brine", "eelkid",
        };

        private static Dictionary<string, List<PearlLine>> talks;

        public static int Index(string who) => Array.IndexOf(Cast, who);

        public static string Name(string who) => who switch
        {
            "nerissa" => "Nerissa", "maelis" => "Queen Maelis", "lune" => "Lune", "pip" => "Pip", "galen" => "Captain Galen", "cowrie" => "Mother Cowrie", "murrow" => "Murrow", "dulse" => "Dulse",
            "puff" => "Baron Puff", "glim" => "Glim", "needle" => "Sir Needle", "bibb" => "Bibb", "post" => "Post", "silk" => "Silk", "veil" => "Veil", "ottoline" => "Ottoline", "brine" => "Brine",
            "eelkid" => "Silk’s child", "folk" => "Citizen", "noland" => "Noland", "caspian" => "Caspian", "jun" => "Jun", Grandfather => "Grandfather", You => SeaWords.You, _ => SeaPeople.Name(who) ?? Pawprint.PawPeople.Name(who) ?? "",
        };

        /// <summary>How high somebody's soft tones are.</summary>
        public static float Voice(string who) => who switch
        {
            "pip" or "eelkid" => 1.5f, "nerissa" => 1.18f, "lune" or "veil" => 1.28f, "maelis" => 1.08f, "cowrie" or "ottoline" => .92f, "galen" or "murrow" => .72f, "brine" => .66f, "puff" => .84f,
            "noland" => .7f, "needle" => 1.34f, "bibb" => 1.22f, "" => 0f, _ => Pawprint.PawPeople.Name(who) != null ? Pawprint.PawPeople.Voice(who) : SeaPeople.Voice(who),
        };

        public static IReadOnlyDictionary<string, List<PearlLine>> Talks
        {
            get
            {
                if (talks != null) return talks;
                var text = Resources.Load<TextAsset>(File);
                return talks = Read(text ? text.text : "");
            }
        }

        public static List<PearlLine> Talk(string id) => Talks.TryGetValue(id, out var lines) ? lines : null;

        internal static Dictionary<string, List<PearlLine>> Read(string text)
        {
            var all = new Dictionary<string, List<PearlLine>>(StringComparer.Ordinal);
            List<PearlLine> talk = null;
            PearlAnswer answer = null;
            foreach (string raw in text.Split('\n'))
            {
                string row = raw.TrimEnd();
                if (row.Length == 0 || row.StartsWith("//", StringComparison.Ordinal)) continue;
                if (row.StartsWith("= ", StringComparison.Ordinal))
                {
                    all[row.Substring(2).Trim()] = talk = new List<PearlLine>();
                    answer = null;
                    continue;
                }
                if (talk == null) continue;
                if (row.StartsWith("? ", StringComparison.Ordinal))
                {
                    if (talk.Count == 0 || talk[talk.Count - 1].Answers == null || answer == null) talk.Add(new PearlLine { Answers = new List<PearlAnswer>() });
                    talk[talk.Count - 1].Answers.Add(answer = new PearlAnswer { Words = row.Substring(2) });
                    continue;
                }
                bool under = row.StartsWith("  ", StringComparison.Ordinal) && answer != null;
                row = row.Trim();
                if (under && row == "> again") { answer.Again = true; continue; }
                if (!under) answer = null;
                (under ? answer.Then : talk).Add(Line(row));
            }
            return all;
        }

        private static PearlLine Line(string row)
        {
            if (row[0] == '[') return new PearlLine { Words = row };
            int colon = row.IndexOf(": ", StringComparison.Ordinal);
            var who = row.Substring(0, colon).Split(' ');
            return new PearlLine { Who = who[0], Mood = who.Length > 1 ? who[1] : "", Words = row.Substring(colon + 2) };
        }

        /// <summary>Every sentence of every talk, for the translations and their test.</summary>
        public static IEnumerable<string> Sentences()
        {
            foreach (var talk in Talks.Values)
                foreach (var line in talk)
                {
                    if (line.Answers == null) { yield return line.Words; continue; }
                    foreach (var answer in line.Answers)
                    {
                        yield return answer.Words;
                        foreach (var then in answer.Then) yield return then.Words;
                    }
                }
        }

        // ---- the way down -----------------------------------------------------------------------------------------------------------

        public const string City = "Pearlmere", Listen = "Listen", Song = "[Someone is singing. A part of the song is missing.]", AskNerissa = "Talk to Nerissa", MovesOver = "[Nerissa moves over to make room. The boards are wet. It is still kind.]", TakeHand = "Take her hand",
            Travel = "Tide Travel", Shall = "“The stair is breathing. Shall we?”", First = "The first one is free.", FareLine = "{0} Seashells (you have {1})", Fare = "Fare", Home = "Home by", HomeLine = "24:00",
            NextTide = "Next tide", NextLine = "Day {0}", NotToday = "Not today", TooEarly = "The stair opens at 15:00.", TooLate = "The stair is closed. Come back tomorrow, before 20:00.", NoTide = "The next tide is on day {0}.",
            NoShells = "Three Seashells, please. The sea likes to be asked.", Raid = "Not today. Something large is walking about in your town.",
            GoUp = "Go up the Stair of Air", GoUpShort = "Go up", Where = "Where to", UpAsk = "“Home already? The stair is still warm.”", ToBoat = "To the boat", ToPier = "To the pier", Stay = "Stay", Soon = "The stair closes at eleven. I will come and find you.", LastRide = "The stair is closing! Hold on to me.",
            Well = "[Every well is a very small lake. You come out of your own.]";

        // ---- the city ---------------------------------------------------------------------------------------------------------------

        public const string TalkTo = "Talk to {0}", TalkToSomebody = "Talk", Look = "Look", Enter = "Go into the palace", Leave = "Back to the square", Counter = "Look at Ottoline’s counter", Noodles = "Kelp Noodles", NoodlesQuote = "“Mind the long one. It has opinions.”", Price = "Price", Stamina = "Stamina",
            Eat = "Eat", NotNow = "Not now", NoodlesDone = "One bowl for each visit. Dulse is strict about it.", Loaf = "One loaf from the old bakery · Stamina +{0}", Crack = "Crack!",
            Tides = "Read the tide board", NoGold = "Not enough gold.", ThroneHall = "The Two Chairs", FloorMoves = "[The floor moves. Something very large turns over.]", CitySings = "[The whole city sings the second part.]";

        public static readonly (string Name, Vector2 At)[] Places =
        {
            ("Stair of Air", PearlMap.Air), ("Lantern Square", PearlMap.Square), ("Tide Palace", new Vector2(0f, 14f)), (HallOfSongs, PearlMap.Hall), ("Eight-Hand Market", PearlMap.Shop), ("Shell Rows", new Vector2(-24f, -6.4f)),
            ("Kelp Terraces", new Vector2(14.4f, -11.4f)), ("The Quiet Pool", PearlMap.Pool), ("Sea Gate", PearlMap.Gate), ("Old Street of Aurethia", PearlMap.OldStreet),
        };

        // ---- the song ---------------------------------------------------------------------------------------------------------------

        public const string PressLight = "Press {0} on each light   {1} / {2}", TheSong = "Sing the other part. One light for every note.", CatchHer = "Quick, before she turns!", Hit = "That is it.", MissNote = "Once more. The song waits.", Got = "You have her fin!", Slipped = "She slips away. Once more!", Hand = "Slowly. One letter after the other.", BellRings = "It rings all the way down.";

        // ---- the questions ----------------------------------------------------------------------------------------------------------

        public const string Question7 = "Who bought the blank page?", Question8 = "Who pays next?", ChooseClues = "Choose two clues and one name", Answer = "That is my answer", Wrong = "It does not fit together yet.", Back = "Back", NewClue = "A clue",
            Hint7 = "Look at the shape of the receipt, and at the hat in the sales book.", Hint8 = "The line says whose sister. The painting says her name.";

        public static string ClueName(PearlClue clue) => clue switch
        {
            PearlClue.Receipt => "Wet receipt, folded into a crown", PearlClue.Page => "The page: “Paid: laughter.”", PearlClue.SalesBook => "Ottoline’s sales book: something pointed",
            PearlClue.Painting => "Painting: Nerissa and Maelis", _ => "The new line: “MY SISTER”",
        };

        // ---- the board of the tides ---------------------------------------------------------------------------------------------------

        public const string Board = "Tides", Taken = "What the page took", StillMissing = "Still missing", BoughtBack = "Bought back", InkWet = "The ink is still wet", Nothing = "Nothing yet. Nobody has counted.",
            Burnt = "The page is burnt. Nobody pays for the sleep.";

        public static string DebtName(PearlDebt what) => what switch { PearlDebt.Laughter => "Pip’s eleven laughs", PearlDebt.Blue => "The colour blue", _ => "“My sister”" };

        // ---- the counter --------------------------------------------------------------------------------------------------------------

        public const string Shop = "Eight-Hand Shop", SellHead = "Sell your harvest", Pays = "She pays", TakenWeek = "Taken this week", Have = "You have {0}", SellAll = "Sell all", SellSome = "Sell {0}", YourGold = "Your gold", HerPurse = "Ottoline’s purse",
            Offer = "“Grown in the sun? I pay half as much again! Ten of a kind a week.”", Empty = "“My purse is full again on day {0}. Six of my hands are sorry.”", Bring = "Bring fruit and vegetables from your farm in your bag.", NothingGrown = "You carry nothing that grew in the sun.",
            Sell = "Sell 1", Buy = "Buy", ToHouse = "It is waiting in your house.", ForHouse = "For your house";

        // ---- the Hall of Songs, and a king --------------------------------------------------------------------------------------------------

        public const string HallOfSongs = "Hall of Songs", Remembers = "The city remembers {0} of {1}", TouchOne = "These are the songs the city remembers. Touch one. Softly.", NotSung = "Not sung yet", StopSong = "Stop", Practise = "Practise", Notes = "{0} notes",
            OnlyPractice = "Only practice. Nobody is listening except the chairs.", EveryNote = "Every note. The floor hummed along.", SomeNotes = "{0} of them swam past you. They always come back.", HalfSung = "Half a song is also a song. A short one.";

        public const string KingName = "King Pearl Oyster", KingQuote = "“He is looking at my steps.”", GiveKing = "Give him to Maelis", FareKing = "Free for good";

        // ---- the last question ----------------------------------------------------------------------------------------------------------

        public const string ChooseTitle = "Fathom is waking", OpenGate = "Open the Sea Gate", OpenGateLine = "Ring the bell and let her go home. The city will stand beside the old street.",
            Lullaby = "Sing the lullaby together", LullabyLine = "Everybody signs, everybody sings. She sleeps for ten more years, because she was asked.", BothRight = "Both are right. Take your time: the clock stands still.",
            GiftGate = "Whale Song Bell", GiftLullaby = "Lullaby Shell", Gift = "[{0}: it is waiting in your house.]";

        /// <summary>What Baron Puff announces of the weather above.</summary>
        public static string Above(SkyKind sky) => sky switch
        {
            SkyKind.Hot => "Above us: great heat! They are all jealous!", SkyKind.Cloudy => "Above us: clouds! Nobody asked for them!", SkyKind.Drizzle or SkyKind.Rain => "Above us: rain! Somebody is returning our water!",
            SkyKind.HeavyRain => "Above us: a great deal of rain! We are full, thank you!", SkyKind.Storm => "Above us: a storm! The roof is having an argument!", SkyKind.ThinFog or SkyKind.ThickFog => "Above us: fog! They cannot see us either!",
            SkyKind.Cool => "Above us: wind! The boats are leaning on things!", SkyKind.Cold => "Above us: frost! There is a lid on the lake!", SkyKind.LightSnow or SkyKind.HeavySnow => "Above us: snow! Do not ask me what it is!",
            _ => "Above us: sun! Down here: stripes!",
        };

        // ---- the told scenes --------------------------------------------------------------------------------------------------------------

        public const string Skip = "Skip", WhoTaught = "You have the second part. Who taught you?", Breathe = "[You hold your breath. Then you notice that you do not have to.]", Sleeping = "[Far below, a town is standing in the dark. It has kept its shape.]",
            Dust = "I dust it every day. Somebody may want to buy bread.", Announced = "She is back! I announced it first!", NothingAtAll = "[Nothing. Not even the water.]", PaidLaughter = "PAID: LAUGHTER", PaidBlue = "PAID: BLUE", NextSister = "NEXT: MY SISTER", DidNotWrite = "I did not write that line.",
            ForYou = "Oh. It was for you. All those years, it was for you.", Stood = "I have fished this lake for forty years. It never stood up before.", DidNotLookBack = "[She goes home. The road behind her is made of light.]", TenYears = "[Everybody sings. Nobody is in time. It is the best they ever sang.]",
            SleepWell = "Sleep well. We will ask again.", LaterMorning = "[A morning later, on Baker’s Row.]", OneLoaf = "One loaf, please. I have been waiting.", Cracked = "It cracked! Did you hear it? The crust! It CRACKED!";

        public static string Goal(string id) => PearlStory.Of(id)?.Goal ?? "";
    }
}
