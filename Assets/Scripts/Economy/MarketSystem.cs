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

        public bool SellItem(string itemId, int amount, int unitPrice)
        {
            if (inventory == null || ledger == null || string.IsNullOrWhiteSpace(itemId) || amount <= 0 || unitPrice < 0)
            {
                return false;
            }

            if (!inventory.RemoveItem(itemId, amount))
            {
                return false;
            }

            int finalUnitPrice = Mathf.Max(0, Mathf.RoundToInt(GetSellPrice(itemId, unitPrice)));

            long totalValue = (long)amount * finalUnitPrice;
            if (totalValue > int.MaxValue)
            {
                return false;
            }

            ledger.RecordIncome("MarketSell", (int)totalValue);
            return true;
        }

        public void SetVolatilityEnabled(bool enabled)
        {
            volatilityEnabled = enabled;
        }

        public float GetSellPrice(string itemId, float basePrice)
        {
            float b = Mathf.Max(0f, basePrice);
            if (GamePhaseManager.Current < GamePhase.Phase3 || !volatilityEnabled || priceVolatility == null)
            {
                return b;
            }

            float volatilePrice = b * priceVolatility.GetMultiplier(itemId);
            if (softIntroVolatilityEnabled)
            {
                float min = b * (1f - softIntroVolatilityPercent);
                float max = b * (1f + softIntroVolatilityPercent);
                volatilePrice = Mathf.Clamp(volatilePrice, min, max);
            }

            float heroMultiplier = heroRoster != null ? heroRoster.GetActiveHeroMarketProfitMultiplier() : 1f;
            return Mathf.Max(0f, volatilePrice * heroMultiplier);
        }
    }
}
