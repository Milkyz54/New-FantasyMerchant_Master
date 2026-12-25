using System.Collections;
using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>Ten seconds on the board at the top of the screen, then the walk-in on the commercial pad.</summary>
    public static class LoanSharkApeSabotageCountdownBridge
    {
        public const float DefaultCountdownSeconds = 10f;
        private static Coroutine s_pendingRoutine;

        /// <summary>How far off he is; the board on the screen lets him walk by it.</summary>
        public static float SecondsLeft { get; private set; }

        public static void ScheduleAfterAlert(float countdownSeconds = DefaultCountdownSeconds)
        {
            LoanSharkApeCommercialPadSabotageBridge.EnsureHostStatic();
            if (LoanSharkApeCommercialPadSabotageBridge.Host == null)
            {
                return;
            }

            CancelPending();
            LoanSharkApeVisit.Expect();
            s_pendingRoutine = LoanSharkApeCommercialPadSabotageBridge.Host.StartCoroutine(
                CountdownThenSabotageRoutine(countdownSeconds));
        }

        public static void CancelPending()
        {
            if (s_pendingRoutine != null
                && LoanSharkApeCommercialPadSabotageBridge.Host != null)
            {
                LoanSharkApeCommercialPadSabotageBridge.Host.StopCoroutine(s_pendingRoutine);
            }

            s_pendingRoutine = null;
            LoanSharkApeVisit.Over();
            DelinquencyLoanAlertPanel.ClearApeArrivalCountdown();
        }

        private static IEnumerator CountdownThenSabotageRoutine(float countdownSeconds)
        {
            SecondsLeft = Mathf.Max(1f, countdownSeconds);
            int told = -1;
            while (SecondsLeft > 0f)
            {
                int displaySeconds = Mathf.CeilToInt(SecondsLeft);
                if (displaySeconds != told)
                {
                    told = displaySeconds;
                    DelinquencyLoanAlertPanel.SetApeArrivalCountdown(displaySeconds);
                }

                yield return null;
                SecondsLeft -= Time.deltaTime;
            }

            s_pendingRoutine = null;
            DelinquencyLoanAlertPanel.ClearApeArrivalCountdown();
            LoanSharkApeCommercialPadSabotageBridge.RunDataAndWalkIn();
        }
    }
}
