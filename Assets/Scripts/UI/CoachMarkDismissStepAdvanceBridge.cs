namespace FantasyMerchant.UI
{
    /// <summary>§P2-A — runtime signals for dismiss-only CoachMark auto-advance.</summary>
    public static class CoachMarkDismissStepAdvanceBridge
    {
        private static bool s_npcShopOpenedForActiveStep;

        public static void ResetForStep(int step)
        {
            if (step != 2)
            {
                s_npcShopOpenedForActiveStep = false;
            }

            if (step != 7)
            {
                CoachMarkDismissStepAdvanceRules.ResetTransientState();
            }
        }

        public static void NotifyNpcShopOpened()
        {
            if (!CoachMarkSystem.IsRunning)
            {
                return;
            }

            int step = OnboardingSaveBridge.GetActiveCoachMarkStep();
            if (step != 2)
            {
                return;
            }

            s_npcShopOpenedForActiveStep = true;
            CoachMarkSystem.AdvanceFromGameplay(step);
        }

        public static void NotifyHeroBagSold()
        {
            if (!CoachMarkSystem.IsRunning)
            {
                return;
            }

            int step = OnboardingSaveBridge.GetActiveCoachMarkStep();
            if (!CoachMarkDismissStepAdvanceRules.ShouldAutoAdvanceOnHeroBagSell(step))
            {
                return;
            }

            CoachMarkSystem.AdvanceFromGameplay(step);
        }

        public static void TryPollAutoAdvance(int step)
        {
            if (!CoachMarkSystem.IsRunning)
            {
                return;
            }

            ResetForStep(step);
            int day = ProgressiveUIGatekeeperDayResolveBridge.GetCurrentDay();
            if (!CoachMarkDismissStepAdvanceRules.ShouldAutoAdvanceOnPoll(
                    step,
                    day,
                    s_npcShopOpenedForActiveStep))
            {
                return;
            }

            if (step == 2)
            {
                s_npcShopOpenedForActiveStep = false;
            }

            CoachMarkSystem.AdvanceFromGameplay(step);
        }
    }
}
