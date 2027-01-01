using System;
using FantasyMerchant.Environment;
using FantasyMerchant.Sea;
using UnityEngine;

namespace FantasyMerchant.Pawprint
{
    public enum CrossingState { None, PrintAtDoor, TicketHeld, Boarding, Bells, AtHarbor, Returned, Expired }

    /// <summary>What was done with the stamp. "Not tonight" is no ending: it leaves None behind.</summary>
    public enum PawEnding { None, Break, Choose, Keep }

    public enum PawClue { TwinPrints, SmudgedNet, SilentPrint, ReturnColumn, WarmHandle, OldMark }

    /// <summary>The nine whose trust can be won. Sal and Pepper share one braid.</summary>
    public enum PawCat { Tansy, Smudge, Biscuit, Purl, Kettle, Kitten, Oar, Twins, Thimble }

    public enum BellAnswer { Right, Wrong, OarPicks }

    /// <summary>What a save remembers of Pawprint Harbor. It lies inside the log of the sea.</summary>
    [Serializable]
    public sealed class PawLog
    {
        public const int Cats = 9, Chapters = 6, Questions = 3;

        /// <summary>The first prints may come: Nightpaw is known and the second page of the ledger is closed.</summary>
        public bool unlocked;

        // ---- the boat ----
        /// <summary>The last day that was counted, and the last one on which the boat came.</summary>
        public int day, ferryDay;
        public int dryDays, restDays, dryBefore;
        /// <summary>The boat comes under a clear sky: the mist lies on the water below the pier only.</summary>
        public bool ownMist;
        public CrossingState crossing;
        public int crossingsDone, bellRound, wrongThisRound, bellDirection;
        public bool perfectRun = true, farePaid, firstRideUsed, inside;
        /// <summary>The door the hero went in at, counted from one, or 0 in the streets. Some of the boats look the same inside.</summary>
        public int door;

        // ---- the story ----
        /// <summary>The chapter that is told next; 6 when all of them are.</summary>
        public int chapter;
        /// <summary>The step inside the chapter, and the crossing on which the last chapter ended.</summary>
        public string at = "";
        public int chapterCrossing;
        public int clues, solved, met, seen;
        public int[] misses = new int[Questions], askedDay = new int[Questions];
        public bool dreamDone, finalSeen, charmGiven, nibNamed, afterPrint, afterCloth;
        public int dreamRoom;
        public PawEnding ending;
        public int endingDay;

        // ---- words ----
        public int[] dew = Array.Empty<int>();
        /// <summary>One bit for each drop that has become part of a truth, and one for each truth.</summary>
        public int dewSpent, truths;
        public int dewThisVisit;

        // ---- trade and trust ----
        public int tokens, snacks, tokenValueThisVisit, bought, given, naps, brothThisVisit, snacksThisVisit;
        public int[] trust = new int[Cats], chats = new int[Cats];
        public int giftedThisVisit;

        // ---- the box in the rain ----
        public int boxDay, boxSeason, boxDewThisSeason, letters, lettersRead;
        public bool rained;

        public PawLog Copy()
        {
            var copy = (PawLog)MemberwiseClone();
            copy.at ??= "";
            copy.misses = Whole(misses, Questions);
            copy.askedDay = Whole(askedDay, Questions);
            copy.trust = Whole(trust, Cats);
            copy.chats = Whole(chats, Cats);
            copy.dew = (int[])(dew ?? Array.Empty<int>()).Clone();
            return copy;
        }

        private static int[] Whole(int[] from, int length)
        {
            var all = new int[length];
            if (from != null) Array.Copy(from, all, Mathf.Min(from.Length, length));
            return all;
        }

        public bool NamesBack => ending is PawEnding.Break or PawEnding.Choose;
        public bool Told => ending != PawEnding.None;

        // ---- days -------------------------------------------------------------------------------------------------------------------

        /// <summary>
        /// Counts every morning up to today, those that were slept through as well. Asking twice on one day changes nothing.
        /// In the rains there is no boat and nothing is counted; after a boat the next two dry days are for rest.
        /// </summary>
        public void Morning(int today, int seed, bool raid, Func<int, SkyKind> sky, Func<int, SeasonType> season)
        {
            if (!unlocked || today <= day) return;
            if (day == 0) day = today - 1;
            while (day < today) Count(++day, seed, raid && day == today, sky(day), season(day));
        }

        private void Count(int now, int seed, bool raid, SkyKind sky, SeasonType season)
        {
            crossing = CrossingState.None;
            (farePaid, ownMist) = (false, false);
            if (season == SeasonType.Rainy)
            {
                rained = true;
                return;
            }
            bool foggy = SeaRules.Foggy(sky), rests = restDays > 0;
            if (rests) restDays--;
            if (rests || raid || !PawRules.BoatComes(foggy, dryDays, ending == PawEnding.Break, PawRules.BreakRoll(seed, now)))
            {
                dryDays++;
                return;
            }
            (ferryDay, dryBefore, dryDays, restDays, ownMist) = (now, dryDays, 0, PawRules.RestAfter, !foggy);
            crossing = CrossingState.PrintAtDoor;
        }

        /// <summary>A boss comes to the town. Before the ticket was taken it is as if the boat had not come; a ticket is lost, but no money.</summary>
        public void Raid(int today)
        {
            if (ferryDay != today) return;
            if (crossing == CrossingState.PrintAtDoor)
            {
                (ferryDay, dryDays, restDays, ownMist) = (0, dryBefore + 1, 0, false);
                crossing = CrossingState.None;
            }
            else if (crossing == CrossingState.TicketHeld) crossing = CrossingState.Expired;
        }

