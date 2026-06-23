using FantasyMerchant.UI;

namespace FantasyMerchant.Farm
{
    public static class FarmDecorationRotationHintToastBridge
    {
        public static void ShowOutdoorRotationHint()
        {
            ErrorToastBridge.Show("Green ghost follows mouse · RMB rotate · LMB place on Main");
        }
    }
}