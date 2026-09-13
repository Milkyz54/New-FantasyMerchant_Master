using FantasyMerchant.NPC;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>§P5-F — copy for heart milestone + marriage result toasts (Design §13.5–13.6).</summary>
    public static class NPCRelationshipMilestoneRules
    {
        public const int MaxRedHearts = 10;
        public const int CloseFriendHearts = 8;
        public const int MarriagePinkHeartsRequired = 10;

        public static string FormatHeartMilestone(string npcDisplayName, int redHearts)
        {
            string name = string.IsNullOrWhiteSpace(npcDisplayName) ? "NPC" : npcDisplayName.Trim();
            int remaining = Mathf.Max(0, CloseFriendHearts - redHearts);
            string unlockHint = redHearts >= CloseFriendHearts
                ? "Close Friend reached!"
                : $"Unlocked: new dialogue · {remaining} more to Close Friend";
            return $"\U0001F495 Relationship improved! {name} \u2014 \u2764\uFE0F {redHearts}/{MaxRedHearts} \u00B7 {unlockHint}";
        }

        public static string FormatMarriageAccepted(string npcDisplayName)
        {
            string name = string.IsNullOrWhiteSpace(npcDisplayName) ? "NPC" : npcDisplayName.Trim();
            return $"\U0001F48D {name} said yes! Wedding event \u00B7 daily gifts";
        }

        public static string FormatMarriageRejected(string npcDisplayName, int pinkHearts)
        {
            string name = string.IsNullOrWhiteSpace(npcDisplayName) ? "NPC" : npcDisplayName.Trim();
            int need = Mathf.Max(0, MarriagePinkHeartsRequired - pinkHearts);
            return $"\U0001F494 Too soon... {name} isn't ready \u00B7 Need \U0001FA77\u00D7{MarriagePinkHeartsRequired} (now: \U0001FA77\u00D7{pinkHearts}) \u00B7 {need} more";
        }

        public static string ResolveNpcDisplayName(string npcId)
        {
            if (string.IsNullOrWhiteSpace(npcId))
            {
                return "NPC";
            }

            NPCRelationshipSystem rel = NPCRelationshipSystem.Instance;
            if (rel != null && rel.TryGetNPCData(npcId, out NPCData data) && data != null)
            {
                if (!string.IsNullOrWhiteSpace(data.nameEn))
                {
                    return data.nameEn.Trim();
                }
            }

            return npcId.Trim();
        }
    }
}
