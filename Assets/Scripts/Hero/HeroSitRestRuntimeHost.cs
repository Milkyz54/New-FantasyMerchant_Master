using UnityEngine;

namespace FantasyMerchant.Hero
{
    /// <summary>DDOL host for HS4 sit-rest.</summary>
    public sealed class HeroSitRestRuntimeHost : MonoBehaviour
    {
        private static HeroSitRestRuntimeHost _instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (!Application.isPlaying || HeroSitRestSystem.Instance != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(HeroSitRestRuntimeHost));
            DontDestroyOnLoad(host);
            _instance = host.AddComponent<HeroSitRestRuntimeHost>();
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
            if (GetComponent<HeroSitRestSystem>() == null)
            {
                gameObject.AddComponent<HeroSitRestSystem>();
            }
        }
    }
}
