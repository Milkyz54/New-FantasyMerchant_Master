using System.Collections.Generic;

namespace FantasyMerchant.UI
{
    /// <summary>§P5-F — detect red-heart increases without editing NPCRelationshipSystem.</summary>
    public static class NPCRelationshipMilestoneHeartTrackRules
    {
        private static readonly Dictionary<string, int> s_lastRedHearts =
            new Dictionary<string, int>(System.StringComparer.OrdinalIgnoreCase);

        public static bool TryConsumeHeartIncrease(string npcId, int currentRedHearts, out int newHeartLevel)
        {
            newHeartLevel = 0;
            if (string.IsNullOrWhiteSpace(npcId))
            {
                return false;
            }

            string key = npcId.Trim();
            if (!s_lastRedHearts.TryGetValue(key, out int previous))
            {
                s_lastRedHearts[key] = currentRedHearts;
                return false;
            }

            if (currentRedHearts <= previous)
            {
                s_lastRedHearts[key] = currentRedHearts;
                return false;
            }

            newHeartLevel = currentRedHearts;
            s_lastRedHearts[key] = currentRedHearts;
            return true;
        }

        public static void ResetForTests()
        {
            s_lastRedHearts.Clear();
        }
    }
}
