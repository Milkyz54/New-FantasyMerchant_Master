using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace FantasyMerchant.Farm
{
    /// <summary>Tab key — legacy Input Manager + Input System (project activeInputHandler = Both).</summary>
    public static class FarmDecorationPanelTabInputDetectRules
    {
        public static bool WasTabPressedThisFrame()
        {
#if ENABLE_INPUT_SYSTEM
            if (FantasyMerchant.UI.ShortcutKeys.Listening && FantasyMerchant.UI.ShortcutKeys.For(KeyCode.Tab) == KeyCode.Tab && Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame)
            {
                return true;
            }
#endif
            return FantasyMerchant.UI.ShortcutKeys.Down(KeyCode.Tab);
        }
    }
}
