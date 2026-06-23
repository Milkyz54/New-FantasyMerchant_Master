using FantasyMerchant.NPC;

namespace FantasyMerchant.UI
{
    /// <summary>§P5-F — marriage proposal rejected → milestone toast (called from ProposeInteraction).</summary>
    public static class NPCRelationshipMilestoneMarriageRejectBridge
    {
        public static void TryShowRejected(string npcId)
        {
            NPCRelationshipSystem rel = NPCRelationshipSystem.Instance;
            int pink = rel != null ? rel.GetPinkHearts(npcId) : 0;
            NPCRelationshipMilestone.ShowMarriageRejected(npcId, pink);
        }
    }
}
