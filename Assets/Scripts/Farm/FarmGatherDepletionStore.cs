using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>
    /// FT-2b: remembers which gather-node spots are depleted and on which in-game day, keyed by
    /// scene + rounded position. Survives scene reloads (static, in-memory) so re-entering a zone does
    /// NOT refill nodes — they only regrow once the required number of days has passed.
    /// </summary>
    public static class FarmGatherDepletionStore
    {
        private static readonly Dictionary<string, int> depletedDayByKey = new Dictionary<string, int>();

        private static readonly Dictionary<string, int> partial = new Dictionary<string, int>();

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
        }

        private static string Key(string sceneName, Vector3 position)
        {
            return sceneName + "|" + Mathf.RoundToInt(position.x) + "|" + Mathf.RoundToInt(position.y);
        }
    }
}
