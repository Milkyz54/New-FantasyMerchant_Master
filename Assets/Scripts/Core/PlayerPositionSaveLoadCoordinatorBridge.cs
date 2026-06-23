namespace FantasyMerchant.Core
{
    /// <summary>Coordinates save-load position restore so early and late paths do not fight.</summary>
    public static class PlayerPositionSaveLoadCoordinatorBridge
    {
        private static bool s_postSaveLoadScheduled;

        public static bool WasPostSaveLoadScheduled => s_postSaveLoadScheduled;

        public static void MarkPostSaveLoadScheduled()
        {
            s_postSaveLoadScheduled = true;
        }

        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetSession()
        {
            s_postSaveLoadScheduled = false;
        }

        public static void ResetForTests()
        {
            s_postSaveLoadScheduled = false;
        }
    }
}
