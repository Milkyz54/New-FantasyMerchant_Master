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
            yield return null;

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

            if (s_letterWaits)
            {
                yield break;
            }

            // The day turns behind the summary, on a black screen. The letter is for whoever stands in the new morning.
            s_letterWaits = true;
            while (!HeroIsUpAndFree())
            {
                yield return null;
            }

            s_letterWaits = false;
            LoanApeSabotageExecutor.ComeWithTheMorning();                                 // a day that turned without anybody going to bed
            finance = LoanSharkFinanceResolveBridge.ResolveFinance();
            if (!LoanDelinquencyActionRules.ShouldShowWarning(finance))
            {
                yield break;
            }

            DelinquencyLoanAlertPanel.ShowLoanDelinquencyAlert(
                LoanDelinquencyActionRules.GetDisplayOverdueDays(finance),
                finance.OutstandingLoanDebt,
                LoanDelinquencyActionRules.ShouldRunApeSabotage(finance));
        }

        private static bool s_letterWaits;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ForgetTheLetter() => s_letterWaits = false;

        private static bool HeroIsUpAndFree()
        {
            if (SleepSequence.IsRunning || DailySummaryPanelVisibilityBridge.IsOpen || OnboardingWelcomeUiBlockRules.ShouldBlockWorldHotkeys)
            {
                return false;
            }

            // The clock turns the day at midnight, seconds before the hero is sent to bed. The letter belongs to 06:00.
            GameClock clock = Object.FindFirstObjectByType<GameClock>(FindObjectsInactive.Include);
            if (clock != null && clock.Hour < GameClockSleepBridge.WakeHour)
            {
                return false;
            }

            SleepPanel bed = Object.FindFirstObjectByType<SleepPanel>();
            return bed == null || !bed.IsEndingTheDay;
        }
    }
}
