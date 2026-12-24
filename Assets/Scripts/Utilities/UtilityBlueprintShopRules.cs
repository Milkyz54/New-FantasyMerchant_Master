namespace FantasyMerchant.Utilities
{
    public enum UtilityBlueprintButtonState
    {
        Buy,
        Locked,
        Owned,
        CannotAfford
    }

    public static class UtilityBlueprintShopRules
    {
        public const string LockTooltipUaRequired = "Build the Power Station and the Waste Center first";

        public static UtilityBlueprintButtonState ResolveButtonState(
            UtilityBlueprintEntry entry,
            int playerGold,
            bool alreadyOwned)
        {
            if (entry == null)
            {
                return UtilityBlueprintButtonState.Locked;
            }

            if (alreadyOwned)
            {
                return UtilityBlueprintButtonState.Owned;
            }

            if (entry.requiresUaComplete && !UtilityBlueprintRegistry.IsUaPhaseComplete())
            {
                return UtilityBlueprintButtonState.Locked;
            }

            if (playerGold < entry.blueprintPriceGold)
            {
                return UtilityBlueprintButtonState.CannotAfford;
            }

            return UtilityBlueprintButtonState.Buy;
        }
    }
}
