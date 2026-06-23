using FantasyMerchant.House;
using FantasyMerchant.NPC;
using FantasyMerchant.Player;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Freeze shop NPC wander while buy/sell panels are open.</summary>
    public static class NpcShopWanderPauseBridge
    {
        public const float NearestWanderSearchRadius = 5f;

        public static Transform PendingMerchantAnchor { get; set; }

        public static void OnShopOpened(Transform preferredMerchant = null)
        {
            Transform anchor = preferredMerchant ?? PendingMerchantAnchor;
            PendingMerchantAnchor = null;

            if (TryPauseWanderOn(anchor))
            {
                return;
            }

            PauseNearestShopNpcWanderToPlayer();
        }

        public static void OnShopClosed()
        {
            PendingMerchantAnchor = null;
            NpcShopWanderPauseRules.ResumeAll();
        }

        private static bool TryPauseWanderOn(Transform anchor)
        {
            if (anchor == null)
            {
                return false;
            }

            ShopNpcWander wander = FindWander(anchor);
            if (wander == null)
            {
                return false;
            }

            NpcShopWanderPauseRules.Pause(wander);
            return true;
        }

        private static void PauseNearestShopNpcWanderToPlayer()
        {
            Transform player = ResolvePlayerTransform();
            if (player == null)
            {
                return;
            }

            ShopNpcWander[] wanders = Object.FindObjectsByType<ShopNpcWander>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            ShopNpcWander best = null;
            float bestDist = NearestWanderSearchRadius;
            Vector3 playerPos = player.position;
            for (int i = 0; i < wanders.Length; i++)
            {
                ShopNpcWander wander = wanders[i];
                if (wander == null)
                {
                    continue;
                }

                float dist = Vector3.Distance(playerPos, wander.transform.position);
                if (dist <= bestDist)
                {
                    bestDist = dist;
                    best = wander;
                }
            }

            NpcShopWanderPauseRules.Pause(best);
        }

        private static ShopNpcWander FindWander(Transform anchor)
        {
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

        private static Transform ResolvePlayerTransform()
        {
            PlayerStats stats = PlayerStats.Instance
                ?? Object.FindFirstObjectByType<PlayerStats>(FindObjectsInactive.Include);
            return stats != null ? stats.transform : null;
        }
    }
}
