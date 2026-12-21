using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Environment;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Hero
{
    /// <summary>Dungeon kill + floor-clear hero EXP for active hero only (HS8).</summary>
    [DisallowMultipleComponent]
    public sealed class HeroExpDungeonKillBridge : MonoBehaviour
    {
        private const string DungeonSceneName = "Dungeon";
        private const string HostObjectName = "__HeroExpDungeonKillBridgeHost";

        private int lastFloorClearBonusFloor = -1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (!Application.isPlaying || FindFirstObjectByType<HeroExpDungeonKillBridge>() != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            DontDestroyOnLoad(host);
            host.AddComponent<HeroExpDungeonKillBridge>();
        }

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
        }

        private void OnEnable()
        {
            SimpleEnemy.OnAnyDefeated += HandleEnemyDefeated;
            SceneManager.sceneLoaded += HandleSceneLoaded;
        }

        private void OnDisable()
        {
            SimpleEnemy.OnAnyDefeated -= HandleEnemyDefeated;
            SceneManager.sceneLoaded -= HandleSceneLoaded;
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            lastFloorClearBonusFloor = -1;
        }

        private void HandleEnemyDefeated(SimpleEnemy enemy)
        {
            if (enemy == null || !IsDungeonSceneActive())
            {
                return;
            }

            HeroProgressionSystem progression = HeroProgressionSystem.Instance;
            HeroUnlockStateSystem unlock = HeroUnlockStateSystem.Instance;
            if (progression == null || unlock == null)
            {
                return;
            }

            string heroId = unlock.ActiveHeroId;
            if (string.IsNullOrWhiteSpace(heroId))
            {
                heroId = HeroProgressionRules.MerchantHeroId;
            }

            int killExp = HeroExpDungeonKillRules.ResolveKillExp(enemy.MonsterTypeId, IsNightForBonus());
            if (killExp > 0)
            {
                progression.AddExp(heroId, HeroStatsAndRingsRules.ScaleUp(killExp, HeroStatsAndRingsRules.RingsNow().HeroExpPercent));
            }

            TryGrantFloorClearBonus(progression, heroId);
        }

        private void TryGrantFloorClearBonus(HeroProgressionSystem progression, string heroId)
        {
            MonsterSpawner spawner = FindMonsterSpawner();
            if (spawner != null && spawner.ActiveMonsterCount > 0)
            {
                return;
            }

            DungeonSystem dungeon = DungeonSystem.Instance;
            if (dungeon == null)
            {
                return;
            }

            int floor = dungeon.CurrentFloor;
            if (floor == lastFloorClearBonusFloor)
            {
                return;
            }

            lastFloorClearBonusFloor = floor;
            int bonus = HeroExpDungeonKillRules.GetFloorClearBonus(floor);
            if (bonus > 0)
            {
                progression.AddExp(heroId, HeroStatsAndRingsRules.ScaleUp(bonus, HeroStatsAndRingsRules.RingsNow().HeroExpPercent));
            }
        }

        private static MonsterSpawner FindMonsterSpawner()
        {
            DungeonSystem dungeon = DungeonSystem.Instance;
            if (dungeon != null)
            {
                MonsterSpawner fromDungeon = dungeon.GetComponent<MonsterSpawner>();
                if (fromDungeon != null)
                {
                    return fromDungeon;
                }
            }

            return FindFirstObjectByType<MonsterSpawner>(FindObjectsInactive.Exclude);
        }

        private static bool IsDungeonSceneActive()
        {
            Scene active = SceneManager.GetActiveScene();
            return active.IsValid()
                && string.Equals(active.name, DungeonSceneName, System.StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsNightForBonus()
        {
            DayNightSystem dayNight = FindFirstObjectByType<DayNightSystem>(FindObjectsInactive.Include);
            return dayNight != null && dayNight.IsNight;
        }
    }
}
