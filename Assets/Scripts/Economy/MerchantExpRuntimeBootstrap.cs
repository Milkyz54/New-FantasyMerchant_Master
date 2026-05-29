using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.Economy
{
    /// <summary>Subscribes MP4 earn hooks (sleep day advance).</summary>
    public sealed class MerchantExpRuntimeBootstrap : MonoBehaviour
    {
        private const string HostName = "__MerchantExpRuntimeHost";

        private DailyCycleSystem boundCycle;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (FindFirstObjectByType<MerchantExpRuntimeBootstrap>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(HostName);
            DontDestroyOnLoad(host);
            host.AddComponent<MerchantExpRuntimeBootstrap>();
        }

        private void OnEnable()
        {
            TryBindCycle();
        }

        private void OnDisable()
        {
            UnbindCycle();
        }

        private void Update()
        {
            if (boundCycle == null)
            {
                TryBindCycle();
            }
        }

        private void TryBindCycle()
        {
            if (boundCycle != null)
            {
                return;
            }

            DailyCycleSystem cycle = DailyCycleSystem.Instance ??
                FindFirstObjectByType<DailyCycleSystem>(FindObjectsInactive.Include);
            if (cycle == null)
            {
                return;
            }

            boundCycle = cycle;
            boundCycle.OnDayAdvanced += HandleDayAdvanced;
        }

        private void UnbindCycle()
        {
            if (boundCycle == null)
            {
                return;
            }

            boundCycle.OnDayAdvanced -= HandleDayAdvanced;
            boundCycle = null;
        }

        private static void HandleDayAdvanced(int dayIndex)
        {
            MerchantExpSleepBridge.OnDayAdvanced(dayIndex);
        }
    }
}
