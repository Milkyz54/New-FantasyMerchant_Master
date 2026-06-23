using UnityEngine.EventSystems;

namespace FantasyMerchant.UI
{
    /// <summary>Prevent EventSystem Tab navigation from stealing Robin shop Tab-inventory toggle.</summary>
    public static class DecorationShopEventSystemNavigationBridge
    {
        private static bool s_suppressed;
        private static bool s_savedSendNavigationEvents;

        public static void SuppressWhileShopOpen()
        {
            EventSystem eventSystem = EventSystem.current;
            if (eventSystem == null || s_suppressed)
            {
                return;
            }

            s_savedSendNavigationEvents = eventSystem.sendNavigationEvents;
            eventSystem.sendNavigationEvents = false;
            s_suppressed = true;
        }

        public static void RestoreAfterShopClose()
        {
            if (!s_suppressed)
            {
                return;
            }

            EventSystem eventSystem = EventSystem.current;
            if (eventSystem != null)
            {
                eventSystem.sendNavigationEvents = s_savedSendNavigationEvents;
            }

            s_suppressed = false;
        }

        internal static void ResetForTests()
        {
            s_suppressed = false;
            s_savedSendNavigationEvents = true;
        }
    }
}
