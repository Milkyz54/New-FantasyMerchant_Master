using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>Shows farm day/night growth scale after sleep day-advance (manual A2 verification).</summary>
    public sealed class FarmDayNightGrowthNoticeBridge : MonoBehaviour
    {
        private DailyCycleSystem boundCycle;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (Object.FindFirstObjectByType<FarmDayNightGrowthNoticeBridge>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(FarmDayNightGrowthNoticeBridge));
            Object.DontDestroyOnLoad(host);
            host.AddComponent<FarmDayNightGrowthNoticeBridge>();
        }

        private void Update()
        {
            DailyCycleSystem cycle = DailyCycleSystem.Instance ??
                Object.FindFirstObjectByType<DailyCycleSystem>(FindObjectsInactive.Include);
            if (cycle == boundCycle)
            {
                return;
            }

            Unbind();
            boundCycle = cycle;
            if (boundCycle != null)
            {
                boundCycle.OnDayAdvanced += HandleDayAdvanced;
            }
        }

        private void OnDestroy()
        {
            Unbind();
        }

        private void Unbind()
        {
            if (boundCycle != null)
            {
                boundCycle.OnDayAdvanced -= HandleDayAdvanced;
                boundCycle = null;
            }
        }

        private static void HandleDayAdvanced(int dayIndex)
        {
            float scale = FarmDayNightGrowthAuthority.GetFarmingScale();
            string period = scale < 0.99f ? "night" : "day";
            string message = $"Farm growth ({period}): ×{scale:0.##}";
            UIManager.Instance?.ShowGlobalStatus(message);
            Debug.Log($"[FarmDayNight] dayIndex={dayIndex} {message}");
        }
    }
}
