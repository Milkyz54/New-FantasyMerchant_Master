using FantasyMerchant.NPC;

namespace FantasyMerchant.UI
{
    /// <summary>When the Wedding Shop panel is open, hide the floating [F] Open shop hint.</summary>
    public static class InteractionHintWeddingNpcRules
    {
        public static bool CanShowWeddingOpenHint(WeddingShopNpc npc)
        {
            if (npc == null || !npc.isActiveAndEnabled)
            {
                return false;
            }

            if (npc.IsShopOpen)
            {
                return false;
            }

            return InteractionHintGiftNpcProximityRules.IsPlayerNearTransform(npc.transform);
        }
    }
}
