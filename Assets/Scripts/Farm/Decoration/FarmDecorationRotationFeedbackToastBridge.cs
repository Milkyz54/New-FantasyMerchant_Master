using FantasyMerchant.UI;

namespace FantasyMerchant.Farm
{
    public static class FarmDecorationRotationFeedbackToastBridge
    {
        public static void ShowRotationDegrees(int degrees)
        {
            int normalized = ((degrees % 360) + 360) % 360;
            ErrorToastBridge.Show($"Rotated — facing {normalized} deg · RMB again · LMB to place");
        }
    }
}
