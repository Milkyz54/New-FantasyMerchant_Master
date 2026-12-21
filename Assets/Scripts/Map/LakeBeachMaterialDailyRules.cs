using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>
    /// A shell or a starfish on the beach is there once a day. It was laid out again on every scene load, so walking
    /// out of the lake and back in paid a starfish and two shells each time. Kept in the same store as an emptied rock.
    /// </summary>
    public static class LakeBeachMaterialDailyRules
    {
        public static bool WasTakenToday(string sceneName, Vector3 worldPosition) =>
            WasTakenOnDay(sceneName, worldPosition, Today());

        public static bool WasTakenOnDay(string sceneName, Vector3 worldPosition, int day) =>
            FarmGatherDepletionStore.TryGetDepletedDay(sceneName, worldPosition, out int takenOn) && takenOn == day;

        public static void MarkTaken(string sceneName, Vector3 worldPosition) =>
            MarkTakenOnDay(sceneName, worldPosition, Today());

        public static void MarkTakenOnDay(string sceneName, Vector3 worldPosition, int day) =>
            FarmGatherDepletionStore.MarkDepleted(sceneName, worldPosition, day);

        private static int Today()
        {
            DailyCycleSystem cycle = DailyCycleSystem.Instance;
            return cycle != null ? cycle.TotalDaysElapsed : 0;
        }
    }
}
