using System.Collections.Generic;

namespace FantasyMerchant.NPC
{
    /// <summary>Shared anti-repeat picker — avoids consecutive repeats and 3-in-a-row repeats.</summary>
    public static class DialogueAntiRepeatPickRules
    {
        public static int PickIndex(int poolLength, IReadOnlyList<int> recent, System.Random rng)
        {
            if (poolLength <= 1)
            {
                return 0;
            }

            int forbidden = ResolveForbiddenIndex(recent);
            int idx = rng != null ? rng.Next(0, poolLength) : UnityEngine.Random.Range(0, poolLength);
            int attempts = 0;
            while ((idx == forbidden || IsImmediateRepeat(recent, idx)) && attempts < 24)
            {
                idx = rng != null ? rng.Next(0, poolLength) : UnityEngine.Random.Range(0, poolLength);
                attempts++;
            }

            if (idx == forbidden || IsImmediateRepeat(recent, idx))
            {
                idx = (forbidden + 1 + attempts) % poolLength;
                if (IsImmediateRepeat(recent, idx))
                {
                    idx = (idx + 1) % poolLength;
                }
            }

            return idx;
        }

        public static void RecordPick(
            Dictionary<string, List<int>> history,
            string key,
            int idx,
            int maxHistory = 2)
        {
            if (history == null || string.IsNullOrWhiteSpace(key))
            {
                return;
            }

            if (!history.TryGetValue(key, out List<int> list))
            {
                list = new List<int>(maxHistory);
                history[key] = list;
            }

            list.Insert(0, idx);
            while (list.Count > maxHistory)
            {
                list.RemoveAt(list.Count - 1);
            }
        }

        private static int ResolveForbiddenIndex(IReadOnlyList<int> recent)
        {
            if (recent == null || recent.Count < 2)
            {
                return -1;
            }

            return recent[0] == recent[1] ? recent[0] : -1;
        }

        private static bool IsImmediateRepeat(IReadOnlyList<int> recent, int candidate)
        {
            return recent != null && recent.Count > 0 && recent[0] == candidate;
        }
    }
}
