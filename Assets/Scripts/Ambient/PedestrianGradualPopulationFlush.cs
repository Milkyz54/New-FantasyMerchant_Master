using FantasyMerchant.Map;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Ambient
{
    /// <summary>§Ac4 — keeps walking pedestrians toward desired count (one staggered group at a time).</summary>
    public static class PedestrianGradualPopulationFlush
    {
        private const float FlushIntervalSeconds = 0.4f;

        private static int s_desiredTarget = -1;
        private static float s_nextFlushAt;

        public static void SetDesiredTarget(int targetCount)
        {
            s_desiredTarget = targetCount;
        }

        public static void Tick(Scene scene)
        {
            if (!scene.IsValid()
                || !string.Equals(scene.name, CityNavContext.CityIndoorSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (GameObject.Find(CityIndoorCommercialZoneLayoutRules.ShopLaneName) == null)
            {
                return;
            }

            if (Time.unscaledTime < s_nextFlushAt)
            {
                return;
            }

            s_nextFlushAt = Time.unscaledTime + FlushIntervalSeconds;

            s_desiredTarget = PedestrianDayNightRespawnRules.GetTargetPopulationCount();
            int target = Mathf.Clamp(s_desiredTarget, 0, CityIndoorSidewalkPathLayoutRules.Capacity);
            int current = PedestrianPopulationTransitionCoordinator.CountPopulation();
            if (current == target || PedestrianPopulationTransitionCoordinator.IsBusy)
            {
                return;
            }

            PedestrianPopulationTransitionCoordinator.ApplyTargetCount(scene, target);
        }
    }
}
