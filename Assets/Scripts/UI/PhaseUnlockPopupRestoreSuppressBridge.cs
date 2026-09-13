namespace FantasyMerchant.UI
{
    /// <summary>§P2-C — suppress phase popup while utility registry restores from save.</summary>
    public static class PhaseUnlockPopupRestoreSuppressBridge
    {
        private static int s_depth;

        public static bool IsSuppressed => s_depth > 0;

        public static void Enter() => s_depth++;

        public static void Exit()
        {
            if (s_depth > 0)
            {
                s_depth--;
            }
        }

        public static void ResetForTests() => s_depth = 0;
    }
}
