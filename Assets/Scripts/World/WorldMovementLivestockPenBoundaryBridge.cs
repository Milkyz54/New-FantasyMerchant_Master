using FantasyMerchant.Farm;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>§NC-A — runtime fences for AF001 pens (Main).</summary>
    public static class WorldMovementLivestockPenBoundaryBridge
    {
        public static void EnsureAllPenFences()
        {
            LivestockPenWorldSlotsController[] pens =
                Object.FindObjectsByType<LivestockPenWorldSlotsController>(FindObjectsSortMode.None);
            for (int i = 0; i < pens.Length; i++)
            {
                LivestockPenWorldSlotsController pen = pens[i];
                if (pen != null)
                {
                    WorldMovementLivestockPenBoundaryRules.EnsurePenFence(pen.transform);
                    LivestockPenBoundaryVisualRules.EnsurePenVisual(pen.transform);
                    LivestockPenInteriorFloorVisualRules.EnsureInteriorVisual(pen.transform);
                }
            }

            LivestockBarnEntrancePortalRuntimeBridge.EnsureAllPenPortals();
        }
    }
}
