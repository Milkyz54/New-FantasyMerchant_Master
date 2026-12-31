using System;
using System.Linq;

namespace FantasyMerchant.Pawprint
{
    /// <summary>
    /// Words that somebody said and that stayed in the air as a drop. Two that belong together become a truth and leave the bottle.
    /// Drops are numbered from 1; two neighbours (1 and 2, 3 and 4 ...) make the truth of their pair. The first four pairs are the story's.
    /// </summary>
    public static class PawDew
    {
        public const int Drops = 16, StoryDrops = 8;

        private static readonly string[] Said =
        {
            "I never count past eight.", "I heard nine once.", "I wipe nothing.", "My net smells of ink.", "It was after the third bell.", "It was behind the Tally House.",
            "I have never signed anything.", "Of all of us, she pressed mine first.", "I row backwards from habit.", "He cried facing the town.", "The bowl is for nobody.", "I smell soup in my sleep.",
            "I mend it because it tears.", "I tear it so she can rest.", "I count so no one is missing.", "Nine of us came here.",
        };

        private static readonly string[] Truths =
        {
            "The ninth bell used to ring.", "He borrows the net at night.", "After the third bell, someone stamps at the Tally House.", "She never signed for herself. She stamped.",
            "He cannot bear to see it fade.", "The bowl is the little kitten’s.", "Someone wants Purl to stop.", "He stops at eight because of her.",
        };

        /// <summary>Once he has said it himself, the bowl has a name.</summary>
        public const string NamedBowl = "The bowl is Nib’s.";

        public static string Words(int drop) => Said[drop - 1];
        public static string Truth(int pair, bool named = false) => pair == 5 && named ? NamedBowl : Truths[pair];
        public static int PairOf(int drop) => (drop - 1) / 2;
        public static int Partner(int drop) => drop % 2 == 1 ? drop + 1 : drop - 1;
        public static bool OfStory(int drop) => drop <= StoryDrops;

        public static bool Known(PawLog log, int pair) => (log.truths & 1 << pair) != 0;
        public static bool Holds(PawLog log, int drop) => Array.IndexOf(log.dew, drop) >= 0;
        public static bool Had(PawLog log, int drop) => Holds(log, drop) || (log.dewSpent & 1 << drop) != 0;

        /// <summary>
        /// Drops of the story can always be taken. The others leave two places in the bottle for them, and of the three of a visit as many as
        /// the story still wants today.
        /// </summary>
        public static bool MayTake(PawLog log, int drop, int storyStillToTake = 0)
        {
            if (drop < 1 || drop > Drops || Had(log, drop) || log.dew.Length >= PawRules.BottleSize) return false;
            return OfStory(drop) || Room(log) && log.dewThisVisit + storyStillToTake < PawRules.DewEachVisit;
        }

        private static bool Room(PawLog log) => log.dew.Count(one => !OfStory(one)) < PawRules.BottleSize - PawRules.KeptForStory;

        public static bool Take(PawLog log, int drop, int storyStillToTake = 0)
        {
            if (!MayTake(log, drop, storyStillToTake)) return false;
            log.dew = log.dew.Append(drop).ToArray();
            log.dewThisVisit++;
            return true;
        }

        /// <summary>A drop that is not the story's goes back to where it was said, and can be taken again.</summary>
        public static bool PourBack(PawLog log, int drop)
        {
            if (OfStory(drop) || !Holds(log, drop)) return false;
            log.dew = log.dew.Where(one => one != drop).ToArray();
            log.dewThisVisit = Math.Max(0, log.dewThisVisit - 1);
            return true;
        }

        /// <summary>The number of the truth, or -1 when the two bounce off each other. Nothing is lost then.</summary>
        public static int Join(PawLog log, int one, int other)
        {
            if (one == other || !Holds(log, one) || !Holds(log, other) || Partner(one) != other) return -1;
            log.dew = log.dew.Where(drop => drop != one && drop != other).ToArray();
            log.dewSpent |= 1 << one | 1 << other;
            log.truths |= 1 << PairOf(one);
            return PairOf(one);
        }

        /// <summary>For three bells heard at once: a drop that one has not had yet. It does not count among the three of the visit. 0 when there is none, or no room.</summary>
        public static int Follows(PawLog log, int seed)
        {
            if (!log.perfectRun || !Room(log) || log.dew.Length >= PawRules.BottleSize) return 0;
            var left = Enumerable.Range(StoryDrops + 1, Drops - StoryDrops).Where(drop => !Had(log, drop)).ToArray();
            if (left.Length == 0) return 0;
            int drop = left[PawRules.Bonus(seed, log.crossingsDone, left.Length)];
            log.dew = log.dew.Append(drop).ToArray();
            return drop;
        }
    }
}
