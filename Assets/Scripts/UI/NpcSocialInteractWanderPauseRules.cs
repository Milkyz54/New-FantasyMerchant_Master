using System.Collections.Generic;
using FantasyMerchant.NPC;

namespace FantasyMerchant.UI
{
    /// <summary>While talking or gifting, linked <see cref="ShopNpcWander"/> instances stay idle.</summary>
    public static class NpcSocialInteractWanderPauseRules
    {
        private static readonly HashSet<ShopNpcWander> Paused = new HashSet<ShopNpcWander>();

        public static bool IsPaused(ShopNpcWander wander) =>
            wander != null && Paused.Contains(wander);

        public static void Pause(ShopNpcWander wander)
        {
            if (wander != null)
            {
                Paused.Add(wander);
            }
        }

        public static void Resume(ShopNpcWander wander)
        {
            if (wander != null)
            {
                Paused.Remove(wander);
            }
        }
    }
}
