using FantasyMerchant.City;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Utilities
{
    /// <summary>Single handler for left-click on placed utility markers (works with non-trigger colliders).</summary>
    public sealed class UtilityPlacedBuildingClickRouter : MonoBehaviour
    {
        private const string HostName = "__UtilityPlacedBuildingClickRouter";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (GameObject.Find(HostName) != null)
            {
                return;
            }

            GameObject host = new GameObject(HostName);
            Object.DontDestroyOnLoad(host);
            host.AddComponent<UtilityPlacedBuildingClickRouter>();
            RetrofitActiveScene(SceneManager.GetActiveScene());
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
            RetrofitActiveScene(SceneManager.GetActiveScene());
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode _)
        {
            RetrofitActiveScene(scene);
        }

        private static void RetrofitActiveScene(Scene scene)
        {
            UtilityPlacedBuildingClickRetrofitBridge.RetrofitScene(scene);
            CommercialPadPlacedBuildingClickRetrofitBridge.RetrofitScene(scene);
        }

        private void Update()
        {
            if (!Input.GetMouseButtonDown(0)
                || !UtilityPlacedBuildingPointerRules.IsCityIndoorActive()
                || BuildingPlacementMode.IsActive
                || PlacedBuildingPanelClickSuppressBridge.ShouldSuppressPanelOpen())
            {
                return;
            }

            if (!UtilityPlacedBuildingPointerRules.TryGetMouseWorld(out Vector2 world))
            {
                return;
            }

            if (CommercialPadPlacedBuildingPickBridge.TryPick(world, out _))
            {
                CommercialPadPlacedBuildingClickDispatchBridge.TryHandleLeftClick(world);
                return;
            }

            if (UtilityPlacedBuildingPointerRules.IsPointerOverGameUI())
            {
                return;
            }

            CommercialPadPlacedBuildingClickDispatchBridge.TryHandleLeftClick(world);
        }
    }
}
