using FantasyMerchant.City;
using FantasyMerchant.Economy;
using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

namespace FantasyMerchant.UI
{
    public class EconomyDashboard : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI pnlText;
        [SerializeField] private TextMeshProUGUI statusHistoryText;
        [SerializeField] private TextMeshProUGUI loanStatusText;
        [SerializeField] private TextMeshProUGUI delinquencyStatusText;
        [SerializeField] private Button clearStatusButton;
        private Button closeButton;
        [SerializeField] private LedgerSystem ledger;
        [SerializeField] private DailyCycleSystem dailyCycle;
        [SerializeField] private CityFinanceSystem cityFinance;
        [SerializeField, Min(1)] private int maxHistoryLines = 3;

        private TextMeshProUGUI timeOfDayText;
        private TextMeshProUGUI trendHeaderText;
        private TextMeshProUGUI sparklineText;
        private TextMeshProUGUI balanceText;
        private TextMeshProUGUI incomeText;
        private TextMeshProUGUI expenseText;
        private TextMeshProUGUI consumptionText;
        private TextMeshProUGUI productionText;
        private TextMeshProUGUI happinessText;
        private TextMeshProUGUI taxesText;
        private TextMeshProUGUI maintenanceText;
        private TextMeshProUGUI tourismText;
        private TextMeshProUGUI cityBuffText;
        private TextMeshProUGUI alertsText;
        private GameObject panelRoot;
        private bool panelVisible;

        private int dayStartGold;
        private readonly List<string> statusHistory = new List<string>();

        public bool HasRuntimePanel => panelRoot != null && sparklineText != null;
        internal bool IsPanelOpen => panelRoot != null && panelRoot.activeInHierarchy;
        internal TextMeshProUGUI TimeOfDayText => timeOfDayText;
        internal TextMeshProUGUI BalanceText => balanceText;
        internal TextMeshProUGUI IncomeText => incomeText;
        internal TextMeshProUGUI ExpenseText => expenseText;
        internal TextMeshProUGUI PnlText => pnlText;
        internal TextMeshProUGUI TrendHeaderText => trendHeaderText;
        internal TextMeshProUGUI SparklineText => sparklineText;
        internal TextMeshProUGUI StatusHistoryText => statusHistoryText;
        internal TextMeshProUGUI ConsumptionText => consumptionText;
        internal TextMeshProUGUI ProductionText => productionText;
        internal TextMeshProUGUI HappinessText => happinessText;
        internal TextMeshProUGUI TaxesText => taxesText;
        internal TextMeshProUGUI MaintenanceText => maintenanceText;
        internal TextMeshProUGUI TourismText => tourismText;
        internal TextMeshProUGUI CityBuffText => cityBuffText;
        internal TextMeshProUGUI AlertsText => alertsText;

        private void OnEnable()
        {
            GamePhaseManager.OnPhaseChanged += HandlePhaseChanged;
            if (dailyCycle == null)
            {
                dailyCycle = DailyCycleSystem.Instance ??
                    Object.FindFirstObjectByType<DailyCycleSystem>(FindObjectsInactive.Include);
            }

            if (dailyCycle != null)
            {
                dailyCycle.OnDayAdvanced -= HandleDayAdvanced;
                dailyCycle.OnDayAdvanced += HandleDayAdvanced;
            }

            EconomyDashboardHistoryDayAdvanceBridge.Subscribe();
            // Reopening the dashboard must not reset the day already restored by the save.
            EconomyDashboardRuntimeUiBridge.EnsureRuntimeUi(this);
            WirePanelButtons();
            HandlePhaseChanged(GamePhaseManager.Current);
            BeginDaySnapshot();
            RefreshDashboardPanel();
        }

        private void OnDisable()
        {
            GamePhaseManager.OnPhaseChanged -= HandlePhaseChanged;
            if (dailyCycle != null)
            {
                dailyCycle.OnDayAdvanced -= HandleDayAdvanced;
            }

            if (ledger != null)
            {
                LedgerSystem.OnBalanceChanged -= HandleBalanceChanged;
            }
        }

        public void PrepareAndToggle()
        {
            EconomyDashboardRuntimeUiBridge.EnsureRuntimeUi(this);
            WirePanelButtons();
            RefreshDashboardPanel();
            ToggleDashboard();
        }

