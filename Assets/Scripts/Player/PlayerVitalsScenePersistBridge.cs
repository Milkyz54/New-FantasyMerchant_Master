using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Player
{
    /// <summary>Keeps player HP/STA when changing scenes (e.g. Dungeon → Main).</summary>
    public sealed class PlayerVitalsScenePersistBridge : MonoBehaviour
    {
        private static PlayerVitalsScenePersistBridge _instance;
        private static PlayerVitalsPersistSnapshot _snapshot;
        private static bool _pendingRestore;
        private const int RestoreFrames = 4;
        private const float LongestCarry = 5f;
        private static bool _restored;
        private static float _carriedSince;

        /// <summary>From just before a scene change until the new scene's hero has the old one's HP and stamina.</summary>
        public static bool IsCarryingOver =>
            _instance != null && _pendingRestore && !_restored && Time.unscaledTime < _carriedSince + LongestCarry;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (_instance != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(PlayerVitalsScenePersistBridge));
            DontDestroyOnLoad(host);
            _instance = host.AddComponent<PlayerVitalsScenePersistBridge>();
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            if (_instance == this)
            {
                _instance = null;
            }
        }

        /// <summary>Call immediately before <see cref="SceneManager.LoadScene"/> (old scene player still alive).</summary>
        public static void CaptureActivePlayerBeforeSceneLoad()
        {
            PlayerStats stats = ResolveActivePlayerStats();
            if (stats == null)
            {
                return;
            }

            _snapshot = PlayerVitalsScenePersistRules.Capture(stats);
            _pendingRestore = PlayerVitalsScenePersistRules.HasRestorableSnapshot(_snapshot);
            _restored = false;
            _carriedSince = Time.unscaledTime;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (!_pendingRestore)
            {
                return;
            }

            StartCoroutine(RestoreAfterSceneInit());
        }

        private IEnumerator RestoreAfterSceneInit()
        {
            for (int frame = 0; frame < RestoreFrames; frame++)
            {
                yield return null;
                TryApplySnapshot();
            }

            _pendingRestore = false;
        }

        private static void TryApplySnapshot()
        {
            if (!PlayerVitalsScenePersistRules.HasRestorableSnapshot(_snapshot))
            {
                return;
            }

            PlayerStats stats = ResolveActivePlayerStats();
            if (stats == null)
            {
                return;
            }

            stats.ApplyRuntimeVitals(
                _snapshot.currentHp,
                _snapshot.currentStamina,
                _snapshot.maxHp,
                _snapshot.maxStamina);
            _restored = true;
        }

        private static PlayerStats ResolveActivePlayerStats()
        {
            if (PlayerStats.Instance != null && PlayerStats.Instance.gameObject != null)
            {
                return PlayerStats.Instance;
            }

            GameObject tagged = GameObject.FindWithTag("Player");
            if (tagged != null && tagged.TryGetComponent(out PlayerStats onTag))
            {
                return onTag;
            }

            return Object.FindFirstObjectByType<PlayerStats>(FindObjectsInactive.Include);
        }

        /// <summary>EditMode tests.</summary>
        public static void ClearSnapshotForTests()
        {
            _snapshot = default;
            _pendingRestore = false;
        }

        public static PlayerVitalsPersistSnapshot PeekSnapshotForTests()
        {
            return _snapshot;
        }
    }
}
