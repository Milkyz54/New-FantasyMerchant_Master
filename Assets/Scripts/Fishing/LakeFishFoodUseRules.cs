using FantasyMerchant.Map;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Fishing
{
    /// <summary>§L10.5 — อาหารปลาโปรยลงน้ำใน LakeZone.</summary>
    public static class LakeFishFoodUseRules
    {
        public const string FishFoodCommonId = "NolandFishFoodCommon";
        public const string FishFoodSpecialId = "NolandFishFoodSpecial";

        public static bool IsFishFood(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            return string.Equals(itemId, FishFoodCommonId, System.StringComparison.OrdinalIgnoreCase)
                || string.Equals(itemId, FishFoodSpecialId, System.StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsLakeZoneActive()
        {
            Scene scene = SceneManager.GetActiveScene();
            return scene.IsValid()
                && string.Equals(scene.name, LakeNavContext.LakeSceneName, System.StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsWorldPositionOverLakeWater(Vector3 worldPosition)
        {
            Transform root = GameObject.Find("ForestRoot")?.transform;
            if (root == null)
            {
                return false;
            }

            Vector3 local = root.InverseTransformPoint(worldPosition);
            local.z = 0f;

            if (IsInsideSeaZoneLocal(root, local))
            {
                return true;
            }

            return IsOnFishingBridgeLocal(root, local);
        }

        private static bool IsInsideSeaZoneLocal(Transform root, Vector3 localPos)
        {
            Transform sea = root.Find("SeaZone");
            if (sea == null)
            {
                return false;
            }

            Vector3 center = sea.localPosition;
            Vector3 scale = sea.localScale;
            float halfW = scale.x * 0.5f;
            float halfH = scale.y * 0.5f;
            return localPos.x >= center.x - halfW
                && localPos.x <= center.x + halfW
                && localPos.y >= center.y - halfH
                && localPos.y <= center.y + halfH;
        }

        private static bool IsOnFishingBridgeLocal(Transform root, Vector3 localPos)
        {
            Transform bridge = root.Find(LakeZoneContentLayoutRules.BridgeRootName);
            if (bridge == null)
            {
                return false;
            }

            Vector3[] planks = LakeZoneContentLayoutRules.BridgePlankLocalOffsets;
            Vector3 bridgePos = LakeZoneContentLayoutRules.BridgeRootLocalPosition;
            Vector3 scale = LakeZoneContentLayoutRules.BridgePlankScale;
            float halfW = scale.x * 0.5f + 0.8f;
            float halfH = scale.y * 0.5f + 0.6f;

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
    }
}
