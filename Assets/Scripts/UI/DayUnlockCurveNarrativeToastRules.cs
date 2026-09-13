namespace FantasyMerchant.UI
{
    /// <summary>§P2-D — narrative hint copy for day curve toasts.</summary>
    public static class DayUnlockCurveNarrativeToastRules
    {
        public static string FormatMessage(string hintMessage, int day)
        {
            if (string.IsNullOrWhiteSpace(hintMessage))
            {
                return string.Empty;
            }

            return day > 0 ? $"Day {day}: {hintMessage.Trim()}" : hintMessage.Trim();
        }
    }
}