        public bool TakeTicket(int today, float hour)
        {
            if (crossing != CrossingState.PrintAtDoor || ferryDay != today || hour < PawRules.PrintsAt || hour >= PawRules.BoatUntil) return false;
            crossing = CrossingState.TicketHeld;
            return true;
        }

        /// <summary>After seven the prints are dry and the ticket is only paper.</summary>
        public void Late(int today, float hour)
        {
            if (crossing is CrossingState.PrintAtDoor or CrossingState.TicketHeld && (ferryDay != today || hour >= PawRules.BoatUntil)) crossing = CrossingState.Expired;
        }

        // ---- the crossing -----------------------------------------------------------------------------------------------------------

        /// <summary>One fare for both ways, taken once. Without it one stays on the pier and keeps the ticket.</summary>
        public bool Board(int today, float hour, int seed, Func<int, bool> pay)
        {
            if (crossing != CrossingState.TicketHeld || ferryDay != today || !PawRules.Open(hour)) return false;
            int fare = PawRules.FareFor(this);
            if (!farePaid && fare > 0 && (pay == null || !pay(fare))) return false;
            (farePaid, firstRideUsed, crossing) = (true, true, CrossingState.Bells);
            (bellRound, wrongThisRound, perfectRun) = (0, 0, true);
            bellDirection = PawRules.Bell(seed, crossingsDone, 0);
            return true;
        }

        public bool Listening => crossing == CrossingState.Bells && bellRound < PawRules.Rounds;

        public BellAnswer Answer(int direction, int seed)
        {
            if (!Listening) return BellAnswer.Wrong;
            var answer = BellAnswer.Right;
            if (direction != bellDirection)
            {
                perfectRun = false;
                if (++wrongThisRound < PawRules.WrongUntilHelp) return BellAnswer.Wrong;
                answer = BellAnswer.OarPicks;
            }
            bellRound++;
            wrongThisRound = 0;
            if (Listening) bellDirection = PawRules.Bell(seed, crossingsDone, bellRound);
            return answer;
        }

        public bool MaySkip => crossing == CrossingState.Bells && crossingsDone >= PawRules.CrossingsToSkip;

        public void Skip()
        {
            if (MaySkip) (bellRound, perfectRun) = (PawRules.Rounds, false);
        }

        /// <summary>The town. What is counted for each visit begins anew.</summary>
        public void Arrive()
        {
            if (crossing != CrossingState.Bells) return;
            crossing = CrossingState.AtHarbor;
            crossingsDone++;
            inside = true;
            door = 0;
            (dewThisVisit, tokenValueThisVisit, brothThisVisit, snacksThisVisit, giftedThisVisit) = (0, 0, 0, 0, 0);
            chats = new int[Cats];
        }

        public void GoHome()
        {
            inside = false;
            door = 0;
            if (crossing == CrossingState.AtHarbor) crossing = CrossingState.Returned;
        }

        // ---- chapters ---------------------------------------------------------------------------------------------------------------

        /// <summary>One chapter for each visit; the first visit holds the prints and the ninth bell.</summary>
        public bool ChapterReady => chapter < Chapters && (chapter <= 1 || crossingsDone > chapterCrossing);

        public void EndChapter()
        {
            if (chapter >= Chapters) return;
            chapter++;
            at = "";
            chapterCrossing = crossingsDone;
        }

        public bool Has(PawClue clue) => (clues & 1 << (int)clue) != 0;
        public void Find(PawClue clue) => clues |= 1 << (int)clue;
        public bool Solved(int question) => (solved & 1 << question) != 0;

        public bool Met(PawCat cat) => (met & 1 << (int)cat) != 0;
        public void Meet(PawCat cat) => met |= 1 << (int)cat;

        /// <summary>A wrong answer can be tried again the next day.</summary>
        public bool MayAnswer(int question, int today) => !Solved(question) && askedDay[question] != today;

        public bool Solve(int question, bool right, int today)
        {
            if (!MayAnswer(question, today)) return Solved(question);
            if (right) solved |= 1 << question;
            else (misses[question], askedDay[question]) = (misses[question] + 1, today);
            return right;
        }

        /// <summary>Choosing is never final for the one who only keeps the stamp.</summary>
        public void End(PawEnding what, int today)
        {
            if (NamesBack) return;
            ending = what;
            if (what != PawEnding.None) endingDay = today;
        }

        // ---- trust ------------------------------------------------------------------------------------------------------------------

        public int Knots(PawCat cat) => Mathf.Min(trust[(int)cat], PawRules.MostPoints) / PawRules.PointsEachKnot;

        private void Trust(PawCat cat, int points) => trust[(int)cat] = Mathf.Min(PawRules.MostPoints, trust[(int)cat] + points);

        /// <summary>How often one has talked to this cat on this visit, this time included. Only the first talk counts for the braid.</summary>
        public int Chat(PawCat cat)
        {
            Meet(cat);
            if (++chats[(int)cat] == 1) Trust(cat, cat == PawCat.Thimble ? 5 : 1);
            return chats[(int)cat];
        }

        public bool MayGive(PawCat cat) => cat != PawCat.Thimble && (giftedThisVisit & 1 << (int)cat) == 0;

        public bool Gift(PawCat cat, int points)
        {
            if (!MayGive(cat)) return false;
            giftedThisVisit |= 1 << (int)cat;
            Trust(cat, points);
            return true;
        }
    }
}
