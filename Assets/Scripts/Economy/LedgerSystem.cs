using System;
using UnityEngine;

namespace FantasyMerchant.Economy
{
    public class LedgerSystem : MonoBehaviour, ILedgerSystem
    {
        public static event Action<int> OnBalanceChanged;
        public struct TodaySummary
        {
            public int GoldEarned;
            public int GoldSpent;
            public int ItemsCollected;
            public int EnemiesDefeated;
        }

        public static LedgerSystem Instance { get; private set; }

        [SerializeField] private int startingGold = 0;
        public int Gold { get; private set; }
        public bool IsBalanceNegativeOrBlocked { get; private set; }
        private TodaySummary todaySummary;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        /// <summary>Override serialized starting gold before <see cref="Initialize"/> (e.g. bootstrap test hook).</summary>
        public void SetStartingGold(int amount)
        {
            startingGold = Mathf.Max(0, amount);
        }

        public void Initialize()
        {
            Gold = startingGold;
            IsBalanceNegativeOrBlocked = Gold <= 0;
            todaySummary = default;
            OnBalanceChanged?.Invoke(Gold);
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
            todaySummary.GoldEarned += amount;
            ActivePlayDayTracker.NotifyIncome(source, amount);
            OnBalanceChanged?.Invoke(Gold);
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
            todaySummary.GoldSpent += amount;
            LedgerOperatingIncomeTracker.NotifyExpense(source, amount);
            UI.TrophyBook.Purchase(source, amount, Gold);
            OnBalanceChanged?.Invoke(Gold);
            return true;
        }

        // Save only the proposed balance. Publish the transaction once, after persistence.
        internal bool TrySaveTrade(int delta, Func<bool> save)
        {
            long proposed=(long)Gold+delta;
            if(save==null || delta==0 || proposed<0 || proposed>1_000_000_000L) return false;
            int original=Gold;
            Gold=(int)proposed;
            try { if(!save()) return false; }
            finally { Gold=original; }
            if(delta<0) return TryRecordExpense("LanternFair",-delta);
            RecordIncome("LanternFair",delta);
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

        public TodaySummary GetTodaySummary()
        {
            return todaySummary;
        }

        public void ResetTodaySummary()
        {
            todaySummary = default;
        }

        public void RecordTodayItemCollected(int amount)
        {
            if (amount > 0)
            {
                todaySummary.ItemsCollected += amount;
                UI.TrophyBook.Harvest(amount);
            }
        }

        public void RecordTodayEnemyDefeated(int amount)
        {
            if (amount > 0)
            {
                todaySummary.EnemiesDefeated += amount;
            }
        }
    }
}
