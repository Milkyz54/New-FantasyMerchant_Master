using FantasyMerchant.City;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Farm;
using FantasyMerchant.House;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.World
{
    /// <summary>
    /// §NC coverage — backs player-placed buildings ("Placed_*" markers) with a solid so structures in the
    /// commercial zone stop the hero. Markers are created and replaced at runtime (place, resync, load),
    /// which the one-shot collider bootstrap cannot follow, so the scan is gated on the placement count
    /// from <see cref="BuildingSystem"/> — a cheap probe that only pays for a full pass when something was
    /// actually built. Markers that are still too small to see keep no solid; see
    /// <see cref="WorldMovementPlacedBuildingObstacleRules"/> for why the size is what decides.
    /// </summary>
    [DisallowMultipleComponent]
    internal sealed class WorldMovementPlacedBuildingSolidHost : MonoBehaviour
    {
        private const string SolidChildName = "MovementBlockCollider";
        private const float RescanInterval = 1.5f;

        private int lastPlacementCount = -1;
        private int lastSceneHandle;
        private float nextScanTime;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            if (!WorldMovementBlockingScenePolicyRules.ShouldApplyOpenWorldBlocking())
            {
                return;
            }

            if (FindFirstObjectByType<WorldMovementPlacedBuildingSolidHost>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            var go = new GameObject(nameof(WorldMovementPlacedBuildingSolidHost));
            DontDestroyOnLoad(go);
            go.AddComponent<WorldMovementPlacedBuildingSolidHost>();
        }

        private void Update()
        {
            if (!WorldMovementBlockingScenePolicyRules.ShouldApplyOpenWorldBlocking())
            {
                return;
            }

            if (Time.unscaledTime < nextScanTime)
            {
                return;
            }

            nextScanTime = Time.unscaledTime + RescanInterval;
            ForgetCountOnSceneChange();

            int placementCount = CountPlacements();
            if (placementCount <= 0 || placementCount == lastPlacementCount)
            {
                return;
            }

            lastPlacementCount = placementCount;
            EnsureMarkerSolids();
            WorldMovementPhysicsSyncRules.SyncBeforeBlockingQuery();
        }

        /// <summary>Markers are rebuilt per scene, so the previous count must not suppress the new one.</summary>
        private void ForgetCountOnSceneChange()
        {
            Scene scene = SceneManager.GetActiveScene();
            int handle = scene.IsValid() ? scene.handle : 0;
            if (handle == lastSceneHandle)
            {
                return;
            }

            lastSceneHandle = handle;
            lastPlacementCount = -1;
        }

        /// <summary>
        /// Two independent systems spawn "Placed_*" objects: <see cref="BuildingSystem"/> for world
        /// buildings and <see cref="HouseDecorationSystem"/> for furniture inside the house. Both have to
        /// feed the gate, otherwise redecorating never triggers a scan and the new wardrobe stays
        /// walk-through.
        /// </summary>
        private static int CountPlacements()
        {
            int total = 0;

            BuildingSystem buildings = BuildingSystem.Instance;
            if (buildings != null)
            {
                total += buildings.GetPlacedBuildings().Count;
            }

            HouseDecorationSystem decorations = HouseDecorationSystem.Instance;
            if (decorations != null)
            {
                total += decorations.GetPlacedItems().Count;
            }

            return total;
        }

        private static void EnsureMarkerSolids()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (!scene.IsValid())
            {
                return;
            }

            GameObject[] roots = scene.GetRootGameObjects();
            for (int r = 0; r < roots.Length; r++)
            {
                Transform[] all = roots[r].GetComponentsInChildren<Transform>(true);
                for (int i = 0; i < all.Length; i++)
                {
                    TryEnsureSolid(all[i]);
                }
            }
        }

        private static void TryEnsureSolid(Transform t)
        {
            if (t == null || !WorldMovementPlacedBuildingObstacleRules.IsPlacedMarkerName(t.name))
            {
                return;
            }

            // Doors and warp pads must stay walkable: the tag pass strips MovementBlockCollider off them
            // every sweep, so adding one here would only start a create/destroy tug of war.
            if (WorldMovementWarpWalkableRules.IsWarpWalkableObject(t.gameObject))
            {
                return;
            }

            SpriteRenderer sr = t.GetComponent<SpriteRenderer>();
            if (sr == null || sr.sprite == null)
            {
                return;
            }

            Vector2 visibleWorldSize = sr.bounds.size;
            if (!WorldMovementPlacedBuildingObstacleRules.ShouldBlockMarker(
                    t.name,
                    visibleWorldSize,
                    IsWalkableByDesign(t)))
            {
                return;
            }

            if (t.Find(SolidChildName) != null)
            {
                return;
            }

            var child = new GameObject(SolidChildName);
            child.transform.SetParent(t, false);
            child.transform.localPosition = Vector3.zero;

            BoxCollider2D box = child.AddComponent<BoxCollider2D>();
            box.isTrigger = false;
            box.size = ToLocalSize(
                WorldMovementPlacedBuildingObstacleRules.ResolveSolidWorldSize(visibleWorldSize),
                t.lossyScale);
            DungeonFloorLayoutPhysics.ApplyGroundLayer(child);
            child.AddComponent<WorldMovementBlockingColliderMarker>();
            WorldMovementTagApplyRules.TrySetTag(child, WorldMovementTagDefinitions.Solid);
        }

        /// <summary>Pens fence themselves and farm plots are worked from on top — both must stay walkable.</summary>
        private static bool IsWalkableByDesign(Transform t)
        {
            return t.GetComponent<LivestockPenWorldSlotsController>() != null
                || t.GetComponent<FarmPlotWorldInteract>() != null;
        }

        private static Vector2 ToLocalSize(Vector2 worldSize, Vector3 lossyScale)
        {
            float sx = Mathf.Approximately(lossyScale.x, 0f) ? 1f : Mathf.Abs(lossyScale.x);
            float sy = Mathf.Approximately(lossyScale.y, 0f) ? 1f : Mathf.Abs(lossyScale.y);
            return new Vector2(worldSize.x / sx, worldSize.y / sy);
        }
    }
}
