using FantasyMerchant.Map;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Ambient
{
    /// <summary>§Ac4 — gradual walk-in / walk-away instead of instant population sync.</summary>
    public static class PedestrianPopulationTransitionCoordinator
    {
        private static int s_activeTransitions;

        public static bool IsBusy => s_activeTransitions > 0;

        public static int CountPopulation()
        {
            GameObject root = GameObject.Find(PedestrianPopulationRules.PedestriansRootName);
            return root != null ? root.transform.childCount : 0;
        }

        public static void NotifyTransitionStarted()
        {
            s_activeTransitions++;
        }

        public static void NotifyTransitionEnded()
        {
            s_activeTransitions = Mathf.Max(0, s_activeTransitions - 1);
        }

        public static void ApplyTargetCount(Scene scene, int targetCount)
        {
            if (IsBusy || !scene.IsValid()
                || !string.Equals(scene.name, CityNavContext.CityIndoorSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (GameObject.Find(CityIndoorCommercialZoneLayoutRules.ShopLaneName) == null)
            {
                return;
            }

            targetCount = Mathf.Clamp(targetCount, 0, CityIndoorSidewalkPathLayoutRules.Capacity);
            Bounds patrol = CityIndoorSidewalkPathLayoutRules.GetShopLaneWorldBounds();
            Transform root = PedestrianSpawner.EnsurePopulationRoot(scene);
            int current = root.childCount;

            if (current > targetCount)
            {
                int excess = current - targetCount;
                int scheduled = 0;
                for (int i = root.childCount - 1; i >= 0 && scheduled < excess; i--)
                {
                    Transform pedestrian = root.GetChild(i);
                    if (pedestrian.GetComponent<PedestrianWalkAwayTransition>() != null)
                    {
                        continue;
                    }

                    float delay = scheduled * PedestrianTransitionLayoutRules.StaggerSeconds;
                    PedestrianSpawner.BeginWalkAway(pedestrian, patrol, scheduled, delay);
                    scheduled++;
                }

                return;
            }

            if (current < targetCount)
            {
                int add = targetCount - current;
                for (int i = 0; i < add; i++)
                {
                    int index = current + i;
                    float delay = i * PedestrianTransitionLayoutRules.StaggerSeconds;
                    PedestrianSpawner.SpawnWalkIn(scene, root, patrol, index, delay);
                }
            }
        }
    }
}
