using System.Collections.Generic;

namespace FantasyMerchant.UI
{
    /// <summary>§P3-C — show stack-cap dialogue once per building type per session.</summary>
    public static class BuffStackCapPlacementNotifyBridge
    {
        private static readonly HashSet<string> s_shownBuildingIds = new HashSet<string>();

        public static void ClearShownForTests()
        {
            s_shownBuildingIds.Clear();
        }

        public static void TryNotifyAfterPlacement(string buildingId, int countAfterPlace)
        {
            if (string.IsNullOrWhiteSpace(buildingId))
            {
                return;
            }

            string id = buildingId.Trim();
            if (!BuffStackCapRules.TryGetStackCap(id, out int cap))
            {
                return;
            }

            if (!BuffStackCapRules.ShouldNotifyCapReached(countAfterPlace, cap))
            {
                return;
            }

            if (!s_shownBuildingIds.Add(id))
            {
                return;
            }

            BuffStackCapDialogue.Show(id, cap);
        }
    }
}
