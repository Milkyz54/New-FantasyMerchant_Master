namespace FantasyMerchant.Combat.BossRaid
{
    public static class BossRaidDailyLootTracker
    {
        private static int dailyHeartDrops;
        private static int dailyGoldDrops;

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
