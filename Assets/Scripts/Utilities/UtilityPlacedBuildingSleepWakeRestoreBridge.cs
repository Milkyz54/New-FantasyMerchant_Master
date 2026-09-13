using FantasyMerchant.Core;
using UnityEngine;

namespace FantasyMerchant.Utilities
{
    /// <summary>Re-applies utility markers when the player wakes after Sleep.</summary>
    public sealed class UtilityPlacedBuildingSleepWakeRestoreBridge : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (Object.FindFirstObjectByType<UtilityPlacedBuildingSleepWakeRestoreBridge>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(UtilityPlacedBuildingSleepWakeRestoreBridge));
            Object.DontDestroyOnLoad(host);
            host.AddComponent<UtilityPlacedBuildingSleepWakeRestoreBridge>();
        }

        private void OnEnable()
        {
            SleepSequence.OnWakeFadeToClearComplete += HandleWakeFadeComplete;
        }

        private void OnDisable()
        {
            SleepSequence.OnWakeFadeToClearComplete -= HandleWakeFadeComplete;
        }

        private static void HandleWakeFadeComplete()
        {
            UtilityPlacedBuildingSleepRestoreBridge.TryReapplyActiveCityIndoorAfterSleep();
        }
    }
}
