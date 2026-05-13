using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.NPC
{
    /// <summary>
    /// Bridges <see cref="DailyCycleSystem.OnDayAdvanced"/> to
    /// <see cref="MarriageSystem.TryGrantDailyGiftFromSpouse"/> so the player
    /// automatically receives a small daily item from their spouse after Sleep.
    ///
    /// Mirrors <see cref="NPCRelationshipDailyResetBridge"/>: kept in its own
    /// file so neither <see cref="DailyCycleSystem"/> nor
    /// <see cref="MarriageSystem"/> needs to know about each other.
    /// Self-bootstraps a DontDestroyOnLoad host.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MarriageDailyGiftBridge : MonoBehaviour
    {
        private const string HostObjectName = "__MarriageDailyGiftBridge";

        private bool subscribed;
        private DailyCycleSystem trackedCycle;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (GameObject.Find(HostObjectName) != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            DontDestroyOnLoad(host);
            host.AddComponent<MarriageDailyGiftBridge>();
        }

        private void Update()
        {
            // DailyCycleSystem.Instance may not exist yet at AfterSceneLoad on some
            // boot orders, so we lazily subscribe on the first Update where it
            // becomes available and then stop polling.
            if (subscribed)
            {
                return;
            }

            TrySubscribe();
        }

        private void OnDisable()
        {
            if (trackedCycle != null)
            {
                trackedCycle.OnDayAdvanced -= HandleDayAdvanced;
            }

            trackedCycle = null;
            subscribed = false;
        }

        private void TrySubscribe()
        {
            DailyCycleSystem cycle = DailyCycleSystem.Instance;
            if (cycle == null)
            {
                return;
            }

            cycle.OnDayAdvanced += HandleDayAdvanced;
            trackedCycle = cycle;
            subscribed = true;
        }

        private void HandleDayAdvanced(int totalDaysElapsed)
        {
            MarriageSystem marriage = MarriageSystem.Instance;
            if (marriage == null)
            {
                return;
            }

            // No-op if the player is not married yet — MarriageSystem returns false silently.
            marriage.TryGrantDailyGiftFromSpouse();
        }
    }
}
