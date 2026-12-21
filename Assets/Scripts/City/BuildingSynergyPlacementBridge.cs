using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>Subscribes <see cref="BuildingSynergySystem"/> to <see cref="BuildingSystem.PlacementsChanged"/>.</summary>
    public static class BuildingSynergyPlacementBridge
    {
        private static BuildingSystem source;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureSubscribed()
        {
            TrySubscribe();
        }

        public static void TrySubscribe()
        {
            BuildingSystem bs = BuildingPlacementRuntimeResolver.ResolveBuildingSystem();
            if (ReferenceEquals(source, bs))
            {
                return;
            }

            Unsubscribe();
            source = bs;
            if (bs == null)
            {
                BuildingSynergySystem.Instance?.RescanFromBuildingSystem();
                return;
            }
            bs.PlacementsChanged -= HandlePlacementsChanged;
            bs.PlacementsChanged += HandlePlacementsChanged;
            BuildingSynergySystem.Instance?.RescanFromBuildingSystem();
        }

        public static void ResetForTests() => Unsubscribe();

        private static void Unsubscribe()
        {
            if (source != null)
            {
                source.PlacementsChanged -= HandlePlacementsChanged;
            }

            source = null;
        }

        private static void HandlePlacementsChanged()
        {
            BuildingSynergySystem.Instance?.RescanFromBuildingSystem();
        }
    }
}
