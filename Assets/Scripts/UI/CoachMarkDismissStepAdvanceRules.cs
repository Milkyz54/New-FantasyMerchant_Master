using System;
using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using FantasyMerchant.Map;

namespace FantasyMerchant.UI
{
    /// <summary>§P2-A — auto-advance dismiss-only CoachMark steps when the player completes the hinted action.</summary>
    public static class CoachMarkDismissStepAdvanceRules
    {
        private static int s_step7StartDay = -1;

        public static void ResetTransientState()
        {
            s_step7StartDay = -1;
        }

        public static bool ShouldAutoAdvanceOnPoll(int step, int currentDay, bool npcShopOpenedThisStep)
        {
            switch (step)
            {
                case 1:
                    return CoachMarkTradeZoneAdvanceRules.IsInTradeZoneContext();
                case 2:
                    return npcShopOpenedThisStep;
                case 3:
                    return HasFarmToolEquipped();
                case 7:
                    return ShouldAdvanceGrowingHint(step, currentDay);
                case 8:
                    return MapZoneManager.Instance != null
                        && MapZoneManager.Instance.CurrentZone == ZoneType.DungeonEntrance;
                default:
                    return false;
            }
        }

        public static bool ShouldAutoAdvanceOnHeroBagSell(int step) => step == 9;

        private static bool HasFarmToolEquipped()
        {
            string toolId = FarmToolSystem.ResolveEquippedToolId();
            if (string.IsNullOrWhiteSpace(toolId))
            {
                return false;
            }

            return ItemDatabase.TryGetItem(toolId.Trim(), out ItemDbEntry entry)
                && string.Equals(entry.itemType, "FarmTool", StringComparison.OrdinalIgnoreCase);
        }

        private static bool ShouldAdvanceGrowingHint(int step, int currentDay)
        {
            if (step != 7)
            {
                return false;
            }

            int day = currentDay < 1 ? 1 : currentDay;
            if (s_step7StartDay < 0)
            {
                s_step7StartDay = day;
                return false;
            }

            return day > s_step7StartDay;
        }
    }
}
