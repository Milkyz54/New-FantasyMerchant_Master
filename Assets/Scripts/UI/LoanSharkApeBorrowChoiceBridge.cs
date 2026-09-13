using FantasyMerchant.Economy;
using FantasyMerchant.Map;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Confirms borrow from the Ape offer panel and shows laugh / error feedback.</summary>
    public static class LoanSharkApeBorrowChoiceBridge
    {
        public static void ConfirmBorrow(string planId)
        {
            CityFinanceSystem finance = LoanSharkFinanceCanonicalResolveBridge.Resolve();
            LoanSharkFinanceEnsureBridge.EnsureInitialized(finance);
            if (finance == null)
            {
                LoanSharkApeBorrowOfferPanel.HidePanel();
                Debug.LogWarning("[LoanShark] Borrow failed — finance not ready.");
                return;
            }

            LedgerSystem ledger = LedgerSystem.Instance ??
                Object.FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include);
            int goldBefore = ledger != null ? ledger.Gold : 0;
            int principal = LoanSharkLoanPlanReadBridge.TryGetPrincipal(finance, planId);

            LoanSharkApeBorrowOfferPanel.HidePanel();

            bool ok = LoanSharkLoanRequestBridge.TryRequestLoan(finance, planId, out string message);
            int goldAfter = ledger != null ? ledger.Gold : 0;

            if (ok)
            {
                Debug.Log(
                    $"[LoanShark] Loan disbursed plan={planId} principal={principal} " +
                    $"gold {goldBefore} -> {goldAfter} (+{goldAfter - goldBefore}).");
                LoanSharkApeBorrowLaughPanel.Show();
                return;
            }

            Debug.LogWarning($"[LoanShark] Borrow denied: {message}");
            LoanSharkApeBorrowLaughPanel.Show(3f);
        }
    }
}
