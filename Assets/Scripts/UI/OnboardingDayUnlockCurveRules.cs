using System;

namespace FantasyMerchant.UI
{
    /// <summary>§P2-D — pure day-curve evaluation (panel persist + narrative idempotency).</summary>
    public static class OnboardingDayUnlockCurveRules
    {
        public const string ConditionDay = "Day";
        public const string ConditionProgress = "Progress";
        public const string ConditionNarrative = "Narrative";
        public const string DayCurveStepPrefix = "day_curve_";

        public static string StepIdForEvent(string eventId)
        {
            if (string.IsNullOrWhiteSpace(eventId))
            {
                return DayCurveStepPrefix + "unknown";
            }

            return DayCurveStepPrefix + eventId.Trim();
        }

        public static bool TryShouldFire(
            OnboardingDayUnlockJson entry,
            int displayDay,
            int heroLevel,
            out bool unlockPanel,
            out bool showNarrative)
        {
            unlockPanel = false;
            showNarrative = false;
            if (entry == null || entry.day < 1 || displayDay < entry.day)
            {
                return false;
            }

            string type = entry.conditionType?.Trim() ?? string.Empty;
            if (string.Equals(type, ConditionNarrative, StringComparison.OrdinalIgnoreCase))
            {
                showNarrative = true;
                return true;
            }

            if (!string.IsNullOrWhiteSpace(entry.panelKey)
                && TryEvaluatePanelUnlock(entry, displayDay, heroLevel))
            {
                unlockPanel = true;
                return true;
            }

            return false;
        }

        public static bool TryEvaluatePanelUnlock(
            OnboardingDayUnlockJson entry,
            int displayDay,
            int heroLevel)
        {
            if (entry == null || entry.day < 1)
            {
                return false;
            }

            string type = entry.conditionType?.Trim() ?? string.Empty;
            if (string.Equals(type, ConditionDay, StringComparison.OrdinalIgnoreCase))
            {
                return displayDay >= entry.day;
            }

            if (string.Equals(type, ConditionProgress, StringComparison.OrdinalIgnoreCase))
            {
                int needLevel = ParseHeroLevelThreshold(entry.progressKey);
                int needDay = entry.day;
                int day = displayDay < 1 ? 1 : displayDay;
                int level = heroLevel < 1 ? 1 : heroLevel;
                return day >= needDay || level >= needLevel;
            }

            return false;
        }

        private static int ParseHeroLevelThreshold(string progressKey)
        {
            if (string.IsNullOrWhiteSpace(progressKey))
            {
                return 2;
            }

            const string prefix = "heroLevel>=";
            string key = progressKey.Trim();
            if (key.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)
                && int.TryParse(key.Substring(prefix.Length), out int level))
            {
                return level < 1 ? 1 : level;
            }

            return 2;
        }
    }
}
