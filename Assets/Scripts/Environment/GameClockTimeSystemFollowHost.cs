using FantasyMerchant.Core;
using UnityEngine;

namespace FantasyMerchant.Environment
{
    /// <summary>
    /// V9 R8 Q29 — binds the runtime <see cref="GameClock"/> to <see cref="TimeSystem"/> (the hour source) once both
    /// exist and TimeSystem is initialized (CurrentDay ≥ 1). Pattern Fix 7: RuntimeInitializeOnLoad host,
    /// DontDestroyOnLoad, rescan every 0.5 s (handles late creation / scene reloads). GameBootstrapper is not touched.
    /// </summary>
    public sealed class GameClockTimeSystemFollowHost : MonoBehaviour
    {
        private const float RescanSeconds = 0.5f;
        private static GameClockTimeSystemFollowHost _instance;
        private float _timer;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            if (_instance != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(GameClockTimeSystemFollowHost));
            DontDestroyOnLoad(host);
            _instance = host.AddComponent<GameClockTimeSystemFollowHost>();
        }

        private void Update()
        {
            _timer -= Time.unscaledDeltaTime;
            if (_timer > 0f)
            {
                return;
            }

            _timer = RescanSeconds;
            TryBind();
        }

        /// <summary>Binds the scene's clock to the scene's TimeSystem. Returns true when they are (now) bound.</summary>
        public static bool TryBind()
        {
            GameClock clock = FindFirstObjectByType<GameClock>(FindObjectsInactive.Include);
            TimeSystem time = FindFirstObjectByType<TimeSystem>(FindObjectsInactive.Include);
            return TryBind(clock, time);
        }

        public static bool TryBind(GameClock clock, TimeSystem time)
        {
            if (clock == null || time == null || time.CurrentDay < 1)
            {
                return false; // TimeSystem not initialized yet — wait, otherwise Initialize() would reset the seed
            }

            if (!clock.IsFollowing(time))
            {
                clock.FollowTimeSystem(time);
            }

            return true;
        }
    }
}
