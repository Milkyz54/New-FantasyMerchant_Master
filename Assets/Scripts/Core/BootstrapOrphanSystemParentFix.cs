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
