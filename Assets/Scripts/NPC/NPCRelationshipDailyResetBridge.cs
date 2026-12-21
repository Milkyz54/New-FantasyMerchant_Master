using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.NPC
{
    /// <summary>
    /// Bridges <see cref="DailyCycleSystem.OnDayAdvanced"/> to
    /// <see cref="NPCRelationshipSystem.ResetDailyFlags"/> so daily gift /
    /// talk flags clear after Sleep (or any other AdvanceDay tick).
    ///
    /// Lives in its own file on purpose so neither DailyCycleSystem nor
    /// NPCRelationshipSystem need to know about each other. Self-bootstraps a
    /// DontDestroyOnLoad host so no scene wiring is required.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class NPCRelationshipDailyResetBridge : MonoBehaviour
    {
        private const string HostObjectName = "__NPCRelationshipDailyResetBridge";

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
            host.AddComponent<NPCRelationshipDailyResetBridge>();
        }

        private void Update()
        {
            // DailyCycleSystem.Instance may not exist yet at AfterSceneLoad on some
            // boot orders, so we lazily subscribe on the first Update where it
            // becomes available, then stop polling.
            if (subscribed && trackedCycle != null && trackedCycle == DailyCycleSystem.Instance) return;
            if (subscribed) OnDisable();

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
            NPCRelationshipSystem rel = NPCRelationshipSystem.Instance;
            if (rel == null)
            {
                return;
            }

            rel.ResetDailyFlags();
            Debug.Log("[NPC] DailyResetBridge: cleared giftGivenToday/talkedToday for all NPCs (day=" + totalDaysElapsed + ").");
        }
    }
}
