using FantasyMerchant.City;
using FantasyMerchant.Economy;

namespace FantasyMerchant.Map
{
    /// <summary>Whether Ape may approve a new loan (debt cleared + not same day as repayment).</summary>
    public static class LoanBorrowEligibilityBridge
    {
        public static bool CanRequestNewLoan(CityFinanceSystem finance, out string message)
        {
            if (finance == null)
            {
                message = "Finance system not ready.";
                return false;
            }

            LoanSharkFinanceEnsureBridge.EnsureInitialized(finance);

            if (finance.HasActiveLoan || finance.OutstandingLoanDebt > 0)
            {
                message = "Pay your existing debt before borrowing again.";
                return false;
            }

            if (LoanRepayBorrowCooldownBridge.BlocksBorrowUntilNextDay())
            {
                message = "Debt cleared. You may borrow again tomorrow.";
                return false;
            }

            message = string.Empty;
            return true;
        }
    }
}
