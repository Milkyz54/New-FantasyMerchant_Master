#if UNITY_EDITOR
using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Tools
{
    /// <summary>Editor Play — Shift+9 reset Shop Level to Lv.1 (MP4 test).</summary>
    public static class EditorPlayMerchantExpReset
    {
        public static bool WasResetHotkeyPressedThisFrame()
        {
            bool shift = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            if (!shift)
            {
                return false;
            }

            return Input.GetKeyDown(KeyCode.Alpha9)
                || Input.GetKeyDown(KeyCode.Keypad9)
                || Input.GetKeyDown(KeyCode.Minus)
                || Input.GetKeyDown(KeyCode.KeypadMinus);
        }

        public static bool TryResetMerchantExp()
        {
            if (!MerchantProgressionEditorResetBridge.TryResetToLevelOne())
            {
                Debug.LogWarning("[EditorPlayMerchantExpReset] MerchantProgressionSystem not ready.");
                return false;
            }

            HeroDetailPanel.Instance?.RefreshIfOpen();

            Debug.Log("[EditorPlayMerchantExpReset] Shop Level reset to Lv.1 (Shift+9 or Shift+-).");
            return true;
        }
    }
}
#endif
