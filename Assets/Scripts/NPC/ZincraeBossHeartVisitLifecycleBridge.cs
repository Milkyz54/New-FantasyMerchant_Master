using FantasyMerchant.Environment;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.NPC
{
    /// <summary>Begins/ends BossHeart roll budget when Zincrae NPC appears or leaves (§HS11).</summary>
    public sealed class ZincraeBossHeartVisitLifecycleBridge : MonoBehaviour
    {
        private const string HostObjectName = "__ZincraeBossHeartVisitLifecycleBridgeHost";

        private bool zincraeWasPresent;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (Object.FindFirstObjectByType<ZincraeBossHeartVisitLifecycleBridge>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            Object.DontDestroyOnLoad(host);
            host.AddComponent<ZincraeBossHeartVisitLifecycleBridge>();
        }

        private void Update()
        {
            // Roll budget is owned by ZincraeNightMarketSpawnController (avoid EndZincraeVisit flicker from GameObject.Find).
        }
    }
}
