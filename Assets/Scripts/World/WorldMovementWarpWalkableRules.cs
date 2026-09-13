using FantasyMerchant.Farm;
using FantasyMerchant.Map;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>§NC — warp / portal triggers stay walkable; interact with E only.</summary>
    public static class WorldMovementWarpWalkableRules
    {
        public static bool IsWarpWalkableObject(GameObject go)
        {
            if (go == null)
            {
                return false;
            }

            if (go.GetComponent<CommerceHubWarp>() != null
                || go.GetComponent<ForestZoneWarp>() != null
                || go.GetComponent<ForestLakeZoneEntryWarp>() != null
                || go.GetComponent<LakeForestExitWarp>() != null
                || go.GetComponent<DungeonGate>() != null
                || go.GetComponent<LivestockBarnEntrance>() != null
                || go.GetComponent<ShopInteriorDoor>() != null
                || go.GetComponent<CityExitPortal>() != null
                || go.GetComponent<ForestExitPortal>() != null
                || go.GetComponent<LakeNolandShopEntryDoor>() != null
                || go.GetComponent<LakeNolandShopExitPortal>() != null)
            {
                return true;
            }

            string name = go.name;
            if (string.IsNullOrEmpty(name))
            {
                return false;
            }

            return name.Contains("Gate", System.StringComparison.OrdinalIgnoreCase)
                || name.Contains("Portal", System.StringComparison.OrdinalIgnoreCase)
                || name.Contains("Warp", System.StringComparison.OrdinalIgnoreCase)
                || name.Contains("ExitDoor", System.StringComparison.OrdinalIgnoreCase)
                || name.Contains("EntryDoor", System.StringComparison.OrdinalIgnoreCase);
        }
    }
}
