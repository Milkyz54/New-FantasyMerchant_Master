using FantasyMerchant.Map;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    /// <summary>
    /// Removes early Main-scene playtest visuals (TestEnemy, HS10 night-market placeholders).
    /// Night Market + Zincrae belong in CityIndoor via runtime bootstrap.
    /// </summary>
    public sealed class MainScenePlaytestVisualSuppressBridge : MonoBehaviour
    {
        private const string TestEnemyName = "TestEnemy";
        private const string NightMarketRuntimeRootName = "NightMarketRuntimeRoot";
        private const string ZincraeNpcName = "Zincrae_NPC_HS10";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void InstallHook()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
            TrySuppress(SceneManager.GetActiveScene());
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode _)
        {
            TrySuppress(scene);
        }

        private static void TrySuppress(Scene scene)
        {
            if (!scene.IsValid()
                || !string.Equals(scene.name, CityNavContext.MainSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            DestroyIfPresent(TestEnemyName);
            DestroyIfPresent(NightMarketRuntimeRootName);
            DestroyIfPresent(ZincraeNpcName);
        }

        private static void DestroyIfPresent(string objectName)
        {
            if (string.IsNullOrWhiteSpace(objectName))
            {
                return;
            }

            GameObject go = GameObject.Find(objectName);
            if (go != null)
            {
                Object.Destroy(go);
            }
        }
    }
}
