using FantasyMerchant.Hero;

namespace FantasyMerchant.UI
{
    /// <summary>§P2-D — applies JSON day curve (persist panel unlocks + dispatch narrative).</summary>
    public static class DayUnlockCurveSystem
    {
        public static void ApplyCatchUp(int displayDay)
        {
            int heroLevel = HeroBuildingUnlockBridge.ResolveActiveHeroLevel();
            ApplyThroughDay(displayDay, heroLevel, showNarrativeToasts: false, isCatchUp: true);
        }

        public static void EvaluateNewDay(int displayDay)
        {
            int heroLevel = HeroBuildingUnlockBridge.ResolveActiveHeroLevel();
            ApplyThroughDay(displayDay, heroLevel, showNarrativeToasts: true, isCatchUp: false);
        }

        private static void ApplyThroughDay(
            int displayDay,
            int heroLevel,
            bool showNarrativeToasts,
            bool isCatchUp)
        {
            OnboardingDataCatalog.EnsureLoaded();
            var entries = OnboardingDataCatalog.GetDayUnlocks();
            for (int i = 0; i < entries.Count; i++)
            {
                OnboardingDayUnlockJson entry = entries[i];
                if (!OnboardingDayUnlockCurveRules.TryShouldFire(
                        entry,
                        displayDay,
                        heroLevel,
                        out bool unlockPanel,
                        out bool showNarrative))
                {
                    continue;
                }

                if (unlockPanel && !string.IsNullOrWhiteSpace(entry.panelKey))
                {
                    OnboardingSaveBridge.UnlockPanel(entry.panelKey.Trim());
                    if (!string.IsNullOrWhiteSpace(entry.eventId))
                    {
                        OnboardingSaveBridge.CompleteStep(OnboardingDayUnlockCurveRules.StepIdForEvent(entry.eventId));
                    }
                }

                bool shouldToastNarrative = showNarrative
                    && showNarrativeToasts
                    && (!isCatchUp || entry.day == displayDay);
                string narrativeStepId = OnboardingDayUnlockCurveRules.StepIdForEvent(entry.eventId);
                if (showNarrative && OnboardingSaveBridge.IsStepCompleted(narrativeStepId))
                {
                    continue;
                }

                if (showNarrative && isCatchUp && !shouldToastNarrative)
                {
                    OnboardingSaveBridge.CompleteStep(narrativeStepId);
                    continue;
                }

                if (showNarrative && shouldToastNarrative)
                {
                    OnboardingSaveBridge.CompleteStep(narrativeStepId);
                }

                if (!unlockPanel && !shouldToastNarrative)
                {
                    continue;
                }

                OnboardingEventBus.Dispatch(new OnboardingDayUnlockDispatchArgs
                {
                    Day = entry.day,
                    EventId = entry.eventId,
                    PanelKey = entry.panelKey,
                    ConditionType = entry.conditionType,
                    HintMessage = entry.hintMessage,
                    IsCatchUp = isCatchUp
                });
            }
        }
    }
}
