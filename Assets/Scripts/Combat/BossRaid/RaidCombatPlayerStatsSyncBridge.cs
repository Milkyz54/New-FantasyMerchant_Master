using FantasyMerchant.Map;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Combat.BossRaid
{
    /// <summary>Keeps <see cref="PlayerStats.Instance"/> aligned with the tagged player during raids.</summary>
    public sealed class RaidCombatPlayerStatsSyncBridge : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (Object.FindFirstObjectByType<RaidCombatPlayerStatsSyncBridge>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(RaidCombatPlayerStatsSyncBridge));
            Object.DontDestroyOnLoad(host);
            host.AddComponent<RaidCombatPlayerStatsSyncBridge>();
        }

        private void LateUpdate()
        {
            Scene active = SceneManager.GetActiveScene();
            if (!active.IsValid()
                || !string.Equals(active.name, CityNavContext.CityIndoorSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            RaidCombatPlayerStatsAuthority.SyncRuntimeInstance();
        }
    }
}
