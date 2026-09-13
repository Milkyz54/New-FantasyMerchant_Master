using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>Suppresses duplicate E/G panel opens from multiple Ape interact handlers in one frame.</summary>
    public static class LoanSharkApeInteractFlowGateBridge
    {
        private const float DuplicateWindowSeconds = 0.4f;
        private static float lastInteractUnscaledTime = -10f;

        public static bool TryEnterInteract()
        {
            float now = Time.unscaledTime;
            if (now - lastInteractUnscaledTime < DuplicateWindowSeconds)
            {
                return false;
            }

            lastInteractUnscaledTime = now;
            return true;
        }

        public static void ResetForTests()
        {
            lastInteractUnscaledTime = -10f;
        }
    }
}
