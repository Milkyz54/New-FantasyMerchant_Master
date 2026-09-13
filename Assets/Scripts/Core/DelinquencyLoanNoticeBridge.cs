using System.Collections;
using FantasyMerchant.City;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Map;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Core
{
    /// <summary>After day advance + finance tick, shows visible delinquency alert and syncs DelinquencySystem.</summary>
    public sealed class DelinquencyLoanNoticeBridge : MonoBehaviour
    {
        private static DelinquencyLoanNoticeBridge s_host;
        private DailyCycleSystem boundCycle;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (s_host != null)
            {
                return;
            }

            GameObject go = new GameObject(nameof(DelinquencyLoanNoticeBridge));
            DontDestroyOnLoad(go);
            s_host = go.AddComponent<DelinquencyLoanNoticeBridge>();
            s_host.TryBindDailyCycle();
        }

        private void Start()
        {
            TryBindDailyCycle();
        }

        private void Update()
        {
            TryBindDailyCycle();
        }

        private void TryBindDailyCycle()
        {
            DailyCycleSystem cycle = DailyCycleSystem.Instance ??
                Object.FindFirstObjectByType<DailyCycleSystem>(FindObjectsInactive.Include);
            if (cycle == boundCycle)
            {
                return;
            }

            if (boundCycle != null)
            {
                boundCycle.OnDayAdvanced -= HandleDayAdvanced;
            }

            boundCycle = cycle;
            if (boundCycle != null)
            {
                boundCycle.OnDayAdvanced += HandleDayAdvanced;
            }
        }

        private void OnDestroy()
        {
            if (boundCycle != null)
            {
                boundCycle.OnDayAdvanced -= HandleDayAdvanced;
            }
        }

        private void HandleDayAdvanced(int dayIndex)
        {
            Debug.Log($"[DelinquencyLoan] OnDayAdvanced dayIndex={dayIndex}");
            if (s_host != null)
            {
                s_host.StartCoroutine(NotifyAfterFinanceTick());
            }
        }

        private static IEnumerator NotifyAfterFinanceTick()
        {
            yield return new WaitForEndOfFrame();

            CityFinanceSystem finance = LoanSharkFinanceResolveBridge.ResolveFinance();
            if (finance == null)
            {
                Debug.LogWarning("[DelinquencyLoan] CityFinanceSystem not found after day advance.");
                yield break;
            }

            LoanSharkFinanceEnsureBridge.EnsureInitialized(finance);

            DailyCycleSystem cycle = DailyCycleSystem.Instance ??
                Object.FindFirstObjectByType<DailyCycleSystem>(FindObjectsInactive.Include);
            int dayIndex = cycle != null ? cycle.TotalDaysElapsed : -1;
            LoanDelinquencyStreakBridge.RefreshAfterFinanceDayTick(finance, dayIndex);

            DelinquencySystem delinquency = Object.FindFirstObjectByType<DelinquencySystem>(FindObjectsInactive.Include);
            bool hasLoan = LoanDelinquencyActionRules.HasActiveLoan(finance);
            int displayOverdueDays = LoanDelinquencyActionRules.GetDisplayOverdueDays(finance);
            delinquency?.SyncFromFinance(hasLoan, displayOverdueDays);

            if (!LoanDelinquencyActionRules.ShouldShowWarning(finance))
            {
                yield break;
            }

            bool runApeSabotage = LoanDelinquencyActionRules.ShouldRunApeSabotage(finance);
            DelinquencyLoanAlertPanel.ShowLoanDelinquencyAlert(
                displayOverdueDays,
                finance.OutstandingLoanDebt,
                runApeSabotage);
        }
    }
}
