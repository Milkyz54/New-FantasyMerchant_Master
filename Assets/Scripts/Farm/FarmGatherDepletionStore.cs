using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>
    /// FT-2b: remembers which gather-node spots are depleted and on which in-game day, keyed by
    /// scene + rounded position. Survives scene reloads (static) and is written to the save, so neither re-entering a zone nor
    /// loading a game refills nodes — they only regrow once the required number of days has passed.
    /// </summary>
    public static class FarmGatherDepletionStore
    {
        private static readonly Dictionary<string, int> depletedDayByKey = new Dictionary<string, int>();

        private static readonly Dictionary<string, int> partial = new Dictionary<string, int>();

        /// <summary>Longest any resource takes to regrow, with room to spare; older notes say nothing any more.</summary>
        public const int KeepDays = 14;

        /// <summary>Goes up when the whole store is replaced (new game, load), so whoever shows it can look again.</summary>
        public static int Version { get; private set; }

        public static void RecordPartial(string scene, Vector3 position, int remaining)
        {
            if (remaining > 0) partial[Key(scene, position)] = remaining;
        }

        public static int Remaining(string scene, Vector3 position, int initial) =>
            partial.TryGetValue(Key(scene, position), out int left) ? Mathf.Min(initial, left) : initial;

        public static void MarkDepleted(string sceneName, Vector3 position, int day)
        {
            partial.Remove(Key(sceneName, position));
            depletedDayByKey[Key(sceneName, position)] = day;
        }

        public static bool TryGetDepletedDay(string sceneName, Vector3 position, out int day)
        {
            return depletedDayByKey.TryGetValue(Key(sceneName, position), out day);
        }

        public static void ClearDepleted(string sceneName, Vector3 position)
        {
            depletedDayByKey.Remove(Key(sceneName, position));
        }

        public static void ResetForTests() => ResetSession();

        public static void ResetSession()
        {
            partial.Clear();
            depletedDayByKey.Clear();
            Version++;
        }

        public static void Capture(int today, out string[] spots, out int[] days, out string[] begunSpots, out int[] begunLeft)
        {
            var kept = new List<KeyValuePair<string, int>>();
            foreach (KeyValuePair<string, int> spot in depletedDayByKey)
                if (today - spot.Value <= KeepDays) kept.Add(spot);
            Split(kept, out spots, out days);
            Split(partial, out begunSpots, out begunLeft);
        }

        /// <summary>Saves from before this was kept bring nothing: everything stands, as it did after every load until then.</summary>
        public static void Restore(string[] spots, int[] days, string[] begunSpots, int[] begunLeft)
        {
            ResetSession();
            Fill(depletedDayByKey, spots, days);
            Fill(partial, begunSpots, begunLeft);
        }

        private static void Split(ICollection<KeyValuePair<string, int>> from, out string[] keys, out int[] values)
        {
            keys = new string[from.Count];
            values = new int[from.Count];
            int i = 0;
            foreach (KeyValuePair<string, int> pair in from)
            {
                keys[i] = pair.Key;
                values[i++] = pair.Value;
            }
        }

        private static void Fill(Dictionary<string, int> into, string[] keys, int[] values)
        {
            for (int i = 0; keys != null && values != null && i < keys.Length && i < values.Length; i++)
                if (!string.IsNullOrEmpty(keys[i])) into[keys[i]] = values[i];
        }

        private static string Key(string sceneName, Vector3 position)
        {
            return sceneName + "|" + Mathf.RoundToInt(position.x) + "|" + Mathf.RoundToInt(position.y);
        }
    }
}
