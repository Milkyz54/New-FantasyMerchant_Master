namespace FantasyMerchant.UI
{
    /// <summary>Soft error toast copy (§P1-C / Design §21.3).</summary>
    public static class ErrorToastRules
    {
        public const float DefaultDurationSeconds = 2f;

        public static string FormatInsufficientGold(int requiredGold, int currentGold)
        {
            int shortage = requiredGold - currentGold;
            if (shortage < 0)
            {
                shortage = 0;
            }

            return $"⚠️ Not enough gold — need {requiredGold:N0}G, have {currentGold:N0}G";
        }

        public static string FormatBagFull()
        {
            return "⚠️ Bag is full — sell or discard items first.";
        }

        public static string FormatStaminaDepleted()
        {
            return "⚠️ Out of stamina — rest or eat food.";
        }

        public static bool ShouldRouteCraftFailureToSoftToast(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                return false;
            }

            string lower = message.ToLowerInvariant();
            return lower.Contains("gold")
                || lower.Contains("not enough")
                || lower.Contains("insufficient")
                || lower.Contains("stamina")
                || lower.Contains("bag full")
                || lower.Contains("is full");
        }
    }
}
