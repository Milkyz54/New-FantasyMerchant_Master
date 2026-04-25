using UnityEngine;

namespace FantasyMerchant.Economy
{
    public class MarketSystem : MonoBehaviour
    {
        [SerializeField] private PriceVolatilitySystem priceVolatility;
        private ILedgerSystem ledger;
        private IInventorySystem inventory;

        public void Initialize(ILedgerSystem ledgerSystem, IInventorySystem inventorySystem)
        {
            ledger = ledgerSystem;
            inventory = inventorySystem;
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
            ledger.RecordIncome("MarketSell", amount * volatilePrice);
            return true;
        }
    }
}
