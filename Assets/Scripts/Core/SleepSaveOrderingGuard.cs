namespace FantasyMerchant.Core
{
    /// <summary>Lightweight sleep-cycle guard: day advance must precede the single main save.</summary>
    public static class SleepSaveOrderingGuard
    {
        private static bool dayAdvancedForSleep;
        private static bool mainSaveCompletedForSleep;

        public static bool DayAdvancedForSleep => dayAdvancedForSleep;
        public static bool MainSaveCompletedForSleep => mainSaveCompletedForSleep;

        public static void ResetSleepCycle()
        {
            dayAdvancedForSleep = false;
            mainSaveCompletedForSleep = false;
        }

        public static void NotifyDayAdvanced()
        {
            dayAdvancedForSleep = true;
            mainSaveCompletedForSleep = false;
        }

        public static bool TryBeginMainSave(out string blockReason)
        {
            if (!dayAdvancedForSleep)
            {
                blockReason = "Main save blocked: AdvanceDay has not run for this sleep cycle.";
                return false;
            }

            if (mainSaveCompletedForSleep)
            {
                blockReason = "Main save blocked: SaveGame already ran for this sleep cycle.";
                return false;
            }

            blockReason = null;
            return true;
        }

        public static void NotifyMainSaveCompleted()
        {
            mainSaveCompletedForSleep = true;
        }
    }
}
