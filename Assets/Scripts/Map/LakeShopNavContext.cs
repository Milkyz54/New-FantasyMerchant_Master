using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>Return position on LakeZone when leaving Noland shop interior (§L10.1).</summary>
    public static class LakeShopNavContext
    {
        public const string NolandInteriorSceneName = "ShopInterior_Fishing";

        public static Vector3 LakeReturnWorldPosition { get; private set; }
        public static bool IsFromLake { get; private set; }

        public static void SetEnteringFromLake(Vector3 lakeReturnWorld)
        {
            lakeReturnWorld.z = 0f;
            LakeReturnWorldPosition = lakeReturnWorld;
            IsFromLake = true;
        }

        public static void Clear()
        {
            IsFromLake = false;
            LakeReturnWorldPosition = Vector3.zero;
        }
    }
}
