using System;
using FantasyMerchant.City;
using FantasyMerchant.Economy;
using FantasyMerchant.Map;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// The money lender's last word at bedtime (plan V9 §21.2, §21.6.3). It is asked for before the day ends: whoever pays now has nothing
    /// broken in the morning. This object stays switched on while the letter lies on the screen, which is how the bed knows that it waits.
    /// </summary>
    public class ApeWarningPanel : MonoBehaviour
    {
        /// <summary>The letter lies on the screen and has not been answered.</summary>
        public bool IsAsking { get; private set; }

        private void Awake() => gameObject.SetActive(false);

        /// <summary>True when the letter is on the screen; one of the two is called once it has been put away.</summary>
        public bool TryShowBeforeSummary(Action repayComplete, Action acknowledgeComplete)
        {
            CityFinanceSystem finance = LoanSharkFinanceResolveBridge.ResolveFinance();
            int days = LoanDelinquencyActionRules.GetDisplayOverdueDays(finance);
            if (!ApeLetterRules.WarnsAtBedtime(LoanDelinquencyActionRules.HasActiveLoan(finance), days))
            {
                gameObject.SetActive(false);
                return false;
            }

            IsAsking = true;
            gameObject.SetActive(true);
            DelinquencyLoanAlertPanel.ShowBedtimeWarning(days, finance.OutstandingLoanDebt, () => Close(repayComplete), () => Close(acknowledgeComplete));
            return true;
        }

        private void Close(Action then)
        {
            IsAsking = false;
            gameObject.SetActive(false);
            then?.Invoke();
        }
    }
}
