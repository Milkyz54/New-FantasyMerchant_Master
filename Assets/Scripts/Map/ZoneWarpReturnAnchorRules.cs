using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>
    /// Where the hero should stand after coming back out of a warp. The nav contexts remember the exact
    /// spot the hero left from, but they are cleared on the way out, so any entry that did not go through
    /// the door — loading a save inside a shop, a scene loaded directly — left the return position at
    /// <c>Vector3.zero</c> and dropped the hero at the middle of the map instead of at the door they used.
    /// Falling back to the door itself keeps the rule the player expects: you come out where you went in.
    /// </summary>
    public static class ZoneWarpReturnAnchorRules
    {
        /// <summary>
        /// Far enough in front of the door that the hero is clear of its trigger — landing inside it would
        /// re-open the shop they just walked out of.
        /// </summary>
        public const float StandingOffset = 1.5f;

        /// <summary>Top-down layout: doors are entered from below, so "in front" is downward.</summary>
        public static Vector3 ResolveStandingSpot(Vector3 doorWorldPosition)
        {
            return new Vector3(doorWorldPosition.x, doorWorldPosition.y - StandingOffset, 0f);
        }

        /// <summary>
        /// A remembered return position only counts when it is a real spot. Exactly zero is the "never
        /// set" value, not somewhere the hero ever stood.
        /// </summary>
        public static bool IsUsableReturn(bool hasReturn, Vector3 candidate)
        {
            if (!hasReturn)
            {
                return false;
            }

            return candidate.sqrMagnitude > 0.0001f;
        }
    }
}
