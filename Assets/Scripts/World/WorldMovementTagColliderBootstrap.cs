using FantasyMerchant.Farm;
using FantasyMerchant.Map;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.World
{
    /// <summary>§NC STEP 1–7 — apply Tags to scene objects after colliders exist.</summary>
    public static class WorldMovementTagColliderBootstrap
    {
        public static void ApplyAllTagsInActiveScene()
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
                    Transform t = all[i];
                    if (t == null)
                    {
                        continue;
                    }

                    string tag = WorldMovementTagApplyRules.ResolveTag(t.gameObject);
                    if (string.IsNullOrEmpty(tag))
                    {
                        continue;
                    }

                    WorldMovementTagApplyRules.TrySetTag(t.gameObject, tag);
                    WorldMovementTagApplyRules.ApplyColliderPolicy(t.gameObject, tag);
                }
            }

            TagPerimeterAndPenWalls();
            EnsureWarpGatesStayWalkable();
        }

        private static void EnsureWarpGatesStayWalkable()
        {
            ReinforceWarpGate<ForestZoneWarp>();
            ReinforceWarpGate<CommerceHubWarp>();
            ReinforceWarpGate<DungeonGate>();
            ReinforceWarpGate<ForestLakeZoneEntryWarp>();
            ReinforceWarpGate<LakeForestExitWarp>();
        }

        private static void ReinforceWarpGate<T>() where T : Component
        {
            T[] gates = Object.FindObjectsByType<T>(FindObjectsSortMode.None);
            for (int i = 0; i < gates.Length; i++)
            {
                T gate = gates[i];
                if (gate == null)
                {
                    continue;
                }

                ReinforceWarpGateObject(gate.gameObject);
            }
        }

        private static void ReinforceWarpGateObject(GameObject go)
        {
            if (go == null || !WorldMovementWarpWalkableRules.IsWarpWalkableObject(go))
            {
                return;
            }

            WorldMovementTagApplyRules.TrySetTag(go, WorldMovementTagDefinitions.Trigger);
            WorldMovementTagApplyRules.ApplyColliderPolicy(go, WorldMovementTagDefinitions.Trigger);

            Transform blockChild = go.transform.Find("MovementBlockCollider");
            if (blockChild != null)
            {
                Object.Destroy(blockChild.gameObject);
            }
        }

        private static void TagPerimeterAndPenWalls()
        {
            GameObject boundary = GameObject.Find(WorldMovementPlayAreaBoundsRules.GetBoundaryRootName());
            if (boundary != null)
            {
                TagHierarchySolid(boundary.transform);
            }

            LivestockPenWorldSlotsController[] pens =
                Object.FindObjectsByType<LivestockPenWorldSlotsController>(FindObjectsSortMode.None);
            for (int i = 0; i < pens.Length; i++)
            {
                if (pens[i] == null)
                {
                    continue;
                }

                Transform penBoundary = pens[i].transform.Find("PenMovementBoundary");
                if (penBoundary != null)
                {
                    TagHierarchySolid(penBoundary);
                }
            }
        }

        private static void TagHierarchySolid(Transform root)
        {
            if (root == null)
            {
                return;
            }

            WorldMovementTagApplyRules.TrySetTag(root.gameObject, WorldMovementTagDefinitions.Solid);
            WorldMovementTagApplyRules.ApplyColliderPolicy(root.gameObject, WorldMovementTagDefinitions.Solid);
            for (int c = 0; c < root.childCount; c++)
            {
                Transform child = root.GetChild(c);
                WorldMovementTagApplyRules.TrySetTag(child.gameObject, WorldMovementTagDefinitions.Solid);
                WorldMovementTagApplyRules.ApplyColliderPolicy(child.gameObject, WorldMovementTagDefinitions.Solid);
            }
        }
    }
}
