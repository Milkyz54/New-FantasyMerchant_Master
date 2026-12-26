using FantasyMerchant.NPC;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.UI
{
    /// <summary>When the Wedding Shop panel is open, hide the floating [E] Open shop hint.</summary>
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

            return npc.IsPlayerNearby;
        }

        /// <summary>While its panel is open E does nothing else, so no other hint may offer that key either.</summary>
        public static bool IsPanelOpen()
        {
            if (!InteractionHintGiftNpcBridgeScopeRules.ShouldSyncHints(SceneManager.GetActiveScene()))
            {
                return false;
            }

            WeddingShopNpc npc = Object.FindFirstObjectByType<WeddingShopNpc>();
            return npc != null && npc.IsShopOpen;
        }
    }
}
