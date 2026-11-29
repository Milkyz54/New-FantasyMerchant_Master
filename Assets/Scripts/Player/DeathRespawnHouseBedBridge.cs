using FantasyMerchant.House;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Player
{
    /// <summary>
    /// Death respawn → inside the house, on the player's own bed.
    ///
    /// <c>DeathPenaltyHandler</c> looked for a <c>HouseSpawn</c>-tagged object, but that tag is not
    /// defined in the project, so the lookup always threw and fell back to <c>GameObject.Find("House")</c>
    /// — the house exterior on Main. The player woke up standing in the yard instead of in bed.
    ///
    /// This uses the house systems that already exist: enter the procedural interior through
    /// <see cref="HouseInteriorManager.TryEnterHouseFromDoor"/>, then place the player on the <c>Bed</c>
    /// object that <c>HouseInteriorManager</c> builds — the same object
    /// <c>HouseInteriorSleepWakeBridge</c> wakes the player on after sleeping.
    /// </summary>
    public static class DeathRespawnHouseBedBridge
    {
        public const string BedObjectName = "Bed";

        /// <summary>
        /// Puts the player in bed inside the house. Returns false when the house interior is not
        /// available, so the caller can keep its old fallback.
        /// </summary>
        /// <param name="mainWorldReturnPosition">Where the player stands on Main after leaving the house.</param>
        public static bool TryWakeOnOwnBed(Vector3 mainWorldReturnPosition)
        {
            HouseInteriorManager interior = HouseInteriorManager.Instance;
            if (interior == null)
            {
                return false;
            }

            if (!interior.IsInsideHouse && !interior.TryEnterHouseFromDoor(mainWorldReturnPosition))
            {
                return false;
            }

            if (!TryResolveBedWorldPosition(interior, out Vector3 wakePosition))
            {
                return false;
            }

            HouseInteriorPlayerPositionBridge.SnapPlayerToWorld(wakePosition);

            // SnapPlayerToWorld cancels the saved-position restore once, but
            // PlayerPositionPendingRestoreBridge re-arms it as soon as Main and the player are ready,
            // and that restore runs at order 1200 for 90 frames — which is what pulled the player back
            // out of the house. Hold the bed for the first frames so it cannot.
            FantasyMerchant.Map.ZoneWarpReturnLateApplyBridge.Schedule(
                SceneManager.GetActiveScene().name, string.Empty, wakePosition);
            return true;
        }

        /// <summary>The bed if the interior built one, else the interior's own spawn point.</summary>
        public static bool TryResolveBedWorldPosition(HouseInteriorManager interior, out Vector3 worldPosition)
        {
            GameObject bed = GameObject.Find(BedObjectName);
            if (bed != null)
            {
                worldPosition = bed.transform.position;
                return true;
            }

            if (interior != null && interior.TryGetInteriorSpawnWorldPosition(out worldPosition))
            {
                return true;
            }

            worldPosition = Vector3.zero;
            return false;
        }
    }
}
