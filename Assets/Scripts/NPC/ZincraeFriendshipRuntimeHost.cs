using UnityEngine;

namespace FantasyMerchant.NPC
{
    /// <summary>DDOL host for <see cref="ZincraeFriendshipSystem"/> (§HS10).</summary>
    public sealed class ZincraeFriendshipRuntimeHost : MonoBehaviour
    {
        private static ZincraeFriendshipRuntimeHost _instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (!Application.isPlaying || ZincraeFriendshipSystem.Instance != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(ZincraeFriendshipRuntimeHost));
            DontDestroyOnLoad(host);
            _instance = host.AddComponent<ZincraeFriendshipRuntimeHost>();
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

            if (GetComponent<ZincraeFriendshipSystem>() == null)
            {
                gameObject.AddComponent<ZincraeFriendshipSystem>();
            }
        }
    }
}
