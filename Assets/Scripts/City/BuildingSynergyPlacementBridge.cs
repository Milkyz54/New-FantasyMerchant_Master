using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>Subscribes <see cref="BuildingSynergySystem"/> to <see cref="BuildingSystem.PlacementsChanged"/>.</summary>
    public static class BuildingSynergyPlacementBridge
    {
        private static bool subscribed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureSubscribed()
        {
            TrySubscribe();
        }

        public static void TrySubscribe()
        {
            BuildingSystem bs = BuildingPlacementRuntimeResolver.ResolveBuildingSystem();
            if (bs == null || subscribed)
            {
                return;
            }

            bs.PlacementsChanged -= HandlePlacementsChanged;
            bs.PlacementsChanged += HandlePlacementsChanged;
            subscribed = true;
            BuildingSynergySystem.Instance?.RescanFromBuildingSystem();
        }

        public static void ResetForTests()
        {
            if (subscribed && BuildingSystem.Instance != null)
            {
                BuildingSystem.Instance.PlacementsChanged -= HandlePlacementsChanged;
            }

            subscribed = false;
        }

        private static void HandlePlacementsChanged()
        {
            BuildingSynergySystem.Instance?.RescanFromBuildingSystem();
        }
    }
}
