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

            // Most of a zone is scenery without a single script: one look tells, instead of one for every kind of warp.
            if (go.TryGetComponent<MonoBehaviour>(out _)
                && (go.TryGetComponent<CommerceHubWarp>(out _)
                    || go.TryGetComponent<ForestZoneWarp>(out _)
                    || go.TryGetComponent<ForestLakeZoneEntryWarp>(out _)
                    || go.TryGetComponent<LakeForestExitWarp>(out _)
                    || go.TryGetComponent<DungeonGate>(out _)
                    || go.TryGetComponent<LivestockBarnEntrance>(out _)
                    || go.TryGetComponent<ShopInteriorDoor>(out _)
                    || go.TryGetComponent<CityExitPortal>(out _)
                    || go.TryGetComponent<ForestExitPortal>(out _)
                    || go.TryGetComponent<LakeNolandShopEntryDoor>(out _)
                    || go.TryGetComponent<LakeNolandShopExitPortal>(out _)))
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
