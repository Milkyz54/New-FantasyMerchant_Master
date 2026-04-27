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
        [SerializeField] private LedgerSystem ledger;
        [SerializeField] private DailyCycleSystem dailyCycle;
        [SerializeField] private CityFinanceSystem cityFinance;
        [SerializeField, Min(1)] private int maxHistoryLines = 3;

        private int dayStartGold;
        private readonly List<string> statusHistory = new List<string>();

        private void OnEnable()
        {
            GamePhaseManager.OnPhaseChanged += HandlePhaseChanged;
            if (dailyCycle != null)
            {
                dailyCycle.OnDayAdvanced -= HandleDayAdvanced;
                dailyCycle.OnDayAdvanced += HandleDayAdvanced;
            }

            if (clearStatusButton != null)
            {
                clearStatusButton.onClick.RemoveListener(ClearStatusHistory);
                clearStatusButton.onClick.AddListener(ClearStatusHistory);
            }

            HandlePhaseChanged(GamePhaseManager.Current);
            BeginDaySnapshot();
        }

        private void OnDisable()
        {
            GamePhaseManager.OnPhaseChanged -= HandlePhaseChanged;
            if (dailyCycle != null)
            {
                dailyCycle.OnDayAdvanced -= HandleDayAdvanced;
            }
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
            pnlText.text = $"Daily P&L: {pnl}";
            PushHistory(pnlText.text);
        }

        private void HandleDayAdvanced(int _)
        {
            EndDaySnapshot();
            RefreshFinanceStatus();
            BeginDaySnapshot();
        }

        private void PushHistory(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                return;
            }

            statusHistory.Add(message.Trim());
            int maxLines = Mathf.Max(1, maxHistoryLines);
            if (statusHistory.Count > maxLines)
            {
                statusHistory.RemoveRange(0, statusHistory.Count - maxLines);
            }

            if (statusHistoryText != null)
            {
                statusHistoryText.text = string.Join("\n", statusHistory);
            }
        }

        public void ClearStatusHistory()
        {
            statusHistory.Clear();
            if (statusHistoryText != null)
            {
                statusHistoryText.text = string.Empty;
            }
        }

        private void HandlePhaseChanged(GamePhase phase)
        {
            gameObject.SetActive(phase >= GamePhase.Phase3);
            RefreshFinanceStatus();
        }

        private void RefreshFinanceStatus()
        {
            if (cityFinance == null)
            {
                return;
            }

            if (loanStatusText != null)
            {
                loanStatusText.text = cityFinance.HasActiveLoan
                    ? $"Loan: active, debt {cityFinance.OutstandingLoanDebt}, daily {cityFinance.ActiveLoanDailyInstallment}"
                    : "Loan: none";
            }

            if (delinquencyStatusText != null)
            {
                delinquencyStatusText.text = $"Delinquency: {cityFinance.DelinquentDays} day(s)";
            }
        }
    }
}
