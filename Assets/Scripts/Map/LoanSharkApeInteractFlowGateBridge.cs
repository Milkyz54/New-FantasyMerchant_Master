using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>Suppresses duplicate E/G panel opens from multiple Ape interact handlers in one frame.</summary>
    public static class LoanSharkApeInteractFlowGateBridge
    {
        private const float DuplicateWindowSeconds = 0.4f;
        private static float lastInteractUnscaledTime = -10f;

        /// <summary>
        /// Domain reload is off in this project, so this static survives leaving play mode while
        /// Time.unscaledTime restarts at zero. A session that talked to the Ape at, say, t=300 left
        /// 300 behind, and in the next session every interact was read as a duplicate until the clock
        /// climbed past it again — the prompt appeared and E did nothing.
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            lastInteractUnscaledTime = -10f;
        }

        /// <summary>
        /// Only a gap shorter than the window counts as a duplicate. Time running backwards is a
        /// clock that restarted, not a second keypress, so it must not suppress anything.
        /// </summary>
        public static bool IsDuplicate(float now, float last, float windowSeconds)
        {
            float elapsed = now - last;
            return elapsed >= 0f && elapsed < windowSeconds;
        }

        public static bool TryEnterInteract()
        {
            float now = Time.unscaledTime;
            if (IsDuplicate(now, lastInteractUnscaledTime, DuplicateWindowSeconds))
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
