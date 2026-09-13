using FantasyMerchant.Core;
using FantasyMerchant.Player;
using UnityEngine;

namespace FantasyMerchant.House
{
    /// <summary>After <see cref="SleepSequence"/> wake, snap hero to bed when inside procedural house.</summary>
    public sealed class HouseInteriorSleepWakeBridge : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (Object.FindFirstObjectByType<HouseInteriorSleepWakeBridge>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(HouseInteriorSleepWakeBridge));
            Object.DontDestroyOnLoad(host);
            host.AddComponent<HouseInteriorSleepWakeBridge>();
        }

        private void OnEnable()
        {
            SleepSequence.OnWakeFadeToClearComplete += HandleWake;
        }

        private void OnDisable()
        {
            SleepSequence.OnWakeFadeToClearComplete -= HandleWake;
        }

        private static void HandleWake()
        {
            HouseInteriorManager interior = HouseInteriorManager.Instance;
            if (interior == null || !interior.IsInsideHouse)
            {
                return;
            }

            Vector3 wakePos = Vector3.zero;
            if (HouseInteriorRuntimeState.HasPendingWakeWorldPosition)
            {
                wakePos = HouseInteriorRuntimeState.PendingWakeWorldPosition;
                HouseInteriorRuntimeState.ClearPendingWakeWorldPosition();
            }
            else
            {
                GameObject bed = GameObject.Find("Bed");
                if (bed == null)
                {
                    return;
                }

                wakePos = bed.transform.position;
            }

            PlayerStats player = PlayerStats.Instance ??
                Object.FindFirstObjectByType<PlayerStats>(FindObjectsInactive.Include);
            if (player != null)
            {
                player.transform.position = wakePos;
            }
        }
    }
}
