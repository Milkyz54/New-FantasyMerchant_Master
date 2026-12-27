using FantasyMerchant.House;
using UnityEngine;

namespace FantasyMerchant.UI
{
    public static class EconomyDashboardToggleRules
    {
        public const KeyCode DefaultToggleKey = KeyCode.L;

        public static bool ShouldSuppressToggle()
        {
            if (OnboardingWelcomeUiBlockRules.ShouldBlockWorldHotkeys)
            {
                return true;
            }

            DialoguePanel dialogue = DialoguePanel.Instance;
            if (dialogue != null && dialogue.IsOpen)
            {
                return true;
            }

            if (DecorationInventoryPanel.IsAnyVisible())
            {
                return true;
            }

            return HouseDecorationSystem.Instance != null
                && HouseDecorationSystem.Instance.IsDecorationModeActive;
        }

        public static bool TryConsumeToggleKeyDown(KeyCode key = DefaultToggleKey)
        {
            return ShortcutKeys.Down(key);
        }
    }
}
