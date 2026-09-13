using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.City
{
    /// <summary>After runtime placement, add pick collider + tag on Placed_* markers (spawn path may skip them).</summary>
    [DisallowMultipleComponent]
    public sealed class CommercialPadPlacedBuildingPostPlaceClickBridge : MonoBehaviour
    {
        private const string HostObjectName = "__CommercialPadPlacedBuildingPostPlaceClickBridge";
        private static bool subscribed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            TrySubscribe();
            if (GameObject.Find(HostObjectName) != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            DontDestroyOnLoad(host);
            host.AddComponent<CommercialPadPlacedBuildingPostPlaceClickBridge>();
        }

        private void Update()
        {
            TrySubscribe();
        }

        private static void TrySubscribe()
        {
            BuildingSystem bs = BuildingPlacementRuntimeResolver.ResolveBuildingSystem();
            if (bs == null || subscribed)
            {
                return;
            }

            bs.PlacementsChanged -= HandlePlacementsChanged;
            bs.PlacementsChanged += HandlePlacementsChanged;
            subscribed = true;
            HandlePlacementsChanged();
        }

        private static void HandlePlacementsChanged()
        {
            if (!BuildingPlacementSceneRules.IsCommercialPlacementSceneActive())
            {
                return;
            }

            Scene scene = SceneManager.GetActiveScene();
            if (!scene.IsValid())
            {
                return;
            }

            CommercialPadPlacedBuildingClickRetrofitBridge.RetrofitScene(scene);
        }

        internal static void ResetForTests()
        {
            BuildingSystem bs = BuildingPlacementRuntimeResolver.ResolveBuildingSystem();
            if (bs != null && subscribed)
            {
                bs.PlacementsChanged -= HandlePlacementsChanged;
            }

            subscribed = false;
        }
    }
}
