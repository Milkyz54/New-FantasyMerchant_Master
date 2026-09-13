using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.UI
{
    /// <summary>Hides scene <see cref="PlayerHpHUD"/> / <see cref="StaminaHUD"/> except dungeon or boss raid.</summary>
    [DisallowMultipleComponent]
    public sealed class PlayerVitalsSceneHudVisibilityBridge : MonoBehaviour
    {
        private const string HostObjectName = "__PlayerVitalsSceneHudVisibilityBridgeHost";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (!Application.isPlaying || FindFirstObjectByType<PlayerVitalsSceneHudVisibilityBridge>() != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            host.AddComponent<PlayerVitalsSceneHudVisibilityBridge>();
        }

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += HandleSceneLoaded;
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
        }

        private void LateUpdate()
        {
            ApplyForActiveScene();
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            ApplyForActiveScene();
        }

        private static void ApplyForActiveScene()
        {
            bool show = true;

            PlayerHpHUD hp = FindFirstObjectByType<PlayerHpHUD>(FindObjectsInactive.Include);
            if (hp != null)
            {
                hp.gameObject.SetActive(show);
            }

            StaminaHUD st = FindFirstObjectByType<StaminaHUD>(FindObjectsInactive.Include);
            if (st != null)
            {
                st.gameObject.SetActive(show);
            }
        }
    }
}
