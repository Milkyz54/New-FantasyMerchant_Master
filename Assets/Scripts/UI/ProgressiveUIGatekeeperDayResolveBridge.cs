using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>§P2-B — shared calendar day for progressive gates (TotalDaysElapsed + 1).</summary>
    public static class ProgressiveUIGatekeeperDayResolveBridge
    {
        public static int GetCurrentDay()
        {
            DailyCycleSystem cycle = DailyCycleSystem.Instance ??
                Object.FindFirstObjectByType<DailyCycleSystem>(FindObjectsInactive.Include);
            return cycle != null ? cycle.TotalDaysElapsed + 1 : 1;
        }
    }
}
