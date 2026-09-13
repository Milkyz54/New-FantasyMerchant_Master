using FantasyMerchant.Player;
using UnityEngine;

namespace FantasyMerchant.House
{
    /// <summary>
    /// Procedural interior lives at Y≈420; main-world play stays near Y=0.
    /// If <see cref="HouseInteriorManager.IsInsideHouse"/> is true while the player is on the main plane,
    /// door interact must not fall through to outdoor <c>SleepPanel</c>.
    /// </summary>
    public static class HouseInteriorStaleStateRules
    {
        public const float MainWorldMaxY = 200f;

        public static bool IsOnMainWorldPlane(Vector3 worldPosition) => worldPosition.y < MainWorldMaxY;

        /// <summary>
        /// Clears a stale inside-house flag when the player is on the main world plane.
        /// </summary>
        public static bool TryClearStaleOutsideInterior(HouseInteriorManager interior)
        {
            if (interior == null || !interior.IsInsideHouse)
            {
                return false;
            }

            PlayerStats player = HouseInteriorActivePlayerResolver.Resolve();
            if (player == null || !IsOnMainWorldPlane(player.transform.position))
            {
                return false;
            }

            interior.ExitHouse();
            return true;
        }
    }
}
