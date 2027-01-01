#if UNITY_EDITOR
using System;
using System.Collections.Generic;

namespace FantasyMerchant.UI
{
    /// <summary>An invented player for the trial scene and the tests. Nothing in here comes from a save, and nothing is kept.</summary>
    public sealed class TrophyMemory : ITrophyRecord
    {
        private readonly HashSet<int> got = new();
        private readonly Dictionary<int, long> counts = new();

        public event Action Changed;

        public int Got => got.Count;
        public bool Has(int number) => got.Contains(number);
        public long Count(int number) => counts.TryGetValue(number, out long count) ? count : 0;

        /// <summary>The first ones of the list are earned, and the counted ones have come some way.</summary>
        public void First(int many)
        {
            got.Clear();
            counts.Clear();
            for (int i = 1; i <= many && i <= TrophyList.All.Count; i++) got.Add(i);
            foreach (Trophy one in TrophyList.All) if (one.Counted) counts[one.Number] = Has(one.Number) ? one.Goal : many == 0 ? 0 : one.Goal * ((one.Number * 37 + many) % 90 + 5) / 100;
            Changed?.Invoke();
        }

        /// <summary>Some from every group, as after a good while of play.</summary>
        public void Some(int many)
        {
            First(0);
            for (int i = 0; got.Count < many && got.Count < 80; i++) got.Add(i * 27 % 80 + 1);
            foreach (Trophy one in TrophyList.All) if (one.Counted) counts[one.Number] = Has(one.Number) ? one.Goal : one.Goal * ((one.Number * 37) % 90 + 5) / 100;
            Changed?.Invoke();
        }

        public bool Earn(int number)
        {
            if (TrophyList.Get(number) is not { } one || !got.Add(number)) return false;
            counts[number] = one.Goal;
            Changed?.Invoke();
            return true;
        }

        public void Set(int number, long count)
        {
            counts[number] = count;
            Changed?.Invoke();
        }
    }
}
#endif
