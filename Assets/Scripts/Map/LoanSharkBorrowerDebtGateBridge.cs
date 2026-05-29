using FantasyMerchant.Economy;

namespace FantasyMerchant.Map
{
    /// <summary>When a real outstanding loan must be cleared before a new Ape borrow.</summary>
    public static class LoanSharkBorrowerDebtGateBridge
    {
        public static bool RequiresRepayBeforeNewBorrow(CityFinanceSystem finance)
        {
            return finance != null
                && finance.HasActiveLoan
                && finance.OutstandingLoanDebt > 0;
        }

        public static bool CanShowBorrowOffer(CityFinanceSystem finance)
        {
            if (finance == null || RequiresRepayBeforeNewBorrow(finance))
            {
                return false;
            }

            if (FantasyMerchant.City.LoanRepayBorrowCooldownBridge.BlocksBorrowUntilNextDay())
            {
                return false;
            }

            return LoanBorrowEligibilityBridge.CanRequestNewLoan(finance, out _);
        }
    }
}
