using System.Collections.Generic;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>
    /// Puts the monster's name under its feet, so a playtest can tell which monster dropped what
    /// without counting sprites.
    ///
    /// Nothing existing is modified. HPBarUI already builds a NameLabel and exposes
    /// SetLabel — the raid boss has used it all along — and SimpleEnemy already creates an HPBarUI in
    /// Awake. This only fills in the text that was left empty for ordinary monsters.
    ///
    /// Labelling happens two ways because neither alone is enough: MonsterSpawner.OnMonsterSpawned
    /// catches monsters as they appear, and a sweep per scene load catches any that were already
    /// there. The spawner is created during scene setup rather than before it, which is why the hook
    /// is retried for a window instead of once — the same contention that made boss hearts and the
    /// death respawn fail earlier.
    /// </summary>
    public static class MonsterNameplateHost
    {
        public const string MonsterTypeCsvPath = "Data/Fixed_Monster_Types";

        private const int HookRetryFrames = 90;
        private const string HostName = "__MonsterNameplateHost";

        /// <summary>Turns the labels off without removing the system.</summary>
        public static bool Enabled { get; set; } = true;

        public static Color LabelColor { get; set; } = new Color(1f, 0.97f, 0.86f, 1f);

        public static Color BossLabelColor { get; set; } = new Color(1f, .90f, .55f);

        private static Dictionary<string, string> s_names;
        private static MonsterSpawner s_hookedSpawner;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            // Domain reload can be off, so statics survive entering play mode and would otherwise
            // keep a spawner from the previous session.
            s_names = null;
            s_hookedSpawner = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            if (GameObject.Find(HostName) != null)
            {
                return;
            }

            GameObject host = new GameObject(HostName);
            host.AddComponent<Host>();
            Object.DontDestroyOnLoad(host);
        }

        public static IReadOnlyDictionary<string, string> Names
        {
            get
            {
                if (s_names != null)
                {
                    return s_names;
                }

                TextAsset csv = Resources.Load<TextAsset>(MonsterTypeCsvPath);
                s_names = MonsterNameplateRules.ParseMonsterNames(csv != null ? csv.text : null);
                return s_names;
            }
        }

        /// <summary>Labels one monster. Safe to call again — the text is simply rewritten.</summary>
        public static bool TryLabel(SimpleEnemy enemy)
        {
            if (!Enabled || enemy == null)
            {
                return false;
            }

            HPBarUI bar = enemy.GetComponentInChildren<HPBarUI>(true);
            if (bar == null)
            {
                return false;
            }

            if (enemy.FloorBoss != null)
            {
                bar.SetLabel(enemy.FloorBoss.Name, BossLabelColor);
                return true;
            }

            bar.SetLabel(MonsterNameplateRules.BuildLabel(enemy.MonsterTypeId, Names), LabelColor);
            return true;
        }

        /// <summary>Labels every monster currently in the scene.</summary>
        public static int LabelExisting()
        {
            if (!Enabled)
            {
                return 0;
            }

            SimpleEnemy[] enemies = Object.FindObjectsByType<SimpleEnemy>(
                FindObjectsInactive.Include, FindObjectsSortMode.None);

            int labelled = 0;
            for (int i = 0; i < enemies.Length; i++)
            {
                if (TryLabel(enemies[i]))
                {
                    labelled++;
                }
            }

            return labelled;
        }

        private sealed class Host : MonoBehaviour
        {
            private int framesLeft;

            private void OnEnable()
            {
                SceneManager.sceneLoaded += HandleSceneLoaded;
                framesLeft = HookRetryFrames;
            }

            private void OnDisable()
            {
                SceneManager.sceneLoaded -= HandleSceneLoaded;
                Unhook();
            }

            private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
            {
                // The previous scene's spawner is gone; hooking the new one takes a few frames.
                Unhook();
                framesLeft = HookRetryFrames;
            }

            private void Update()
            {
                if (framesLeft <= 0)
                {
                    return;
                }

                framesLeft--;

                MonsterSpawner spawner = Object.FindFirstObjectByType<MonsterSpawner>(FindObjectsInactive.Include);
                if (spawner != null && spawner != s_hookedSpawner)
                {
                    Unhook();
                    spawner.OnMonsterSpawned += HandleMonsterSpawned;
                    s_hookedSpawner = spawner;
                }

                if (framesLeft % 10 == 0)
                {
                    LabelExisting();
                }
            }

            private static void HandleMonsterSpawned(SimpleEnemy enemy)
            {
                TryLabel(enemy);
            }

            private static void Unhook()
            {
                if (s_hookedSpawner != null)
                {
                    s_hookedSpawner.OnMonsterSpawned -= HandleMonsterSpawned;
                }

                s_hookedSpawner = null;
            }
        }
    }
}
