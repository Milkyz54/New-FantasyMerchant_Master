using FantasyMerchant.House;

namespace FantasyMerchant.UI
{
    /// <summary>When Robin shop panels are open, hide the floating [E] Open shop hint.</summary>
    public static class InteractionHintConstructionNpcRules
    {
        public static bool CanShowRobinOpenHint(ConstructionShopNpc npc)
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
