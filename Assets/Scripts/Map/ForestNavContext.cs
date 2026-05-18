using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>Return position on Main when leaving <see cref="ForestSceneName"/>.</summary>
    public static class ForestNavContext
    {
        public const string ForestSceneName = "ForestZone";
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
