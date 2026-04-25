using FantasyMerchant.Economy;
using UnityEngine;

namespace FantasyMerchant.City
{
    public class PassiveIncomeSystem : MonoBehaviour
    {
        [SerializeField] private int incomePerTick = 10;
        [SerializeField] private int incomeTier = 1;
        private ILedgerSystem ledger;

        public void Initialize(ILedgerSystem ledgerSystem)
        {
            ledger = ledgerSystem;
        }

        public void SetTier(int tier)
        {
            incomeTier = Mathf.Max(1, tier);
        }

        public void TickIncome()
        {
            if (ledger != null)
            {
                ledger.RecordIncome("PassiveIncome", incomePerTick * incomeTier);
            }
        }
    }
}
