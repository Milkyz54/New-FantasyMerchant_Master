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
        private ILedgerSystem ledger;
        private IInventorySystem inventory;

        public void Initialize(ILedgerSystem ledgerSystem, IInventorySystem inventorySystem)
        {
            ledger = ledgerSystem;
            inventory = inventorySystem;
            if (heroRoster == null)
            {
                heroRoster = FindAnyObjectByType<HeroRosterSystem>();
            }
        }

        public bool SellItem(string itemId, int amount, int unitPrice)
        {
            if (inventory == null || ledger == null || unitPrice < 0)
            {
                return false;
            }

            if (!inventory.RemoveItem(itemId, amount))
            {
                return false;
            }

            int volatilePrice = priceVolatility != null ? priceVolatility.Apply(itemId, unitPrice) : unitPrice;
            float envMultiplier = dailyCycle != null ? dailyCycle.GetMarketMultiplier() : 1f;
            float heroMultiplier = heroRoster != null ? heroRoster.GetActiveHeroMarketProfitMultiplier() : 1f;
            int finalUnitPrice = Mathf.Max(0, Mathf.RoundToInt(volatilePrice * envMultiplier * heroMultiplier));
            ledger.RecordIncome("MarketSell", amount * finalUnitPrice);
            return true;
        }
    }
}
