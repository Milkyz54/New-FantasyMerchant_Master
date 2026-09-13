namespace FantasyMerchant.UI
{
    /// <summary>§P2-B / OB-T05 — day-3 unlock from onboarding curve; must not be blocked by phase-only gate.</summary>
    public static class EconomyDashboardProgressiveDayGateBridge
    {
        public static bool AllowsDashboardByDayCurve()
        {
            ProgressiveUIGatekeeperRegisterBridge.EnsureDefaultsRegistered();
            int day = ProgressiveUIGatekeeperDayResolveBridge.GetCurrentDay();
            UiGateCondition gate = ProgressiveUIGatekeeperRules.DayGate(3);
            return ProgressiveUIGatekeeperRules.TryEvaluate(
                ProgressiveUIGatekeeperRules.EconomyDashboardKey,
                gate,
                day,
                1,
                out bool allowed,
                out _,
                out _)
                && allowed;
        }
    }
}
