using System;
using System.Collections.Generic;
using FantasyMerchant.Core;

namespace FantasyMerchant.Farm
{
    /// <summary>
    /// Guards farm plot day-tick ordering and keeps last-known FP001 snapshots when scene visuals unload.
    /// </summary>
    public static class FarmPlotPersistenceBridge
    {
        private static readonly Dictionary<string, FarmPlotSnapshot> RuntimeByGuid =
            new Dictionary<string, FarmPlotSnapshot>(StringComparer.Ordinal);

        public static bool ShouldApplyGrowthTick(int lastGrowthDayIndex, int dayIndex) =>
            dayIndex > lastGrowthDayIndex;

        public static void RegisterPlotSnapshot(FarmPlotSnapshot snapshot)
        {
            if (snapshot == null || string.IsNullOrWhiteSpace(snapshot.instanceGuid))
            {
                return;
            }

            RuntimeByGuid[snapshot.instanceGuid.Trim()] = snapshot;
        }

        public static bool TryGetPlotSnapshot(string instanceGuid, out FarmPlotSnapshot snapshot)
        {
            snapshot = null;
            if (string.IsNullOrWhiteSpace(instanceGuid))
            {
                return false;
            }

            return RuntimeByGuid.TryGetValue(instanceGuid.Trim(), out snapshot);
        }

        /// <summary>Fills snapshots for FP001 placements missing from a live visual capture (e.g. after scene unload).</summary>
        public static void AppendMissingPlotSnapshots(
            List<FarmPlotSnapshot> target,
            HashSet<string> capturedGuids,
            IReadOnlyList<FarmPlotPlacementRef> farmPlotPlacements)
        {
            if (target == null || capturedGuids == null || farmPlotPlacements == null)
            {
                return;
            }

            for (int i = 0; i < farmPlotPlacements.Count; i++)
            {
                FarmPlotPlacementRef placement = farmPlotPlacements[i];
                if (string.IsNullOrWhiteSpace(placement.instanceGuid))
                {
                    continue;
                }

                string guid = placement.instanceGuid.Trim();
                if (capturedGuids.Contains(guid))
                {
                    continue;
                }

                if (!TryGetPlotSnapshot(guid, out FarmPlotSnapshot cached))
                {
                    continue;
                }

                cached.worldX = placement.worldX;
                cached.worldY = placement.worldY;
                target.Add(cached);
                capturedGuids.Add(guid);
            }
        }

        public static void ResetForTests()
        {
            RuntimeByGuid.Clear();
        }
    }

    /// <summary>Minimal placement row for bridge merge when scene visuals are gone.</summary>
    public struct FarmPlotPlacementRef
    {
        public string instanceGuid;
        public float worldX;
        public float worldY;
    }
}
