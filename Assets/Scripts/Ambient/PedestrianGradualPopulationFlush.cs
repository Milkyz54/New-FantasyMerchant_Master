using FantasyMerchant.Map;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Ambient
{
    /// <summary>§Ac4 — keeps walking pedestrians toward desired count (one step per tick).</summary>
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
            int target = s_desiredTarget;
            int current = PedestrianPopulationTransitionCoordinator.CountPopulation();
            if (current == target)
            {
                return;
            }

            Bounds patrol = CityIndoorSidewalkPathLayoutRules.GetShopLaneWorldBounds();
            Transform root = PedestrianSpawner.EnsurePopulationRoot(scene);

            if (current > target)
            {
                TryWalkAwayOne(root, patrol);
                return;
            }

            if (!PedestrianPopulationTransitionCoordinator.IsBusy)
            {
                PedestrianSpawner.SpawnWalkIn(scene, root, patrol, current, 0f);
            }
        }

        private static void TryWalkAwayOne(Transform root, Bounds patrol)
        {
            for (int i = root.childCount - 1; i >= 0; i--)
            {
                Transform pedestrian = root.GetChild(i);
                if (pedestrian.GetComponent<PedestrianWalkAwayTransition>() != null)
                {
                    continue;
                }

                PedestrianSpawner.BeginWalkAway(pedestrian, patrol, i, 0f);
                return;
            }
        }
    }
}
