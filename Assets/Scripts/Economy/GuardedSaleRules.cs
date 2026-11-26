using System;

namespace FantasyMerchant.Economy
{
    /// <summary>
    /// V9 K3 — the replay-guarded commit used by sell paths that do not remove items through InventorySystem
    /// (hero bag, NPC-shop fallback when no MarketSystem exists). Same order as MarketSystem:
    /// guard check → quote/overflow check → remove items → Ledger → Q → commit result.
    /// </summary>
    public static class GuardedSaleRules
    {
        public static bool TryCommit(
            string owner,
            TransactionId transactionId,
            int currentDayIndex,
            long quotedTotal,
            Func<bool> removeItems,
            ILedgerSystem ledger,
            string ledgerSource,
            string itemId,
            int amount,
            out int goldPaid,
            out bool wasRetry)
        {
            goldPaid = 0;
            wasRetry = false;
            ReplayDecision decision = TransactionReplayGuard.Check(owner, transactionId, currentDayIndex, out TransactionResult previous);
            if (decision == ReplayDecision.ReturnPrevious)
            {
                goldPaid = previous.amount;
                wasRetry = true;
                return previous.success;
            }

            if (decision == ReplayDecision.Reject || ledger == null || removeItems == null
                || quotedTotal <= 0 || quotedTotal > int.MaxValue) // Q18: never sell for 0
            {
                return false;
            }

            if (!removeItems())
            {
                return false;
            }

            goldPaid = (int)quotedTotal;
            ledger.RecordIncome(ledgerSource, goldPaid);
            MarketDemandState.AddSold(itemId, amount);
            TransactionReplayGuard.Commit(owner, transactionId, new TransactionResult { success = true, amount = goldPaid });
            return true;
        }
    }
}
