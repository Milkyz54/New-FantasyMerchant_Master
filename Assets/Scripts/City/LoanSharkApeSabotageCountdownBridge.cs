using System.Collections;
using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>10s countdown on the delinquency alert, then triggers commercial-pad Ape sabotage walk-in.</summary>
    public static class LoanSharkApeSabotageCountdownBridge
    {
        public const float DefaultCountdownSeconds = 10f;
        private static Coroutine s_pendingRoutine;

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
            float remaining = Mathf.Max(1f, countdownSeconds);
            while (remaining > 0f)
            {
                int displaySeconds = Mathf.CeilToInt(remaining);
                DelinquencyLoanAlertPanel.SetApeArrivalCountdown(displaySeconds);
                Debug.Log($"[LoanSharkApe] Ape arriving in {displaySeconds}s…");
                yield return null;
                remaining -= Time.deltaTime;
            }

            s_pendingRoutine = null;
            DelinquencyLoanAlertPanel.ClearApeArrivalCountdown();
            LoanSharkApeCommercialPadSabotageBridge.RunDataAndWalkIn();
            DelinquencyLoanAlertPanel.HidePanel();
        }
    }
}
