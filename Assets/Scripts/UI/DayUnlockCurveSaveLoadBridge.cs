namespace FantasyMerchant.UI
{
    /// <summary>§P2-D — catch-up panel unlocks after save load (OB-T10) without re-firing narrative toasts.</summary>
    public static class DayUnlockCurveSaveLoadBridge
    {
        public static void ApplyCatchUpAfterLoad()
        {
            int displayDay = ProgressiveUIGatekeeperDayResolveBridge.GetCurrentDay();
            DayUnlockCurveSystem.ApplyCatchUp(displayDay);
        }
    }
}
