using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Map;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Pay full loan debt or decline and start the Ape sabotage countdown from the alert panel.</summary>
    public static class DelinquencyLoanAlertChoiceBridge
    {
        public static bool TryPayFullOutstandingDebt()
        {
            bool ok = LoanSharkDebtRepayBridge.TryPayFullOutstandingDebt(out string status);
            DelinquencyLoanAlertPanel.SetStatusMessage(status);
            if (ok)
            {
                DelinquencyLoanAlertPanel.HidePanel();
            }

            return ok;
        }

        public static void ConfirmDeclineAndStartApeCountdown()
        {
            DelinquencyLoanAlertPanel.SetStatusMessage(
                "Ape will strike commercial buildings on the shopping-center pad.");
            DelinquencyLoanAlertPanel.SetChoiceButtonsVisible(false);
            LoanSharkApeSabotageCountdownBridge.ScheduleAfterAlert();
            Debug.Log("[DelinquencyLoan] Player declined payment — Ape countdown started.");
        }
    }
}
