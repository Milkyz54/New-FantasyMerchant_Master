using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>§P4-B — retries <see cref="BuildingSynergyPlacementBridge"/> until <see cref="BuildingSystem"/> exists.</summary>
    [DisallowMultipleComponent]
    public sealed class BuildingSynergyPlacementLateSubscribeBridge : MonoBehaviour
    {
        private const string HostObjectName = "__BuildingSynergyPlacementLateSubscribeBridge";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (GameObject.Find(HostObjectName) != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            DontDestroyOnLoad(host);
            host.AddComponent<BuildingSynergyPlacementLateSubscribeBridge>();
        }

        private void Update()
        {
            BuildingSynergyPlacementBridge.TrySubscribe();
        }
    }
}
