using FantasyMerchant.Farm;
using FantasyMerchant.Map;
using FantasyMerchant.NPC;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Resolves world targets for CoachMark spotlight (best-effort).</summary>
    public static class CoachMarkTargetResolveRules
    {
        public static bool TryGetScreenPointForStep(int step, Camera camera, out Vector2 screenPoint)
        {
            screenPoint = Vector2.zero;
            if (camera == null)
            {
                return false;
            }

            Transform worldTarget = ResolveWorldTarget(step);
            if (worldTarget == null)
            {
                if (step == 10)
                {
                    screenPoint = new Vector2(Screen.width * 0.88f, Screen.height * 0.12f);
                    return true;
                }

                return false;
            }

            Vector3 world = worldTarget.position;
            Vector3 screen = camera.WorldToScreenPoint(world);
            if (screen.z < 0f)
            {
                return false;
            }

            screenPoint = new Vector2(screen.x, screen.y);
            return true;
        }

        private static Transform ResolveWorldTarget(int step)
        {
            switch (step)
            {
                case 4:
                case 6:
                    FarmPlotWorldInteract plot = Object.FindFirstObjectByType<FarmPlotWorldInteract>(FindObjectsInactive.Exclude);
                    return plot != null ? plot.transform : null;
                case 8:
                    DungeonGate gate = Object.FindFirstObjectByType<DungeonGate>(FindObjectsInactive.Exclude);
                    return gate != null ? gate.transform : null;
                case 9:
                    NpcShopMerchantNpc shop = Object.FindFirstObjectByType<NpcShopMerchantNpc>(FindObjectsInactive.Exclude);
                    return shop != null ? shop.transform : null;
                default:
                    return null;
            }
        }
    }
}
