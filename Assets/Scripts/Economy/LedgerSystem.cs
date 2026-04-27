using UnityEngine;

namespace FantasyMerchant.Economy
{
    public class LedgerSystem : MonoBehaviour, ILedgerSystem
    {
        [SerializeField] private int startingGold = 0;
        public int Gold { get; private set; }
        public bool IsBalanceNegativeOrBlocked { get; private set; }

        public void Initialize()
        {
            Gold = startingGold;
            IsBalanceNegativeOrBlocked = Gold <= 0;
        }

        public void RecordIncome(string source, int amount)
        {
            if (amount < 0)
            {
                return;
            }

            long next = (long)Gold + amount;
            Gold = next > int.MaxValue ? int.MaxValue : (int)next;
            IsBalanceNegativeOrBlocked = Gold <= 0;
        }

        public bool TryRecordExpense(string source, int amount)
        {
            if (amount < 0 || Gold < amount)
            {
                IsBalanceNegativeOrBlocked = true;
                return false;
            }

            long next = (long)Gold - amount;
            Gold = next < 0 ? 0 : (int)next;
            IsBalanceNegativeOrBlocked = Gold <= 0;
            return true;
        }

        public bool RecordExpense(string source, int amount)
        {
            return TryRecordExpense(source, amount);
        }

        public int GetBalance()
        {
            return Gold;
        }
    }
}
