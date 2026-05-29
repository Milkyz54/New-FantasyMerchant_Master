using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Combat.BossRaid
{
    /// <summary>Clears cached raid system references after scene loads.</summary>
    public sealed class CityRaidSystemsCacheBridge : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            CityRaidSystemsAuthority.ClearCache();
        }
    }
}
