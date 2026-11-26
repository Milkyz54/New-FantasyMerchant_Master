using FantasyMerchant.Hero;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// V9 §26.4 #3 (owner-approved) — a reroll can LOWER the grade (logic unchanged). For heroes at grade A or S the
    /// panel warns first and only rerolls when the same reroll is pressed again within <see cref="ConfirmWindowSeconds"/>.
    /// </summary>
    public static class HeroGradeRerollWarningRules
    {
        public const float ConfirmWindowSeconds = 5f;

        public static bool ShouldWarn(HeroGrade current)
        {
            return current >= HeroGrade.A;
        }

        public static string BuildWarning(string heroId, HeroGrade current)
        {
            return $"Warning: {heroId} is grade {current}. A reroll can LOWER the grade. Press Reroll again within {ConfirmWindowSeconds:0}s to confirm.";
        }

        public static bool IsConfirmed(string pendingKey, float pendingTime, string key, float now)
        {
            return !string.IsNullOrEmpty(pendingKey)
                && pendingKey == key
                && now - pendingTime >= 0f
                && now - pendingTime <= ConfirmWindowSeconds;
        }
    }
}
