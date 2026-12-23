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
                    HideSquares(pen.transform);
                }
            }

            LivestockBarnEntrancePortalRuntimeBridge.EnsureAllPenPortals();
        }

        // The pen has a picture of its own. Its plain squares are hidden here, before anyone sees them: the dresser only comes by every tenth of a second.
        private static void HideSquares(Transform pen)
        {
            foreach (SpriteRenderer square in pen.GetComponentsInChildren<SpriteRenderer>(true))
            {
                string root = square.transform.parent ? square.transform.parent.name : string.Empty;
                if (root is "PenMovementBoundary" or "PenInteriorVisual" or "PenInteriorBorder") WorldArt.Hide(square.gameObject);
            }
        }
    }
}
