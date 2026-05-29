using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.Economy
{
    /// <summary>Sleep day advance → Merchant EXP (MP4).</summary>
    public static class MerchantExpSleepBridge
    {
        public static void OnDayAdvanced(int dayIndex)
        {
            if (dayIndex < 0)
            {
                return;
            }

            MerchantExpGrantBridge.TryGrant(MerchantExpRules.SleepExpPerDay, "sleep_day:" + dayIndex);
        }
    }
}
