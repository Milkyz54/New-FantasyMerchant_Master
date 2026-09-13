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
            Am009FamilyVisitorDailyBridge.TryApplyForConcludingDay(
                Am009FamilyVisitorDailyBridge.ResolveConcludingDayIndex());
        }
    }
}
