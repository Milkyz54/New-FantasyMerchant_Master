namespace FantasyMerchant.Farm
{
    /// <summary>
    /// Tracks which calendar day last ran a wild-mushroom spawn batch (even if all were collected).
    /// Prevents duplicate same-day spawns and post-load catch-up rerolls.
    /// </summary>
    public static class WildMushroomPersistenceBridge
    {
        private static int lastSpawnDay;

        public static int LastSpawnDay => lastSpawnDay;

        public static bool WasSpawnCompletedForDay(int currentDay) =>
            currentDay > 0 && lastSpawnDay == currentDay;

        public static bool TryBeginSpawnBatch(int currentDay)
        {
            if (currentDay <= 0 || WasSpawnCompletedForDay(currentDay))
            {
                return false;
            }

            return true;
        }

        public static void MarkSpawnBatchComplete(int currentDay)
        {
            if (currentDay > 0)
            {
                lastSpawnDay = currentDay;
            }
        }

        public static void RestoreLastSpawnDay(int savedLastSpawnDay)
        {
            lastSpawnDay = savedLastSpawnDay > 0 ? savedLastSpawnDay : 0;
        }

        public static void ResetForTests()
        {
            lastSpawnDay = 0;
        }
    }
}
