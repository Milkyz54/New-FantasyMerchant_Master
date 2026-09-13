using System.Collections.Generic;
using FantasyMerchant.NPC;

namespace FantasyMerchant.UI
{
    /// <summary>While a shop panel is open, linked <see cref="ShopNpcWander"/> instances stay idle.</summary>
    public static class NpcShopWanderPauseRules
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

        public static void ResumeAll()
        {
            Paused.Clear();
        }
    }
}
