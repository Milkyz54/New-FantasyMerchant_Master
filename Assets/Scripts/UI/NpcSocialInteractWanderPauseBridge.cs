using FantasyMerchant.NPC;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Freeze shop NPC wander while dialogue or gift menus are open.</summary>
    public static class NpcSocialInteractWanderPauseBridge
    {
        private static ShopNpcWander dialoguePausedWander;
        private static ShopNpcWander giftPausedWander;

        public static void OnDialogueOpened(Transform npcAnchor)
        {
            ShopNpcWander wander = FindWander(npcAnchor);
            if (wander == null)
            {
                return;
            }

            if (dialoguePausedWander != null && dialoguePausedWander != wander)
            {
                NpcSocialInteractWanderPauseRules.Resume(dialoguePausedWander);
            }

            dialoguePausedWander = wander;
            NpcSocialInteractWanderPauseRules.Pause(wander);
        }

        public static void OnDialogueClosed()
        {
            if (dialoguePausedWander == null)
            {
                return;
            }

            NpcSocialInteractWanderPauseRules.Resume(dialoguePausedWander);
            dialoguePausedWander = null;
        }

        public static void OnGiftMenuOpened(Transform npcAnchor)
        {
            ShopNpcWander wander = FindWander(npcAnchor);
            if (wander == null)
            {
                return;
            }

            giftPausedWander = wander;
            NpcSocialInteractWanderPauseRules.Pause(wander);
        }

        public static void OnGiftMenuClosed(Transform npcAnchor)
        {
            ShopNpcWander wander = FindWander(npcAnchor);
            if (wander == null)
            {
                wander = giftPausedWander;
            }

            if (wander == null)
            {
                return;
            }

            NpcSocialInteractWanderPauseRules.Resume(wander);
            if (giftPausedWander == wander)
            {
                giftPausedWander = null;
            }
        }

        private static ShopNpcWander FindWander(Transform anchor)
        {
            if (anchor == null)
            {
                return null;
            }

            ShopNpcWander wander = anchor.GetComponent<ShopNpcWander>();
            if (wander != null)
            {
                return wander;
            }

            wander = anchor.GetComponentInChildren<ShopNpcWander>(true);
            if (wander != null)
            {
                return wander;
            }

            return anchor.GetComponentInParent<ShopNpcWander>();
        }
    }
}
