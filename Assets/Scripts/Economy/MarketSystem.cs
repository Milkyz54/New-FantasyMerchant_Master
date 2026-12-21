using FantasyMerchant.Core;
using UnityEngine;
using FantasyMerchant.Environment;
using FantasyMerchant.Hero;

namespace FantasyMerchant.Economy
{
    public class MarketSystem : MonoBehaviour
    {
        [SerializeField] private PriceVolatilitySystem priceVolatility;
        [SerializeField] private DailyCycleSystem dailyCycle;
        [SerializeField] private HeroRosterSystem heroRoster;
        [SerializeField] private bool volatilityEnabled = true;
        [SerializeField] private bool softIntroVolatilityEnabled = true;
        [SerializeField, Range(0f, 1f)] private float softIntroVolatilityPercent = 0.1f;
        private ILedgerSystem ledger;
        private IInventorySystem inventory;

        public void Initialize(ILedgerSystem ledgerSystem, IInventorySystem inventorySystem)
        {
            ledger = ledgerSystem;
            inventory = inventorySystem;
        }

        /// <summary>Legacy entry without a transaction id (no replay protection). V9 K3: use the TransactionId overload.</summary>
        [System.Obsolete("V9 K3: use SellItem(itemId, amount, unitPrice, TransactionId, out goldPaid, out wasRetry) with SellCommandIdCache.")]
        public bool SellItem(string itemId, int amount, int unitPrice)
        {
            return SellItemCore(itemId, amount, unitPrice, MarketSellChannel.Market);
        }

        private bool SellItemCore(string itemId, int amount, int unitPrice, MarketSellChannel channel)
        {
            if (inventory == null || ledger == null || string.IsNullOrWhiteSpace(itemId) || amount <= 0 || unitPrice < 0)
            {
                return false;
            }

            // V9 J2: quote (per-piece demand) and overflow check BEFORE removing items — a rejected sale loses nothing.
            long totalValue = QuoteSellTotal(itemId, amount, unitPrice, channel);
            if (totalValue > int.MaxValue)
            {
                return false;
            }

            if (!inventory.RemoveItem(itemId, amount))
            {
                return false;
            }

            ledger.RecordIncome(MarketChannelRules.LedgerSource(channel), (int)totalValue);
            MarketDemandState.AddSold(itemId, amount);
            LastCommittedSaleGold = (int)totalValue;
            return true;
        }

        /// <summary>Replay-guard owner name for market sales (V9 J3).</summary>
        public const string ReplayOwner = "MarketSell";

        /// <summary>
        /// V9 J3 — idempotent sale: a retry with the same <paramref name="transactionId"/> returns the stored result
        /// without selling again; an older/out-of-window id is rejected. Callers create ids with
        /// <see cref="TransactionReplayGuard.Next"/> once per player command and reuse them on retry.
        /// </summary>
        public bool SellItem(string itemId, int amount, int unitPrice, TransactionId transactionId, out int goldPaid)
        {
            return SellItem(itemId, amount, unitPrice, transactionId, out goldPaid, out _);
        }

        /// <summary>V9 K3 — as above; <paramref name="wasRetry"/> = true when the stored result was returned (no new sale: callers must not grant EXP again).</summary>
        public bool SellItem(string itemId, int amount, int unitPrice, TransactionId transactionId, out int goldPaid, out bool wasRetry)
        {
            return SellItem(itemId, amount, unitPrice, transactionId, MarketSellChannel.Market, out goldPaid, out wasRetry);
        }

        /// <summary>V9 K4 — as above with the sale channel (NPC shop 0.95, market/wedding 1.00).</summary>
        public bool SellItem(
            string itemId,
            int amount,
            int unitPrice,
            TransactionId transactionId,
            MarketSellChannel channel,
            out int goldPaid,
            out bool wasRetry)
        {
            wasRetry = false;
            DailyCycleSystem cycle = dailyCycle != null ? dailyCycle : DailyCycleSystem.Instance;
            int today = cycle != null ? cycle.TotalDaysElapsed : -1;
            ReplayDecision decision = TransactionReplayGuard.Check(ReplayOwner, transactionId, today, out TransactionResult previous);
            if (decision == ReplayDecision.ReturnPrevious)
            {
                goldPaid = previous.amount;
                wasRetry = true;
                return previous.success;
            }

            if (decision == ReplayDecision.Reject)
            {
                goldPaid = 0;
                return false;
            }

            bool ok = SellItemCore(itemId, amount, unitPrice, channel);
            goldPaid = ok ? LastCommittedSaleGold : 0;
            if (ok)
            {
                TransactionReplayGuard.Commit(ReplayOwner, transactionId, new TransactionResult { success = true, amount = goldPaid });
            }

            return ok;
        }

        /// <summary>V9 J2 — gold actually committed by the last successful SellItem (EXP uses this, not the base price).</summary>
        public int LastCommittedSaleGold { get; private set; }

        /// <summary>V9 §4.1 — total for selling <paramref name="amount"/> now (per-piece Q + i − 1, floor per piece).</summary>
        public long QuoteSellTotal(string itemId, int amount, int basePrice)
        {
            return QuoteSellTotal(itemId, amount, basePrice, MarketSellChannel.Market);
        }

        /// <summary>V9 K4 — quote for a given channel (step 9).</summary>
        public long QuoteSellTotal(string itemId, int amount, int basePrice, MarketSellChannel channel)
        {
            ResolveQuoteFactors(itemId, out double marketFactor, out double hero);
            return MarketPriceRules.QuoteTotal(
                Mathf.Max(0, basePrice),
                amount,
                MarketDemandState.GetQ(itemId),
                marketFactor,
                1.0,   // global market (step 7): no system in code yet — VERIFY
                hero,
                MarketChannelRules.Multiplier(channel), // channel (step 9)
                MarketPriceRules.ResolveShopBuyBackCap(itemId)); // §4.3 no buy→sell profit
        }

        private void ResolveQuoteFactors(string itemId, out double marketFactor, out double hero)
        {
            // Steps 2–4: csvMult × season from PriceVolatilitySystem (Phase 3+ only, as before); event = 1 (no event system yet — VERIFY).
            var pricing = priceVolatility != null ? priceVolatility : PriceVolatilitySystem.Active;
            float csvTimesSeason = GamePhaseManager.Current >= GamePhase.Phase3 && volatilityEnabled && pricing != null
                ? pricing.GetMultiplier(itemId)
                : 1f;
            DailyCycleSystem cycle = dailyCycle != null ? dailyCycle : DailyCycleSystem.Instance;
            int dayNumber = cycle != null ? cycle.TotalDaysElapsed + 1 : 1;
            marketFactor = MarketPriceRules.MarketFactor(csvTimesSeason, 1f, dayNumber, softIntroVolatilityEnabled, softIntroVolatilityPercent);
            hero = heroRoster != null ? heroRoster.GetActiveHeroMarketProfitMultiplier() : 1f;
        }

        public void SetVolatilityEnabled(bool enabled)
        {
            volatilityEnabled = enabled;
        }

        /// <summary>V9 J2 — price of the NEXT single piece through the same equation as SellItem.</summary>
        public float GetSellPrice(string itemId, float basePrice)
        {
            int b = Mathf.Max(0, Mathf.FloorToInt(basePrice));
            return QuoteSellTotal(itemId, 1, b);
        }
    }
}
