using FantasyMerchant.UI;

namespace FantasyMerchant.NPC
{
    /// <summary>Popup when reading Zincrae's note (§HS11).</summary>
    public static class ZincraeNoteBusyPopupBridge
    {
        public const string DefaultMessageEnglish =
            "I'm busy tonight.\nSee you next time.\n— Z";

        public static void ShowBusyTonight(string message = null)
        {
            ZincraeBossHeartGachaResultPanel.ShowInfo(
                "Zincrae's Note",
                string.IsNullOrWhiteSpace(message) ? DefaultMessageEnglish : message);
        }
    }
}
