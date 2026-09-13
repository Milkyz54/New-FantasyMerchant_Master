using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>Carries which pen the player entered from Main and where to return on exit.</summary>
    public static class BarnNavContext
    {
        public const string BarnSceneName = "Barn";
        public const string MainSceneName = "Main";

        public static string ActivePenInstanceGuid = string.Empty;

        public static Vector3 MainReturnWorldPosition;

        public static bool HasActivePen =>
            !string.IsNullOrWhiteSpace(ActivePenInstanceGuid);

        public static void SetEntering(string penInstanceGuid, Vector3 mainReturnWorld)
        {
            ActivePenInstanceGuid = string.IsNullOrWhiteSpace(penInstanceGuid)
                ? string.Empty
                : penInstanceGuid.Trim();
            mainReturnWorld.z = 0f;
            MainReturnWorldPosition = mainReturnWorld;
        }

        public static void Clear()
        {
            ActivePenInstanceGuid = string.Empty;
            MainReturnWorldPosition = Vector3.zero;
        }
    }
}
