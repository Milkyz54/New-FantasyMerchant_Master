using FantasyMerchant.City;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.Core
{
    public class DelinquencySystem : MonoBehaviour
    {
        [SerializeField, Min(1)] private int blockActionsThresholdDays = 3;
        // Plan V9 §21.5: severe is day 4, the day the Ape comes; day 3 only blocks new dealings.
        [SerializeField, Min(1)] private int severeSabotageThresholdDays = 4;
        [SerializeField] private CityBuildingSystem cityBuildingSystem;
        [SerializeField] private DailyCycleSystem dailyCycleSystem;
        [SerializeField] private bool paymentMadeToday;

        public int CurrentDelinquentDays { get; private set; }
        public bool IsActionBlocked => CurrentDelinquentDays >= blockActionsThresholdDays;
        public bool IsSevere => CurrentDelinquentDays >= severeSabotageThresholdDays;
        public int OverdueDays { get; private set; }
        public bool HasActiveLoan { get; private set; }
        public bool SabotageBlocked => !HasActiveLoan;

        public void Initialize(CityBuildingSystem city)
        {
            cityBuildingSystem = city;
        }

        public void SetDailyCycleSystem(DailyCycleSystem dailyCycle)
        {
            if (dailyCycleSystem == dailyCycle)
            {
                BindDayAdvanced();
                return;
            }

            if (dailyCycleSystem != null)
            {
                dailyCycleSystem.OnDayAdvanced -= HandleDayAdvanced;
            }

            dailyCycleSystem = dailyCycle;
            BindDayAdvanced();
        }

        private void OnEnable()
        {
            ResolveDailyCycleSystem();
            BindDayAdvanced();
        }

        private void Start()
        {
            ResolveDailyCycleSystem();
            BindDayAdvanced();
        }

        private void OnDisable()
        {
            if (dailyCycleSystem != null)
            {
                dailyCycleSystem.OnDayAdvanced -= HandleDayAdvanced;
            }
        }

        public string Evaluate(int delinquentDays)
        {
            ResolveActiveLoanFromFinance();
            CurrentDelinquentDays = Mathf.Max(0, delinquentDays);
            OverdueDays = CurrentDelinquentDays;

            if (SabotageBlocked)
            {
                return string.Empty;
            }

            // Data + world sabotage run once per day in LoanSharkApeCommercialPadSabotageBridge (after finance tick).
            return string.Empty;
        }

        public void SyncFromFinance(bool hasActiveLoan, int delinquentDays)
        {
            HasActiveLoan = hasActiveLoan;
            int days = Mathf.Max(0, delinquentDays);
            OverdueDays = days;
            CurrentDelinquentDays = days;
        }

        public void RegisterLoan()
        {
            HasActiveLoan = true;
            OverdueDays = 0;
            paymentMadeToday = false;
        }

        public void RegisterLoan(string planId, int principal)
        {
            RegisterLoan();
        }

        public void RecordPayment()
        {
            HasActiveLoan = false;
            OverdueDays = 0;
            paymentMadeToday = true;
        }

        public void TickOverdue()
        {
            if (!HasActiveLoan)
            {
                return;
            }

            OverdueDays++;
        }

        private void HandleDayAdvanced(int _)
        {
            paymentMadeToday = false;
        }

        private void ResolveDailyCycleSystem()
        {
            if (dailyCycleSystem != null)
            {
                return;
            }

            DailyCycleSystem[] systems = FindObjectsByType<DailyCycleSystem>(FindObjectsSortMode.None);
            if (systems.Length > 0)
            {
                dailyCycleSystem = systems[0];
            }
        }

        private void BindDayAdvanced()
        {
            if (dailyCycleSystem == null)
            {
                Debug.LogWarning("[Delinquency] dailyCycleSystem is null. Cannot subscribe to OnDayAdvanced.");
                return;
            }

            dailyCycleSystem.OnDayAdvanced -= HandleDayAdvanced;
            dailyCycleSystem.OnDayAdvanced += HandleDayAdvanced;
        }

        private void ResolveActiveLoanFromFinance()
        {
            CityFinanceSystem finance = Object.FindFirstObjectByType<CityFinanceSystem>(FindObjectsInactive.Include);
            if (finance != null && finance.HasActiveLoan)
            {
                HasActiveLoan = true;
            }
        }
    }
}
