using UnityEngine;

namespace FantasyMerchant.Core
{
    /// <summary>Shows load-fail modal when stored save is corrupt (§P1-C.2).</summary>
    [DisallowMultipleComponent]
    public sealed class SaveLoadStartupErrorBridge : MonoBehaviour
    {
        private const string HostObjectName = "__SaveLoadStartupErrorBridgeHost";
        private static bool s_checked;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            if (FindFirstObjectByType<SaveLoadStartupErrorBridge>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            host.AddComponent<SaveLoadStartupErrorBridge>();
        }

        private void Start()
        {
            if (s_checked)
            {
                return;
            }

            s_checked = true;
            SaveSystemErrorNotifyBridge.NotifyCorruptSaveOnStartupIfNeeded();
        }
    }
}
