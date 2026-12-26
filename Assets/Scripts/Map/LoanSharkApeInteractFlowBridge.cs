using FantasyMerchant.City;
using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>Routes E/G at Ape to repay panel, tomorrow panel, or borrow offer panel.</summary>
    public static class LoanSharkApeInteractFlowBridge
    {
        private const string DefaultPlanId = "STARTER_LOAN";

        public static void HandleApeInteract(Component ape = null)
        {
            if (!LoanSharkApeInteractFlowGateBridge.TryEnterInteract())
            {
                return;
            }

            CityFinanceSystem finance = LoanSharkFinanceCanonicalResolveBridge.Resolve();
            LoanSharkFinanceEnsureBridge.EnsureInitialized(finance);
            if (finance == null)
            {
                Debug.LogWarning("[LoanShark] Ape interact — finance not ready.");
                return;
            }

            if (LoanSharkBorrowerDebtGateBridge.RequiresRepayBeforeNewBorrow(finance))
            {
                LoanSharkApeDebtRepayPanel.Show(finance.OutstandingLoanDebt);
                WindowReach.Keep(ape, () => LoanSharkApeDebtRepayPanel.IsShown, LoanSharkApeDebtRepayPanel.HidePanel);
                return;
            }

            if (LoanBorrowEligibilityBridge.IsBeforeFirstLoanDay())
            {
                LoanSharkApeBorrowTomorrowPanel.Show(words: $"I never lend to a newcomer.\nCome back on day {LoanBorrowEligibilityBridge.FirstLoanDay}. HAHAHAHA!");
                return;
            }

            if (LoanRepayBorrowCooldownBridge.BlocksBorrowUntilNextDay())
            {
                LoanSharkApeBorrowTomorrowPanel.Show();
                return;
            }

            if (!LoanSharkBorrowerDebtGateBridge.CanShowBorrowOffer(finance))
            {
                if (!LoanBorrowEligibilityBridge.CanRequestNewLoan(finance, out string blockMsg))
                {
                    Debug.LogWarning($"[LoanShark] Borrow blocked: {blockMsg}");
                }

                return;
            }

            int principal = LoanSharkLoanPlanReadBridge.TryGetPrincipal(finance, DefaultPlanId);
            LoanSharkApeBorrowOfferPanel.Show(principal);
            WindowReach.Keep(ape, () => LoanSharkApeBorrowOfferPanel.IsShown, LoanSharkApeBorrowOfferPanel.HidePanel);
        }
    }
}
