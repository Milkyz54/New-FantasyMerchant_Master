using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>Full outstanding repayment shared by Sleep alert and Ape interior panel.</summary>
    public static class LoanSharkDebtRepayBridge
    {
        public static bool TryPayFullOutstandingDebt(out string statusMessage)
        {
            CityFinanceSystem finance = LoanSharkFinanceCanonicalResolveBridge.Resolve();
            LoanSharkFinanceEnsureBridge.EnsureInitialized(finance);
            if (finance == null)
            {
                statusMessage = "Finance system not ready.";
                return false;
            }

            if (!LoanSharkBorrowerDebtGateBridge.RequiresRepayBeforeNewBorrow(finance))
            {
                statusMessage = "No outstanding loan to repay.";
                return false;
            }

            int debt = finance.OutstandingLoanDebt;
            if (!finance.TryRepayOutstandingDebt(debt))
            {
                statusMessage = $"Not enough gold to repay {debt}G.";
                return false;
            }

            if (LoanSharkBorrowerDebtGateBridge.RequiresRepayBeforeNewBorrow(finance))
            {
                statusMessage = "Repayment did not clear the loan.";
                return false;
            }

            DelinquencySystem delinquency = Object.FindFirstObjectByType<DelinquencySystem>(FindObjectsInactive.Include);
            delinquency?.RecordPayment();
            LoanManualPaymentDayBridge.NotifyManualDebtPayment();
            LoanRepayBorrowCooldownBridge.NotifyFullDebtRepaid();
            statusMessage = $"Debt repaid: {debt}G. You may borrow again tomorrow.";
            Debug.Log($"[LoanShark] Full debt repaid: {debt}G.");
            return true;
        }
    }
}
