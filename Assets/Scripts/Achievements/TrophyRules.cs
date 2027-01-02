using System;
using System.Collections.Generic;
using System.Globalization;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// What the trophy hall asks about the player. The hall itself keeps nothing and decides nothing: whoever holds the truth answers this. In the trial scene
    /// that is an invented record; the one of the real game comes with the next phase.
    /// </summary>
    public interface ITrophyRecord
    {
        bool Has(int number);

        /// <summary>How far a counted one has come. For the others nobody asks.</summary>
        long Count(int number);

        /// <summary>Something has been earned or counted; an open page looks again.</summary>
        event Action Changed;
    }

    public enum TrophyFilter { Everything, Earned, NotYet }

    /// <summary>What is shown of a trophy and what is not, and the sums over the page. No pictures and no game in here.</summary>
    public static class TrophyRules
    {
        public const string HiddenName = "Hidden Trophy", HiddenTale = "Nobody will tell you about this one. Keep playing, and it will find you.";
        public const string NothingYet = "No trophies here yet. The first one is waiting for you.", NothingLeft = "You have found everything here. Well done!";

        /// <summary>Those of a group (0: of all) that the filter lets through, in the order of the list.</summary>
        public static List<Trophy> Pick(int group, TrophyFilter filter, ITrophyRecord record)
        {
            var picked = new List<Trophy>();
            foreach (Trophy one in TrophyList.All)
                if ((group == 0 || one.Group == group) && (filter == TrophyFilter.Everything || record.Has(one.Number) == (filter == TrophyFilter.Earned))) picked.Add(one);
            return picked;
        }

        public static (int got, int all) Sum(int group, ITrophyRecord record)
        {
            int got = 0, all = 0;
            foreach (Trophy one in TrophyList.All)
            {
                if (group != 0 && one.Group != group) continue;
                all++;
                if (record.Has(one.Number)) got++;
            }

            return (got, all);
        }

        /// <summary>Whole percents, and a hundred only when nothing is missing.</summary>
        public static int Percent(int got, int all) => all <= 0 ? 0 : got >= all ? 100 : got * 100 / all;

        /// <summary>A hidden one that is not earned tells nothing of itself: no name, no words, no picture and no count.</summary>
        public static bool Veiled(Trophy one, ITrophyRecord record) => one.Hidden && !record.Has(one.Number);

        public static string NameOf(Trophy one, ITrophyRecord record) => Veiled(one, record) ? HiddenName : one.Name;
        public static string TaleOf(Trophy one, ITrophyRecord record) => Veiled(one, record) ? HiddenTale : one.Tale;
        public static string PictureOf(Trophy one, ITrophyRecord record) => record.Has(one.Number) ? "on" + one.Number : one.Hidden ? "veil" + one.Group : "off" + one.Number;

        /// <summary>Whether there is a way to show for it: counted, not earned, and no secret.</summary>
        public static bool ShowsWay(Trophy one, ITrophyRecord record) => one.Counted && !record.Has(one.Number) && !one.Hidden;

        /// <summary>From 0 to 1. What is not earned is never quite full, whatever has been counted.</summary>
        public static float Way(Trophy one, ITrophyRecord record)
        {
            if (record.Has(one.Number)) return 1f;
            if (!one.Counted) return 0f;
            long count = Math.Max(0, Math.Min(record.Count(one.Number), one.Goal));
            return Math.Min(.99f, (float)((double)count / one.Goal));
        }

        public static string WayWords(Trophy one, ITrophyRecord record) => Thousands(Math.Max(0, Math.Min(record.Count(one.Number), one.Goal))) + " / " + Thousands(one.Goal);

        private static string Thousands(long n) => n.ToString("N0", CultureInfo.InvariantCulture);
    }
}
