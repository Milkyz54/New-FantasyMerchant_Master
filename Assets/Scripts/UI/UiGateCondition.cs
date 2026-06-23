namespace FantasyMerchant.UI
{
    /// <summary>Gate type for <see cref="UIManager.RegisterGate"/> — Phase 2 implements dispatch.</summary>
    public enum UiGateConditionType
    {
        Phase = 0,
        Day = 1,
        Progress = 2
    }

    /// <summary>Placeholder condition payload — expanded in Phase 2 (ProgressiveUIGatekeeper).</summary>
    public struct UiGateCondition
    {
        public UiGateConditionType type;
        public int thresholdDay;
        public int thresholdHeroLevel;
    }
}
