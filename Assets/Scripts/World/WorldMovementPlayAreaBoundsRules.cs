using FantasyMerchant.Map;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.World
{
    /// <summary>§NC-A — play-area AABB when scene has no solid perimeter colliders yet.</summary>
    public static class WorldMovementPlayAreaBoundsRules
    {
        private const string BoundaryRootName = "WorldMovementBoundary";

        public static bool TryGetPlayAreaBounds(out Bounds bounds)
        {
            bounds = default;
            if (!WorldMovementBlockingScenePolicyRules.ShouldApplyOpenWorldBlocking())
            {
                return false;
            }

            Scene scene = SceneManager.GetActiveScene();
            if (!scene.IsValid())
            {
                return false;
            }

            string sceneName = scene.name;
            if (string.Equals(sceneName, ForestNavContext.ForestSceneName, System.StringComparison.OrdinalIgnoreCase)
                || string.Equals(sceneName, LakeNavContext.LakeSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return TryGetForestTrailBounds(out bounds);
            }

            if (string.Equals(sceneName, CityNavContext.CityIndoorSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return TryGetCityIndoorBounds(out bounds);
            }

            if (string.Equals(sceneName, CityNavContext.MainSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return TryGetMainBounds(out bounds);
            }

            if (string.Equals(sceneName, Sea.SeaNow.Scene, System.StringComparison.OrdinalIgnoreCase))
            {
                bounds = Sea.SeaBoat.Room;
                return true;
            }

            if (string.Equals(sceneName, Pearlmere.PearlCity.Scene, System.StringComparison.OrdinalIgnoreCase))
            {
                bounds = Pearlmere.PearlMap.PlayArea;
                return true;
            }

            if (string.Equals(sceneName, Plumhollow.PlumTown.Scene, System.StringComparison.OrdinalIgnoreCase))
            {
                bounds = Plumhollow.PlumMap.PlayArea;
                return true;
            }

            if (ShopInteriorRegistry.TryGetBySceneName(sceneName, out ShopInteriorDef interior))
            {
                // The room is centred on ShopInteriorRoot, not on PlayerSpawn — see ShopInteriorPlayAreaRules.
                bounds = ShopInteriorPlayAreaRules.BuildBoundsForInterior(interior);
                return true;
            }

            return false;
        }

        public static bool IsOutsidePlayArea(Vector2 worldPosition, float bodyRadius)
        {
            if (!TryGetPlayAreaBounds(out Bounds bounds))
            {
                return false;
            }

            return IsOutsidePlayAreaForBounds(worldPosition, bodyRadius, bounds);
        }

        public static bool IsOutsidePlayAreaForBounds(Vector2 worldPosition, float bodyRadius, Bounds bounds)
        {
            Vector3 min = bounds.min + new Vector3(bodyRadius, bodyRadius, 0f);
            Vector3 max = bounds.max - new Vector3(bodyRadius, bodyRadius, 0f);
            return worldPosition.x < min.x
                || worldPosition.x > max.x
                || worldPosition.y < min.y
                || worldPosition.y > max.y;
        }

        public static bool HasBoundaryRoot()
        {
            return GameObject.Find(BoundaryRootName) != null;
        }

        public static string GetBoundaryRootName() => BoundaryRootName;

        private static bool TryGetForestTrailBounds(out Bounds bounds)
        {
            bounds = default;
            Transform root = GameObject.Find("ForestRoot")?.transform;
            if (root == null)
            {
                return false;
            }

            Transform trail = root.Find("ForestTrail");
            if (trail == null)
            {
                return false;
            }

            bounds = BuildBoundsFromTransform(trail);
            return bounds.size.x > 0.1f && bounds.size.y > 0.1f;
        }

        private static bool TryGetCityIndoorBounds(out Bounds bounds)
        {
            bounds = default;
            Transform zone = GameObject.Find(CityIndoorCommercialZoneLayoutRules.ZoneRootName)?.transform;
            if (zone != null)
            {
                Transform ground = zone.Find("CommercialZone_Ground");
                if (ground != null)
                {
                    bounds = BuildBoundsFromTransform(ground);
                    return true;
                }

                bounds = BuildBoundsFromTransform(zone);
                Vector3 scale = Vector3.Scale(
                    CityIndoorCommercialZoneLayoutRules.ZoneScale,
                    zone.lossyScale);
                bounds.extents = new Vector3(scale.x * 0.5f, scale.y * 0.5f, 0.5f);
                return true;
            }

            Transform floor = GameObject.Find("CityIndoorRoot")?.transform.Find("CityFloor");
            if (floor != null)
            {
                bounds = BuildBoundsFromTransform(floor);
                return true;
            }

            bounds = new Bounds(
                CityIndoorCommercialZoneLayoutRules.ZoneCenter,
                CityIndoorCommercialZoneLayoutRules.ZoneScale);
            return true;
        }

        private static bool TryGetMainBounds(out Bounds bounds)
        {
            if (WorldMovementHouseInteriorScopeRules.TryGetInteriorBounds(out bounds))
            {
                return true;
            }

            GameObject ground = GameObject.Find("Ground");
            if (ground != null)
            {
                bounds = WorldMovementTransformBoundsRules.BuildWorldBounds(ground.transform);
                return true;
            }

            bounds = WorldMovementMainPlayAreaLayoutRules.DefaultPlayBounds;
            return true;
        }

        private static Bounds BuildBoundsFromTransform(Transform t)
        {
            return WorldMovementTransformBoundsRules.BuildWorldBounds(t);
        }
    }
}
