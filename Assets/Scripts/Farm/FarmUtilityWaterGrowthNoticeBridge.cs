using FantasyMerchant.Environment;
using FantasyMerchant.UI;
using FantasyMerchant.Utilities;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>§U4-R2 — global status after sleep when UT003 water yield scale applies.</summary>
    public sealed class FarmUtilityWaterGrowthNoticeBridge : MonoBehaviour
    {
        private DailyCycleSystem boundCycle;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (Object.FindFirstObjectByType<FarmUtilityWaterGrowthNoticeBridge>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(FarmUtilityWaterGrowthNoticeBridge));
            Object.DontDestroyOnLoad(host);
            host.AddComponent<FarmUtilityWaterGrowthNoticeBridge>();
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
            if (!FarmUtilityWaterGrowthRules.ShouldApplyWaterYieldScale())
            {
                return;
            }

            float scale = UtilityUbServicesAccessBridge.GetFarmYieldMultiplier();
            string message = $"Farm water (UT003): growth ×{scale:0.##} this day";
            UIManager.Instance?.ShowGlobalStatus(message);
            Debug.Log($"[FarmWater] dayIndex={dayIndex} {message}");
        }
    }
}
