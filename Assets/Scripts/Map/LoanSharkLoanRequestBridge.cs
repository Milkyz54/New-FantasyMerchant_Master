using System;
using FantasyMerchant.Economy;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>Runtime loan request with clear player-facing errors (no CityFinanceSystem edits).</summary>
    public static class LoanSharkLoanRequestBridge
    {
        public static bool TryRequestLoan(CityFinanceSystem finance, string planId, out string message)
        {
            if (finance == null)
            {
                message = "Finance system not ready.";
                return false;
            }

            finance.SetLoansEnabled(true);
            if (!LoanBorrowEligibilityBridge.CanRequestNewLoan(finance, out message))
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(planId))
            {
                message = "Loan plan id is empty.";
                return false;
            }

            LedgerSystem ledger = LedgerSystem.Instance ??
                UnityEngine.Object.FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include);
            if (ledger == null)
            {
                message = "Ledger not ready — wait for bootstrap.";
                return false;
            }

            if (!PlanExists(finance, planId))
            {
                message = $"Loan plan '{planId}' is not loaded.";
                return false;
            }

            LedgerSystem ledgerBefore = LedgerSystem.Instance ??
                UnityEngine.Object.FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include);
            int goldBefore = ledgerBefore != null ? ledgerBefore.Gold : 0;

            bool ok = finance.TryTakeLoanFromApeNpc(planId);
            int goldAfter = ledgerBefore != null ? ledgerBefore.Gold : 0;
            if (ok && goldAfter <= goldBefore)
            {
                Debug.LogWarning(
                    $"[LoanShark] Loan approved but gold unchanged ({goldBefore} -> {goldAfter}). " +
                    "Check duplicate CityFinanceSystem hosts.");
            }

            message = ok
                ? $"Loan approved ({planId}). +{Mathf.Max(0, goldAfter - goldBefore)} Gold."
                : "Loan denied — check Console for [LoanShark] details.";
            return ok;
        }

        private static bool PlanExists(CityFinanceSystem finance, string planId)
        {
            var ids = finance.GetAvailablePlanIds();
            for (int i = 0; i < ids.Count; i++)
            {
                if (string.Equals(ids[i], planId, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
