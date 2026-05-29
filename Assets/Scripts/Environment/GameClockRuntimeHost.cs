using FantasyMerchant.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Environment
{
    /// <summary>Spawns in-game <see cref="GameClock"/> + <see cref="DayNightSystem"/> at runtime (DDOL).</summary>
    public sealed class GameClockRuntimeHost : MonoBehaviour
    {
        private static GameClockRuntimeHost _instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (_instance != null || FindFirstObjectByType<GameClock>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(GameClockRuntimeHost));
            DontDestroyOnLoad(host);
            _instance = host.AddComponent<GameClockRuntimeHost>();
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

            GameClock clock = GetComponent<GameClock>();
            if (clock == null)
            {
                clock = gameObject.AddComponent<GameClock>();
            }

            if (!GameClockSaveBridge.TryApplySaved(clock))
            {
                clock.ResetToStart();
            }

            DayNightSystem dayNight = GetComponent<DayNightSystem>();
            if (dayNight == null)
            {
                dayNight = gameObject.AddComponent<DayNightSystem>();
            }

            dayNight.Initialize();
            DayNightVisualsRuntimeBootstrap.ApplyForScene(SceneManager.GetActiveScene());
        }

        private void OnDestroy()
        {
            if (_instance == this)
            {
                _instance = null;
            }
        }
    }
}
