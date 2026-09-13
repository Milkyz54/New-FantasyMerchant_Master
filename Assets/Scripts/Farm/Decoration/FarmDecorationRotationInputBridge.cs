using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>Outdoor farm rotation uses on-screen HUD buttons — see <see cref="FarmDecorationPendingRotateHudBridge"/>.</summary>
    [DefaultExecutionOrder(501)]
    public sealed class FarmDecorationRotationInputBridge : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            if (FindFirstObjectByType<FarmDecorationRotationInputBridge>() != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(FarmDecorationRotationInputBridge));
            DontDestroyOnLoad(host);
            host.AddComponent<FarmDecorationRotationInputBridge>();
        }
    }
}
