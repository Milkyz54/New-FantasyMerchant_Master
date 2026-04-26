using UnityEngine;

namespace FantasyMerchant.Economy
{
    public class LedgerSystem : MonoBehaviour, ILedgerSystem
    {
        [SerializeField] private int startingGold = 0;
        public int Gold { get; private set; }

        public void Initialize()
        {
            Gold = startingGold;
        }

        public void RecordIncome(string source, int amount)
        {
            if (amount < 0)
            {
                return;
            }

            long next = (long)Gold + amount;
            Gold = next > int.MaxValue ? int.MaxValue : (int)next;
        }

        public bool TryRecordExpense(string source, int amount)
        {
            if (amount < 0 || Gold < amount)
            {
                return false;
            }

            long next = (long)Gold - amount;
            Gold = next < 0 ? 0 : (int)next;
            return true;
        }
    }
}
