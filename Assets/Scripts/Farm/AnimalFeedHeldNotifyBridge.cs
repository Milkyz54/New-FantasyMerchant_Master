using FantasyMerchant.UI;

namespace FantasyMerchant.Farm
{
    /// <summary>§C-5 — 2s popup when feed blocked because animal feed is not held (RMB in [I]).</summary>
    public static class AnimalFeedHeldNotifyBridge
    {
        public static void ShowHeldFeedRequired(string animalDefId)
        {
            if (!AnimalFeedReadinessRules.TryValidateHeldFeed(animalDefId, string.Empty, out string message))
            {
                ErrorToastBridge.Show(message);
                return;
            }

            ErrorToastBridge.Show(AnimalFeedReadinessRules.PreFeedHintEn);
        }

        public static void ShowFeedBlockMessage(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                return;
            }

            ErrorToastBridge.Show(message.Trim());
        }
    }
}
