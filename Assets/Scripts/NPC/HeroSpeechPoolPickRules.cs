using System;
using System.Collections.Generic;

namespace FantasyMerchant.NPC
{
    /// <summary>Anti-repeat line picker for hero speech pools (no 3 identical picks in a row).</summary>
    public static class HeroSpeechPoolPickRules
    {
        private static readonly Dictionary<string, List<int>> RecentIndices =
            new Dictionary<string, List<int>>(StringComparer.OrdinalIgnoreCase);

        public static void ResetForTests()
        {
            RecentIndices.Clear();
        }

        public static string PickLine(string triggerId, string heroClass, string[] lines, System.Random rng)
        {
            if (lines == null || lines.Length == 0)
            {
                return null;
            }

            if (lines.Length == 1)
            {
                return lines[0];
            }

            string key = MakeKey(triggerId, heroClass);
            RecentIndices.TryGetValue(key, out List<int> recent);
            int idx = DialogueAntiRepeatPickRules.PickIndex(lines.Length, recent, rng);
            DialogueAntiRepeatPickRules.RecordPick(RecentIndices, key, idx);
            return lines[idx];
        }

        private static string MakeKey(string triggerId, string heroClass)
        {
            return (triggerId ?? string.Empty).Trim().ToLowerInvariant()
                + "|"
                + (heroClass ?? string.Empty).Trim().ToLowerInvariant();
        }
    }
}