        public void ApplyRuntimeBindings(EconomyDashboardUiBindings bindings)
        {
            if (bindings == null)
            {
                return;
            }

            panelRoot = bindings.PanelRoot;
            timeOfDayText = bindings.TimeOfDayText;
            balanceText = bindings.BalanceText;
            incomeText = bindings.IncomeText;
            expenseText = bindings.ExpenseText;
            pnlText = bindings.PnlText ?? pnlText;
            trendHeaderText = bindings.TrendHeaderText;
            sparklineText = bindings.SparklineText;
            consumptionText = bindings.ConsumptionText;
            productionText = bindings.ProductionText;
            happinessText = bindings.HappinessText;
            taxesText = bindings.TaxesText;
            maintenanceText = bindings.MaintenanceText;
            tourismText = bindings.TourismText;
            loanStatusText = bindings.LoanStatusText ?? loanStatusText;
            delinquencyStatusText = bindings.DelinquencyStatusText ?? delinquencyStatusText;
            cityBuffText = bindings.CityBuffText;
            alertsText = bindings.AlertsText;
            statusHistoryText = bindings.StatusHistoryText ?? statusHistoryText;
            clearStatusButton = bindings.ClearStatusButton ?? clearStatusButton;
            closeButton = bindings.CloseButton;
            WirePanelButtons();
        }

        public void ToggleDashboard()
        {
            panelVisible = !panelVisible;
            if (panelRoot != null)
            {
                panelRoot.SetActive(panelVisible);
            }

            if (panelVisible)
            {
                RefreshDashboardPanel();
            }
        }

        private void WirePanelButtons()
        {
            if (clearStatusButton != null)
            {
                clearStatusButton.onClick.RemoveListener(ClearStatusHistory);
                clearStatusButton.onClick.AddListener(ClearStatusHistory);
            }

            if (closeButton != null)
            {
                closeButton.onClick.RemoveListener(CloseDashboard);
                closeButton.onClick.AddListener(CloseDashboard);
            }
        }

        private void CloseDashboard()
        {
            panelVisible = false;
            if (panelRoot != null)
            {
                panelRoot.SetActive(false);
            }
        }

        private void HandleBalanceChanged(int _)
        {
            RefreshDashboardPanel();
        }

        private void RefreshDashboardPanel()
        {
            if (ledger == null)
            {
                ledger = LedgerSystem.Instance ??
                    Object.FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include);
            }

            if (cityFinance == null)
            {
                cityFinance = Object.FindFirstObjectByType<CityFinanceSystem>(FindObjectsInactive.Include);
            }

            CityScoreManager scores = CityScoreManager.Instance;
            DayNightSystem dayNight = Object.FindFirstObjectByType<DayNightSystem>(FindObjectsInactive.Include);
            EconomyDashboardRuntimeUiBridge.RefreshPanel(this, ledger, cityFinance, scores, dayNight);
            EconomyDashboardHistoryRefreshBridge.ApplyToDashboard(this);
            RefreshFinanceStatus();
        }

        public void BeginDaySnapshot()
        {
            if (ledger != null)
            {
                dayStartGold = ledger.Gold;
            }
        }

        public void EndDaySnapshot()
        {
            if (ledger == null || pnlText == null)
            {
                return;
            }

            int pnl = ledger.Gold - dayStartGold;
            if (pnlText != null)
            {
                pnlText.text = $"Daily P&L: {pnl}";
            }

            EconomyDashboardHistoryRefreshBridge.ApplyToDashboard(this);
        }

        private void HandleDayAdvanced(int _)
        {
            EndDaySnapshot();
            RefreshFinanceStatus();
            BeginDaySnapshot();
            RefreshDashboardPanel();
        }

        public void ClearStatusHistory()
        {
            statusHistory.Clear();
            EconomyDashboardHistoryRules.Clear();
            EconomyDashboardHistoryRefreshBridge.ApplyToDashboard(this);
        }

        private void HandlePhaseChanged(GamePhase phase)
        {
            bool allowed = EconomyDashboardPhaseGateRules.IsDashboardAllowed(phase);
            if (!allowed)
            {
                panelVisible = false;
                if (panelRoot != null)
                {
                    panelRoot.SetActive(false);
                }
            }

            if (allowed && ledger != null)
            {
                LedgerSystem.OnBalanceChanged -= HandleBalanceChanged;
                LedgerSystem.OnBalanceChanged += HandleBalanceChanged;
            }

            RefreshFinanceStatus();
            RefreshDashboardPanel();
        }

        private void RefreshFinanceStatus()
        {
            if (cityFinance == null)
            {
                return;
            }

            if (loanStatusText != null)
            {
                // V9 R6 A1: debt · G/day · coverage · overdue (+ consequences) from read-only CityFinanceSystem APIs.
                loanStatusText.text = cityFinance.HasActiveLoan
                    ? LoanInfoDisplayRules.FormatActive(
                        cityFinance.OutstandingLoanDebt,
                        cityFinance.ActiveLoanDailyInstallment,
                        cityFinance.DelinquentDays,
                        ledger != null ? ledger.GetBalance() : 0)
                    : "Loan: none";
            }

            if (delinquencyStatusText != null)
            {
                delinquencyStatusText.text = $"Delinquency: {cityFinance.DelinquentDays} day(s)";
            }
        }
    }
}
