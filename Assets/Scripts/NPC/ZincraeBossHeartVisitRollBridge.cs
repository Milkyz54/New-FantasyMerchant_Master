namespace FantasyMerchant.NPC
{
    /// <summary>Tracks BossHeart gacha rolls for the current Zincrae encounter (§HS11).</summary>
    public static class ZincraeBossHeartVisitRollBridge
    {
        private static int rollsUsedThisVisit;
        private static bool zincraeVisitActive;

        public static bool IsZincraeVisitActive => zincraeVisitActive;

        public static int RollsUsedThisVisit => rollsUsedThisVisit;

        public static int RollsRemainingThisVisit =>
            zincraeVisitActive
                ? System.Math.Max(0, ZincraeBossHeartGachaRules.GetMaxRollsPerVisit() - rollsUsedThisVisit)
                : 0;

        public static bool CanAttemptRoll =>
            zincraeVisitActive
            && rollsUsedThisVisit < ZincraeBossHeartGachaRules.GetMaxRollsPerVisit();

        public static bool HasUsedAllRollsThisVisit =>
            zincraeVisitActive
            && rollsUsedThisVisit >= ZincraeBossHeartGachaRules.GetMaxRollsPerVisit();

        public static void BeginZincraeVisit(bool resetRollCount = true)
        {
            if (zincraeVisitActive && !resetRollCount)
            {
                return;
            }

            zincraeVisitActive = true;
            if (resetRollCount)
            {
                rollsUsedThisVisit = 0;
            }
        }

        public static void RestoreZincraeVisit(int rollsUsed)
        {
            zincraeVisitActive = true;
            rollsUsedThisVisit = System.Math.Max(0, rollsUsed);
        }

        public static void EndZincraeVisit()
        {
            zincraeVisitActive = false;
            rollsUsedThisVisit = 0;
        }

        public static void RecordRollAttempt()
        {
            if (!zincraeVisitActive)
            {
                return;
            }

            rollsUsedThisVisit++;
        }

        public static void ResetForTests()
        {
            EndZincraeVisit();
        }
    }
}
