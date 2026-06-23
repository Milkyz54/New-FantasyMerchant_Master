namespace FantasyMerchant.UI
{
    /// <summary>§P2-B — pure unlock rules for day/progress panel gates (FIX-1: not phase).</summary>
    public static class ProgressiveUIGatekeeperRules
    {
        public const string NpcShopPanelKey = "NpcShopPanel";
        public const string EconomyDashboardKey = "EconomyDashboard";
        public const string HeroActiveSwapPanelKey = "HeroActiveSwapPanel";
        public const string RelationshipPanelKey = "RelationshipPanel";
        public const string HouseWardrobePanelKey = "HouseWardrobePanel";

        public static bool TryEvaluate(
            string panelKey,
            UiGateCondition condition,
            int currentDay,
            int activeHeroLevel,
            out bool allowed,
            out string title,
            out string message)
        {
            allowed = true;
            title = string.Empty;
            message = string.Empty;

            if (string.IsNullOrWhiteSpace(panelKey))
            {
                return false;
            }

            switch (condition.type)
            {
                case UiGateConditionType.Day:
                    return TryEvaluateDayGate(condition.thresholdDay, currentDay, out allowed, out title, out message);
                case UiGateConditionType.Progress:
                    if (string.Equals(panelKey, HeroActiveSwapPanelKey, System.StringComparison.Ordinal))
                    {
                        return TryEvaluateHeroSwapGate(
                            condition.thresholdDay,
                            condition.thresholdHeroLevel,
                            currentDay,
                            activeHeroLevel,
                            out allowed,
                            out title,
                            out message);
                    }

                    return TryEvaluateDayGate(condition.thresholdDay, currentDay, out allowed, out title, out message);
                default:
                    return false;
            }
        }

        public static UiGateCondition DayGate(int unlockDay) =>
            new UiGateCondition
            {
                type = UiGateConditionType.Day,
                thresholdDay = unlockDay,
                thresholdHeroLevel = 0
            };

        public static UiGateCondition HeroSwapProgressGate(int unlockDay, int unlockHeroLevel) =>
            new UiGateCondition
            {
                type = UiGateConditionType.Progress,
                thresholdDay = unlockDay,
                thresholdHeroLevel = unlockHeroLevel
            };

        private static bool TryEvaluateDayGate(
            int requiredDay,
            int currentDay,
            out bool allowed,
            out string title,
            out string message)
        {
            int needDay = requiredDay < 1 ? 1 : requiredDay;
            int day = currentDay < 1 ? 1 : currentDay;
            allowed = day >= needDay;
            if (allowed)
            {
                title = string.Empty;
                message = string.Empty;
                return true;
            }

            int daysRemaining = needDay - day;
            title = "Panel locked";
            message = daysRemaining <= 1
                ? "Unlocks tomorrow."
                : $"Unlocks in {daysRemaining} more day(s) (day {needDay}).";
            return true;
        }

        private static bool TryEvaluateHeroSwapGate(
            int requiredDay,
            int requiredHeroLevel,
            int currentDay,
            int activeHeroLevel,
            out bool allowed,
            out string title,
            out string message)
        {
            int needDay = requiredDay < 1 ? 1 : requiredDay;
            int needLevel = requiredHeroLevel < 1 ? 1 : requiredHeroLevel;
            int day = currentDay < 1 ? 1 : currentDay;
            int level = activeHeroLevel < 1 ? 1 : activeHeroLevel;
            allowed = day >= needDay || level >= needLevel;
            if (allowed)
            {
                title = string.Empty;
                message = string.Empty;
                return true;
            }

            title = "Hero swap locked";
            int daysRemaining = needDay - day;
            message = daysRemaining <= 1
                ? $"Reach day {needDay}, or hero level {needLevel}."
                : $"Reach day {needDay} ({daysRemaining} day(s) left), or hero level {needLevel}.";
            return true;
        }
    }
}
