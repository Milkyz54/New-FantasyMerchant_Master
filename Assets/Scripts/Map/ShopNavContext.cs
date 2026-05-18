using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>Return position on CityIndoor when leaving a <c>ShopInterior_*</c> scene.</summary>
    public static class ShopNavContext
    {
        public static Vector3 CityReturnWorldPosition { get; private set; }

        public static bool HasReturn { get; private set; }

        public static void SetEntering(Vector3 cityReturnWorld)
        {
            cityReturnWorld.z = 0f;
            CityReturnWorldPosition = cityReturnWorld;
            HasReturn = true;
        }

        public static void Clear()
        {
            HasReturn = false;
            CityReturnWorldPosition = Vector3.zero;
        }
    }
}
