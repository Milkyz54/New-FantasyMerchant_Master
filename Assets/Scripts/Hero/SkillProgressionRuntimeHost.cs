using UnityEngine;

namespace FantasyMerchant.Hero
{
    /// <summary>DDOL host for per-hero skill EXP (HS6b).</summary>
    public sealed class SkillProgressionRuntimeHost : MonoBehaviour
    {
        private static SkillProgressionRuntimeHost _instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            if (_instance != null || SkillProgressionSystem.Instance != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(SkillProgressionRuntimeHost));
            DontDestroyOnLoad(host);
            _instance = host.AddComponent<SkillProgressionRuntimeHost>();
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

            if (GetComponent<SkillProgressionSystem>() == null)
            {
                gameObject.AddComponent<SkillProgressionSystem>();
            }

            SkillProgressionSaveBridge.TryApplySaved();
        }

        private void OnApplicationQuit()
        {
            SkillProgressionSaveBridge.CaptureAndSave();
        }
    }
}
