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

        public static void MarkDepleted(string sceneName, Vector3 position, int day)
        {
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

        public static void ResetForTests()
        {
            depletedDayByKey.Clear();
        }

        private static string Key(string sceneName, Vector3 position)
        {
            return sceneName + "|" + Mathf.RoundToInt(position.x) + "|" + Mathf.RoundToInt(position.y);
        }
    }
}
