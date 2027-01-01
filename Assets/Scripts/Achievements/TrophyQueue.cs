using System.Collections.Generic;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// The trophies that wait to be told about. One after the other, quicker while more are waiting; where a whole handful comes at once (an old save that has
    /// earned them long ago) they share one notice. The last trophy of all always has a notice to itself, after the others.
    /// </summary>
    public sealed class TrophyQueue
    {
        public const int Handful = 6, Shown = 5;

        /// <summary>One notice: the trophies it is about, more than one only where they share it.</summary>
        public readonly struct Notice
        {
            public readonly IReadOnlyList<Trophy> About;
            public readonly float Seconds;

            public Notice(IReadOnlyList<Trophy> about, float seconds)
            {
                About = about;
                Seconds = seconds;
            }

            public Trophy First => About[0];
            public bool Together => About.Count > 1;
            public TrophyShow Show => Together ? TrophyShow.Loud : First.Show;
        }

        private readonly List<Trophy> waiting = new();
        private readonly HashSet<int> told = new();

        public int Waiting => waiting.Count;

        /// <summary>Takes it in, once: the same trophy is not told about twice.</summary>
        public bool Add(int number)
        {
            Trophy one = TrophyList.Get(number);
            if (one == null || !told.Add(number)) return false;
            waiting.Add(one);
            return true;
        }

        public bool Next(out Notice notice)
        {
            notice = default;
            if (waiting.Count == 0) return false;
            var others = waiting.FindAll(t => t.Show != TrophyShow.Last);
            List<Trophy> now = others.Count >= Handful ? others : new List<Trophy> { others.Count > 0 ? others[0] : waiting[0] };
            foreach (Trophy one in now) waiting.Remove(one);
            notice = new Notice(now, Long(now, waiting.Count > 0));
            return true;
        }

        /// <summary>Nothing more to tell, and what was told may be told again: another player, another save.</summary>
        public void Forget()
        {
            waiting.Clear();
            told.Clear();
        }

        private static float Long(IReadOnlyList<Trophy> now, bool more) =>
            now.Count > 1 ? 5.5f : now[0].Show switch { TrophyShow.Last => 9f, TrophyShow.Loud => more ? 3.4f : 5f, _ => more ? 2.4f : 3.8f };
    }
}
