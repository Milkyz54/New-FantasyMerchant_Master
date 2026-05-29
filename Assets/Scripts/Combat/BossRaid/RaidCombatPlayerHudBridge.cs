using FantasyMerchant.Map;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Combat.BossRaid
{
    /// <summary>Shows player HP / stamina HUD during active commerce-zone raids.</summary>
    public sealed class RaidCombatPlayerHudBridge : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (Object.FindFirstObjectByType<RaidCombatPlayerHudBridge>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(RaidCombatPlayerHudBridge));
            Object.DontDestroyOnLoad(host);
            host.AddComponent<RaidCombatPlayerHudBridge>();
        }

        private void Update()
        {
            RaidCombatPlayerStatsAuthority.SyncRuntimeInstance();
            bool shouldShow = RaidCombatRuntimeHudVisibilityRules.ShouldShowRaidOverlay(ShouldShowCombatHud());
            RaidCombatRuntimeHudFactory.SetVisible(shouldShow);
            if (shouldShow)
            {
                RaidCombatRuntimeHudFactory.Refresh();
            }
        }

        private static bool ShouldShowCombatHud()
        {
            Scene active = SceneManager.GetActiveScene();
            if (!active.IsValid()
                || !string.Equals(active.name, CityNavContext.CityIndoorSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            BossRaidManager mgr = Object.FindFirstObjectByType<BossRaidManager>(FindObjectsInactive.Include);
            if (mgr != null
                && (mgr.State == BossRaidManager.RaidState.Active || mgr.State == BossRaidManager.RaidState.Warning))
            {
                return true;
            }

            RaidBossEnemy boss = Object.FindFirstObjectByType<RaidBossEnemy>(FindObjectsInactive.Include);
            return boss != null;
        }
    }
}
