using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>Return position on Main when leaving <see cref="CityIndoorSceneName"/>.</summary>
    public static class CityNavContext
    {
        public const string CityIndoorSceneName = "CityIndoor";
        public const string MainSceneName = "Main";

        public static Vector3 MainReturnWorldPosition { get; private set; }

        public static void SetEntering(Vector3 mainReturnWorld)
        {
            mainReturnWorld.z = 0f;
            MainReturnWorldPosition = mainReturnWorld;
        }

        public static void Clear()
        {
            MainReturnWorldPosition = Vector3.zero;
        }
    }
}
