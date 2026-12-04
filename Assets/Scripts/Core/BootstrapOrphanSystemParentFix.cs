using FantasyMerchant.City;
using FantasyMerchant.Combat.BossHeart;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using FantasyMerchant.Hero;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Core
{
    /// <summary>
    /// <see cref="GameBootstrapper"/> may spawn economy/runtime systems on root GameObjects via EnsureComponent.
    /// Those roots are destroyed on the next single-scene load unless parented under the DDOL bootstrap.
    /// </summary>
    public static class BootstrapOrphanSystemParentFix
    {
        private static bool s_hooked;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            if (s_hooked)
            {
                return;
            }

            s_hooked = true;
            SceneManager.sceneLoaded += (_, __) => ReparentSpawnedSystemsUnderBootstrap();
            ReparentSpawnedSystemsUnderBootstrap();
        }

        public static void ReparentSpawnedSystemsUnderBootstrap()
        {
            GameBootstrapper bootstrap = GameBootstrapper.Instance;
            if (bootstrap == null)
            {
                return;
            }

            Transform host = bootstrap.transform;
            ReparentIfRootOrphan<LedgerSystem>(host);
            ReparentIfRootOrphan<InventorySystem>(host);
            ReparentIfRootOrphan<DailyCycleSystem>(host);
            ReparentIfRootOrphan<SeasonSystem>(host);
            ReparentIfRootOrphan<WeatherSystem>(host);
            ReparentIfRootOrphan<TimeSystem>(host);
            ReparentIfRootOrphan<FarmSystem>(host);
            ReparentIfRootOrphan<SaveSystem>(host);
            ReparentIfRootOrphan<HeroRosterSystem>(host);
            ReparentIfRootOrphan<BuildingSystem>(host);
            ReparentIfRootOrphan<AnimalFarmSystem>(host);

            // V9 §9.2: the daily settlement reads PassiveIncomeSystem through GameBootstrapper's own
            // field. Both systems are spawned as root orphans and neither is DontDestroyOnLoad, so the
            // first door the player walked through destroyed them - and because a destroyed component
            // compares equal to null, DailySettlementCoordinator's "passiveIncome != null" guard skipped
            // the whole income step in silence. No log, no gold, no way to tell it apart from a day that
            // simply earned nothing. Building income had therefore never been paid in a real session.
            // CityBuildingSystem goes with it: it owns the city tier and delinquency factors that §9.2
            // multiplies that income by, and nothing re-creates either one after bootstrap.
            ReparentIfRootOrphan<PassiveIncomeSystem>(host);
            ReparentIfRootOrphan<CityBuildingSystem>(host);

            // The rest of the settlement fell into the same hole. CityFinanceSystem holds the active
            // loan, the unpaid maintenance debt and the delinquent-day count, so losing it on a scene
            // load meant TickDailyFinance never ran and a loan taken from the Ape simply evaporated the
            // next time the player walked through a door. DelinquencySystem goes with it: every bridge
            // that reads it (the Ape warning panel, the sleep panel, the repay bridge, the sabotage
            // bridge) looks it up with FindFirstObjectByType and had been finding nothing.
            ReparentIfRootOrphan<CityFinanceSystem>(host);
            ReparentIfRootOrphan<DelinquencySystem>(host);

            // Boss fights happen in Dungeon and CityIndoor, never in Main, and GameBootstrapper lives
            // only in Main. Without this the manager it spawns died on the first scene load, so every
            // RaidBossEnemy lookup logged "BossHeartManager not found" and no heart could ever drop.
            ReparentIfRootOrphan<BossHeartManager>(host);
        }

        private static void ReparentIfRootOrphan<T>(Transform host) where T : Component
        {
            T[] found = Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < found.Length; i++)
            {
                T component = found[i];
                if (component == null)
                {
                    continue;
                }

                Transform t = component.transform;
                if (t.parent != null)
                {
                    continue;
                }

                t.SetParent(host, false);
            }
        }
    }
}
