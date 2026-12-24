using FantasyMerchant.City;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Farm;
using FantasyMerchant.NPC;
using FantasyMerchant.Player;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>§NC — assign Solid / Trigger / FloorDeco / Bridge from components (not object names).</summary>
    public static class WorldMovementTagApplyRules
    {
        private static readonly System.Collections.Generic.List<Collider2D> Colliders = new();

        public static bool TrySetTag(GameObject go, string tagName)
        {
            if (go == null || string.IsNullOrWhiteSpace(tagName))
            {
                return false;
            }

            try
            {
                go.tag = tagName;
                return true;
            }
            catch (UnityException)
            {
                return false;
            }
        }

        public static string ResolveTag(GameObject go)
        {
            if (go == null)
            {
                return string.Empty;
            }

            // The player owns the "Player" tag. Never overwrite it with an NC tag: IsActorRoot
            // relies on CompareTag("Player"), and tag-based player lookups (FindGameObjectWithTag,
            // movement-bridge attach) break if the player is re-tagged "Solid". The player still
            // blocks/gets blocked through IsActorRoot, so no collision behaviour is lost.
            if (go.TryGetComponent<PlayerController>(out _))
            {
                return string.Empty;
            }

            if (WorldMovementWarpWalkableRules.IsWarpWalkableObject(go))
            {
                return WorldMovementTagDefinitions.Trigger;
            }

            if (IsFloorDeco(go))
            {
                return WorldMovementTagDefinitions.FloorDeco;
            }

            if (IsBridgeFloor(go))
            {
                return WorldMovementTagDefinitions.Bridge;
            }

            if (IsSolidObject(go))
            {
                return WorldMovementTagDefinitions.Solid;
            }

            return string.Empty;
        }

        public static void ApplyColliderPolicy(GameObject go, string tagName)
        {
            if (go == null || string.IsNullOrWhiteSpace(tagName))
            {
                return;
            }

            go.GetComponents(Colliders);
            for (int i = 0; i < Colliders.Count; i++)
            {
                Collider2D col = Colliders[i];
                if (col == null)
                {
                    continue;
                }

                if (tagName == WorldMovementTagDefinitions.Solid)
                {
                    if (go.name == "MovementBlockCollider" || !col.isTrigger)
                    {
                        col.isTrigger = false;
                    }
                }
                else if (tagName == WorldMovementTagDefinitions.Trigger)
                {
                    col.isTrigger = true;
                }
                else if (tagName == WorldMovementTagDefinitions.FloorDeco)
                {
                    col.isTrigger = true;
                }
            }
        }

        private static bool IsSolidObject(GameObject go)
        {
            if (go.CompareTag(WorldMovementTagDefinitions.Solid))
            {
                return true;
            }

            // Scenery has no script at all, and what follows but the names asks for scripts.
            bool scripted = go.TryGetComponent<MonoBehaviour>(out _);
            if (scripted && go.TryGetComponent<WorldMovementBlockingColliderMarker>(out _))
            {
                return true;
            }

            if (WorldMovementActorRootRules.IsActorRoot(go))
            {
                return true;
            }

            if (scripted && go.TryGetComponent<CityBuilding>(out CityBuilding cityBuilding))
            {
                return !string.Equals(
                    cityBuilding.BuildingId,
                    AnimalFarmSystem.LivestockPenBuildingId,
                    System.StringComparison.OrdinalIgnoreCase);
            }

            if (scripted && go.TryGetComponent<LivestockPenWorldSlotsController>(out _))
            {
                return false;
            }

            string name = go.name;
            if (name.StartsWith("Wall_", System.StringComparison.Ordinal)
                || name.StartsWith("PenWall_", System.StringComparison.Ordinal)
                || name.StartsWith("RoomBounds_", System.StringComparison.Ordinal)
                || name.StartsWith("BridgeRailing", System.StringComparison.Ordinal))
            {
                return true;
            }

            return false;
        }

        private static bool IsBridgeFloor(GameObject go)
        {
            string name = go.name;
            return name.Contains("BridgeFloor", System.StringComparison.Ordinal)
                || (name.Contains("BridgePlank", System.StringComparison.Ordinal)
                    && !name.Contains("Railing", System.StringComparison.Ordinal));
        }

        private static bool IsFloorDeco(GameObject go)
        {
            string name = go.name;
            if (name.Contains("FloorOutline", System.StringComparison.Ordinal)
                || name.Contains("ForestTrail", System.StringComparison.Ordinal)
                || name.Contains("CommercialZone_Ground", System.StringComparison.Ordinal)
                || name.Contains("CityFloor", System.StringComparison.Ordinal)
                || name.Equals("Ground", System.StringComparison.Ordinal)
                || name.Contains("FloorDeco", System.StringComparison.Ordinal))
            {
                return true;
            }

            return go.TryGetComponent<SpriteRenderer>(out _)
                && !go.TryGetComponent<Collider2D>(out _)
                && !go.TryGetComponent<WorldMovementBlockingColliderMarker>(out _)
                && !WorldMovementActorRootRules.IsActorRoot(go);
        }
    }
}
