using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.UI
{
    /// <summary>World hint for CraftingStation (H) — gear craft NPC (§P1-B).</summary>
    [DisallowMultipleComponent]
    public sealed class InteractionHintCraftingStationBridge : MonoBehaviour
    {
        private const string HostObjectName = "__InteractionHintCraftingStationBridgeHost";
        private const string StationName = CraftingStationProximityRules.StationObjectName;

        private Transform stationTransform;
        private CraftingStationHintProbe stationProbe;

        private sealed class CraftingStationHintProbe : MonoBehaviour, IInteractionHintNpcTitleProvider
        {
            public string HintNpcTitle => "Forge Master";
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (!Application.isPlaying || FindFirstObjectByType<InteractionHintCraftingStationBridge>() != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            host.AddComponent<InteractionHintCraftingStationBridge>();
        }

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += HandleSceneLoaded;
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            stationTransform = null;
            stationProbe = null;
        }

        private void LateUpdate()
        {
            ResolveStation();
            if (stationTransform == null || stationProbe == null)
            {
                return;
            }

            bool near = InteractionHintCraftingStationProximityRules.IsPlayerNearForHint(stationTransform);
            if (near)
            {
                InteractionHintRegistry.Register(
                    stationProbe,
                    stationTransform,
                    () => InteractionHintCraftingStationProximityRules.IsPlayerNearForHint(stationTransform),
                    25,
                    "H",
                    "Craft gear");
            }
            else
            {
                InteractionHintRegistry.Unregister(stationProbe);
            }
        }

        private void ResolveStation()
        {
            if (stationTransform != null && stationProbe != null)
            {
                return;
            }

            GameObject station = GameObject.Find(StationName);
            if (station == null)
            {
                return;
            }

            stationTransform = station.transform;
            stationProbe = station.GetComponent<CraftingStationHintProbe>();
            if (stationProbe == null)
            {
                stationProbe = station.AddComponent<CraftingStationHintProbe>();
            }
        }
    }
}
