using UnityEngine;

namespace FantasyMerchant.Hero
{
    /// <summary>DDOL host for HS2 progression + unlock state.</summary>
    public sealed class HeroProgressionRuntimeHost : MonoBehaviour
    {
        private static HeroProgressionRuntimeHost _instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            if (_instance != null ||
                HeroProgressionSystem.Instance != null ||
                HeroUnlockStateSystem.Instance != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(HeroProgressionRuntimeHost));
            DontDestroyOnLoad(host);
            _instance = host.AddComponent<HeroProgressionRuntimeHost>();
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

            if (GetComponent<HeroProgressionSystem>() == null)
            {
                gameObject.AddComponent<HeroProgressionSystem>();
            }

            if (GetComponent<HeroUnlockStateSystem>() == null)
            {
                gameObject.AddComponent<HeroUnlockStateSystem>();
            }

            HeroUnlockStateSystem unlock = HeroUnlockStateSystem.Instance;
            HeroProgressionSystem progression = HeroProgressionSystem.Instance;
            HeroSwapCooldownBridge.LoadFromPrefs();
            if (unlock != null && !HeroProgressionSaveBridge.TryApplySaved())
            {
                unlock.ApplyDefaultNewGameState();
            }

            if (progression != null && unlock != null && progression.GetTotalExp(unlock.ActiveHeroId) == 0)
            {
                progression.SetTotalExp(unlock.ActiveHeroId, 0);
            }
        }
    }
}
