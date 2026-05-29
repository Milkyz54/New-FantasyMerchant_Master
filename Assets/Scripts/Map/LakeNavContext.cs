using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>Lake Zone scene id — §L8 navigation (Build Settings + triggers).</summary>
    public static class LakeNavContext
    {
        public const string LakeSceneName = "LakeZone";
        public const string LakeScenePath = "Assets/Scenes/LakeZone.unity";

        public static Vector3 ForestReturnWorldPosition { get; private set; }

        public static void SetEnteringFromForest(Vector3 forestReturnWorld)
        {
            forestReturnWorld.z = 0f;
            ForestReturnWorldPosition = forestReturnWorld;
        }

        public static void Clear()
        {
            ForestReturnWorldPosition = Vector3.zero;
        }
    }
}
