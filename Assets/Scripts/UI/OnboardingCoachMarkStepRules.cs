namespace FantasyMerchant.UI
{
    /// <summary>§P2-A slice 2 — CoachMark step ids and dismiss vs gameplay gates.</summary>
    public static class OnboardingCoachMarkStepRules
    {
        public const int StepCount = 10;

        public static bool IsDismissOnlyStep(int step) =>
            step == 1 || step == 2 || step == 3 || step == 7 || step == 9 || step == 10;

        public static bool ShouldShowSpotlight(int step) =>
            step == 4 || step == 5 || step == 6 || step == 8;
    }
}
