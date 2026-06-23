using FantasyMerchant.Player;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>§D-4 — auto-close farm decoration shop when player leaves Robin.</summary>
    [DefaultExecutionOrder(510)]
    public sealed class FarmRobinDecorationShopInputBridge : MonoBehaviour
    {
        private static FarmRobinDecorationShopInputBridge s_instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (!Application.isPlaying || s_instance != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(FarmRobinDecorationShopInputBridge));
            DontDestroyOnLoad(host);
            s_instance = host.AddComponent<FarmRobinDecorationShopInputBridge>();
        }

        private void Update()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            Transform player = ResolvePlayerTransform();
            if (player == null
                || !FarmRobinDecorationShopProximityRules.TryGetRobinWorldPosition(out Vector3 robinPos))
            {
                FarmRobinDecorationShopOpenBridge.TryCloseRobinFarmDecorationShop();
                return;
            }

            bool nearRobin = FarmRobinDecorationShopProximityRules.IsPlayerNearRobin(player.position, robinPos);
            if (!nearRobin)
            {
                FarmRobinDecorationShopOpenBridge.TryCloseRobinFarmDecorationShop();
            }
        }

        private static Transform ResolvePlayerTransform()
        {
            PlayerStats stats = PlayerStats.Instance
                ?? Object.FindFirstObjectByType<PlayerStats>(FindObjectsInactive.Include);
            return stats != null ? stats.transform : null;
        }
    }
}
