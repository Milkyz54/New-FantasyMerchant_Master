using FantasyMerchant.NPC;
using UnityEngine;

namespace FantasyMerchant.Environment
{
    /// <summary>Resets Zincrae per-visit gift flag when Night Market closes (§HS10).</summary>
    public sealed class NightMarketVisitEndBridge : MonoBehaviour
    {
        private bool _wasMarketOpen;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (Object.FindFirstObjectByType<NightMarketVisitEndBridge>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(NightMarketVisitEndBridge));
            Object.DontDestroyOnLoad(host);
            host.AddComponent<NightMarketVisitEndBridge>();
        }

        private void Update()
        {
            NightMarketController market = Object.FindFirstObjectByType<NightMarketController>(FindObjectsInactive.Include);
            bool open = market != null && market.IsNightMarketOpen;
            if (_wasMarketOpen && !open)
            {
                ZincraeFriendshipSystem.Instance?.OnVisitEnd();
                ZincraeBossHeartVisitRollBridge.EndZincraeVisit();
            }

            _wasMarketOpen = open;
        }
    }
}
