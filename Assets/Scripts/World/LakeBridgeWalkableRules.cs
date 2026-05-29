using FantasyMerchant.Map;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>§NC-D — สะพานเดินได้ · น้ำ/ทะเลห้ามเดิน (logic ไม่แก้ scene).</summary>
    public static class LakeBridgeWalkableRules
    {
        public static bool BlocksHeroMovement(Vector3 worldPosition)
        {
            // Not gated on ShouldApplyOpenWorldBlocking: lake/sea layout rules stay testable and
            // NC pause only skips collider bootstrap + ResolveMovement; clamps already skip when NC off.

            if (!TryGetForestRoot(out Transform root))
            {
                return false;
            }

            Vector3 local = root.InverseTransformPoint(worldPosition);
            local.z = 0f;

            if (IsOnBridgePlankLocal(root, local))
            {
                return false;
            }

            if (IsInsideSeaZoneLocal(root, local))
            {
                return true;
            }

            if (WorldMovementBlockingScenePolicyRules.IsForestScene()
                && IsInsideForestWaterLocal(root, local))
            {
                return true;
            }

            return false;
        }

        public static bool IsOnBridgeAtWorld(Vector3 worldPosition)
        {
            if (!TryGetForestRoot(out Transform root))
            {
                return false;
            }

            Vector3 local = root.InverseTransformPoint(worldPosition);
            local.z = 0f;
            return IsOnBridgePlankLocal(root, local);
        }

        private static bool TryGetForestRoot(out Transform root)
        {
            root = GameObject.Find("ForestRoot")?.transform;
            return root != null;
        }

        private static bool IsInsideSeaZoneLocal(Transform root, Vector3 localPos)
        {
            Transform sea = root.Find("SeaZone");
            if (sea == null)
            {
                if (!WorldMovementBlockingScenePolicyRules.IsLakeBiomeScene())
                {
                    return false;
                }

                Vector3 center = LakeZoneBiomeLayoutRules.SeaZoneLocalPosition;
                Vector3 scale = LakeZoneBiomeLayoutRules.SeaZoneScale;
                return IsInsideAxisAlignedRect(localPos, center, scale);
            }

            Vector3 seaCenter = sea.localPosition;
            Vector3 seaScale = sea.localScale;
            return IsInsideAxisAlignedRect(localPos, seaCenter, seaScale);
        }

        private static bool IsInsideForestWaterLocal(Transform root, Vector3 localPos)
        {
            Transform water = root.Find("WaterZone");
            if (water == null || !water.gameObject.activeInHierarchy)
            {
                return false;
            }

            return IsInsideAxisAlignedRect(localPos, water.localPosition, water.localScale);
        }

        private static bool IsOnBridgePlankLocal(Transform root, Vector3 localPos)
        {
            Transform bridge = root.Find(LakeZoneContentLayoutRules.BridgeRootName);
            if (bridge == null)
            {
                return false;
            }

            Vector3[] planks = LakeZoneContentLayoutRules.BridgePlankLocalOffsets;
            Vector3 bridgePos = LakeZoneContentLayoutRules.BridgeRootLocalPosition;
            Vector3 scale = LakeZoneContentLayoutRules.BridgePlankScale;
            float halfW = scale.x * 0.5f + 0.35f;
            float halfH = scale.y * 0.5f + 0.35f;

            for (int i = 0; i < planks.Length; i++)
            {
                Vector3 p = bridgePos + planks[i];
                if (Mathf.Abs(localPos.x - p.x) <= halfW && Mathf.Abs(localPos.y - p.y) <= halfH)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsInsideAxisAlignedRect(Vector3 localPos, Vector3 center, Vector3 scale)
        {
            float halfW = scale.x * 0.5f;
            float halfH = scale.y * 0.5f;
            return localPos.x >= center.x - halfW
                && localPos.x <= center.x + halfW
                && localPos.y >= center.y - halfH
                && localPos.y <= center.y + halfH;
        }
    }
}
