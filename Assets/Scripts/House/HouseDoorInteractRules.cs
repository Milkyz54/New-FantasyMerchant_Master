using FantasyMerchant.Player;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.House
{
    /// <summary>Outdoor house door: enter interior or outdoor sleep — never a no-op when RB/camera desynced.</summary>
    public static class HouseDoorInteractRules
    {
        public static bool TryInteractAtDoor(
            HouseInteriorManager interior,
            SleepPanel sleepPanel,
            Vector3 doorReturnPosition)
        {
            if (interior == null)
            {
                return false;
            }

            HouseInteriorStaleStateRules.TryClearStaleOutsideInterior(interior);

            if (interior.IsInsideHouse)
            {
                if (IsPlayerOnMainWorldPlane())
                {
                    interior.ExitHouse();
                }
                else
                {
                    sleepPanel?.Hide();
                    return true;
                }
            }

            if (interior.TryEnterHouseFromDoor(doorReturnPosition))
            {
                sleepPanel?.Hide();
                return true;
            }

            return false;
        }

        private static bool IsPlayerOnMainWorldPlane()
        {
            PlayerStats player = HouseInteriorActivePlayerResolver.Resolve();
            return player != null &&
                   HouseInteriorStaleStateRules.IsOnMainWorldPlane(player.transform.position);
        }
    }
}
