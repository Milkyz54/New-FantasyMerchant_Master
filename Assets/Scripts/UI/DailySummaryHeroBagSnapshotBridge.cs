using System.Collections.Generic;
using FantasyMerchant.Farm;
using FantasyMerchant.Inventory;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Day-start / day-end hero bag totals for <see cref="SleepPanel"/> daily summary (§HS6c).</summary>
    public static class DailySummaryHeroBagSnapshotBridge
    {
        private static int dayStartHeroItemCount;

        public static void CaptureDayStart()
        {
            dayStartHeroItemCount = CountActiveHeroTotalItems();
        }

        public static int GetDeltaSinceCapture()
        {
            return Mathf.Max(0, CountActiveHeroTotalItems() - dayStartHeroItemCount);
        }

        public static int CountActiveHeroTotalItems()
        {
            HeroInventorySystem heroInv = HeroInventorySystem.Instance;
            if (heroInv == null)
            {
                return 0;
            }

            string heroId = FarmPlotHeroBagBridge.ResolveActiveHeroId();
            IReadOnlyList<HeroItemSlot> bag = heroInv.GetBagReadOnly(heroId);
            if (bag == null)
            {
                return 0;
            }

            int total = 0;
            for (int i = 0; i < bag.Count; i++)
            {
                if (!bag[i].IsEmpty && bag[i].quantity > 0)
                {
                    total += bag[i].quantity;
                }
            }

            return total;
        }
    }
}
