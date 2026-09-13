#if UNITY_EDITOR
using UnityEngine;

namespace FantasyMerchant.Tools
{
    /// <summary>
    /// Editor-only: Shift+G or F9 in Play Mode grants gold for shop/UI tests.
    /// Input is handled by <see cref="EditorPlayGoldGrant"/> (Input System + legacy).
    /// </summary>
    internal sealed class RuntimeTestGoldHotkey : MonoBehaviour
    {
        [SerializeField] private int grantAmount = EditorPlayGoldGrant.DefaultGrantAmount;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (FindFirstObjectByType<RuntimeTestGoldHotkey>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            var go = new GameObject(nameof(RuntimeTestGoldHotkey));
            DontDestroyOnLoad(go);
            go.AddComponent<RuntimeTestGoldHotkey>();
        }

        private void Update()
        {
            if (!EditorPlayGoldGrant.WasGrantHotkeyPressedThisFrame())
            {
                return;
            }

            EditorPlayGoldGrant.TryGrant(grantAmount);
        }
    }
}
#endif
