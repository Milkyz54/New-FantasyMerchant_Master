using FantasyMerchant.Core;
using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>§P5-D — apply family tourism bonus before <see cref="SleepSequence"/> captures ledger summary.</summary>
    [DisallowMultipleComponent]
    public sealed class Am009FamilyVisitorSleepPreSummaryBridge : MonoBehaviour
    {
        private const string HostObjectName = "__Am009FamilyVisitorSleepPreSummaryBridge";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (GameObject.Find(HostObjectName) != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            DontDestroyOnLoad(host);
            host.AddComponent<Am009FamilyVisitorSleepPreSummaryBridge>();
        }

        private void OnEnable()
        {
            SleepSequence.OnSleepFadeToBlackComplete += HandleSleepFadeComplete;
        }

        private void OnDisable()
        {
            SleepSequence.OnSleepFadeToBlackComplete -= HandleSleepFadeComplete;
        }

        private static void HandleSleepFadeComplete()
        {
            // The settlement pays it, on every way a day can end. Asking again here, after midnight, would
            // ask about the new day and clear the line the summary is about to show.
            if (DailySettlementCoordinator.IsActive)
            {
                return;
            }

            Am009FamilyVisitorDailyBridge.TryApplyForConcludingDay(
                Am009FamilyVisitorDailyBridge.ResolveConcludingDayIndex());
        }
    }
}
