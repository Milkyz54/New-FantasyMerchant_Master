using FantasyMerchant.City;
using FantasyMerchant.Map;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>What the two buttons of the money lender's letter do: pay the whole loan, or send him on his way.</summary>
    public static class DelinquencyLoanAlertChoiceBridge
    {
        public static bool TryPayFullOutstandingDebt()
        {
            bool ok = LoanSharkDebtRepayBridge.TryPayFullOutstandingDebt(out string status);
            Debug.Log($"[DelinquencyLoan] {status}");
            return ok;
        }

        public static void ConfirmDeclineAndStartApeCountdown()
        {
            LoanSharkApeSabotageCountdownBridge.ScheduleAfterAlert();
            Debug.Log("[DelinquencyLoan] Player declined payment — Ape countdown started.");
        }
    }
}
