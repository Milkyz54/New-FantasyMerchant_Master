using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Map;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Fishing
{
    /// <summary>§L10.5 — ใช้อาหารปลาจาก [I] โปรยลงน้ำ Lake.</summary>
    public static class LakeFishFoodScatterBridge
    {
        public static bool TryScatterFromInventory(string itemId)
        {
            if (!LakeFishFoodUseRules.IsFishFood(itemId))
            {
                return false;
            }

            if (!LakeFishFoodUseRules.IsLakeZoneActive())
            {
                UIManager.Instance?.ShowPrompt("Fish food can only be used in Lake Zone");
                return false;
            }

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                return false;
            }

            Vector3 playerPos = player.transform.position;
            playerPos.z = 0f;
            if (!LakeFishFoodUseRules.IsWorldPositionOverLakeWater(playerPos))
            {
                UIManager.Instance?.ShowPrompt("Walk to the shore or bridge before scattering fish food");
                return false;
            }

            InventorySystem inv = InventorySystem.Instance;
            if (inv == null || inv.GetCount(itemId) < 1)
            {
                return false;
            }

            if (!inv.RemoveItem(itemId, 1))
            {
                return false;
            }

            Vector3 splashTarget = ResolveSplashTarget(playerPos);
            bool special = string.Equals(itemId, LakeFishFoodUseRules.FishFoodSpecialId, System.StringComparison.OrdinalIgnoreCase);
            LakeFishFoodScatterVisualHost.Play(playerPos + new Vector3(0f, 0.4f, 0f), splashTarget, special);
            UIManager.Instance?.ShowPrompt(special ? "Scattered special fish food into the water" : "Scattered fish food into the water");
            return true;
        }

        private const float ThrowReach = 2.5f;

        private static Vector3 ResolveSplashTarget(Vector3 nearPlayer)
        {
            Transform root = GameObject.Find("ForestRoot")?.transform;
            if (root == null)
            {
                return nearPlayer + new Vector3(0f, -1f, 0f);
            }

            Transform sea = root.Find("SeaZone");
            if (sea == null)
            {
                return nearPlayer + new Vector3(0f, -1f, 0f);
            }

            Vector3 seaWorld = root.TransformPoint(sea.localPosition);
            seaWorld.z = 0f;
            return new Vector3(nearPlayer.x, Mathf.Clamp(seaWorld.y, nearPlayer.y - ThrowReach, nearPlayer.y + ThrowReach), 0f);
        }
    }
}
