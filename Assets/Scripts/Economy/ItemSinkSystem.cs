using UnityEngine;

namespace FantasyMerchant.Economy
{
    public class ItemSinkSystem : MonoBehaviour
    {
        private ILedgerSystem ledger;
        private IInventorySystem inventory;

        public void Initialize(ILedgerSystem ledgerSystem, IInventorySystem inventorySystem)
        {
            ledger = ledgerSystem;
            inventory = inventorySystem;
        }

        public bool ConsumeForSink(string itemId, int quantity, int sinkValue, string sinkSource)
        {
            if (inventory == null || ledger == null)
            {
                return false;
            }

            if (!inventory.RemoveItem(itemId, quantity))
            {
                return false;
            }

            if (sinkValue > 0)
            {
                ledger.RecordIncome(sinkSource, sinkValue);
            }

            return true;
        }

        public void RecordSink(string sinkSource, int sinkValue)
        {
            if (ledger == null || sinkValue <= 0)
            {
                return;
            }

            ledger.RecordIncome(sinkSource, sinkValue);
        }
    }
}
