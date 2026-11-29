namespace FantasyMerchant.Combat.BossRaid
{
    public static class BossRaidDailyLootTracker
    {
        private static int dailyHeartDrops;
        private static int dailyGoldDrops;

        /// <summary>
        /// Without this, the counts survive between play sessions whenever Enter Play Mode Options
        /// has domain reload turned off: a heart won in one session was still reported as today's
        /// loot on the first day of the next one. Every other daily tracker in the project clears
        /// itself here.
        /// </summary>
        [UnityEngine.RuntimeInitializeOnLoadMethod(
            UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetForPlayMode()
        {
            ResetDay();
        }

        public static void RecordDrop(bool heartDropped, int goldDropped)
        {
            if (heartDropped)
            {
                dailyHeartDrops += 1;
            }

            if (goldDropped > 0)
            {
                dailyGoldDrops += goldDropped;
            }
        }

        public static int DailyHeartDrops => dailyHeartDrops;
        public static int DailyGoldDrops => dailyGoldDrops;

        public static void ResetDay()
        {
            dailyHeartDrops = 0;
            dailyGoldDrops = 0;
        }
    }
}
