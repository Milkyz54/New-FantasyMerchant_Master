#if UNITY_EDITOR
using UnityEngine;

namespace FantasyMerchant.Tools
{
    /// <summary>Suppress WASD movement for one frame when Shift+W editor grant fires.</summary>
    public sealed class EditorPlayGrantMovementSuppressBridge : MonoBehaviour
    {
        private const string HostObjectName = "__EditorPlayGrantMovementSuppressBridge";

        private static bool s_suppressThisFrame;

        public static bool ShouldSuppressMovement => s_suppressThisFrame;

        public static void MarkSuppressThisFrame() => s_suppressThisFrame = true;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (!Application.isPlaying || Object.FindFirstObjectByType<EditorPlayGrantMovementSuppressBridge>() != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            Object.DontDestroyOnLoad(host);
            host.AddComponent<EditorPlayGrantMovementSuppressBridge>();
        }

        private void LateUpdate()
        {
            s_suppressThisFrame = false;
        }
    }
}
#endif
