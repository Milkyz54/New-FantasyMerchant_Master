namespace FantasyMerchant.Utilities
{
    /// <summary>Blueprint gate for utility building placement (§U2) — does not replace <see cref="FantasyMerchant.City.BuildingPlacementMode"/>.</summary>
    public static class BuildingPlacementSystem
    {
        public static bool IsBlueprintUnlocked(string utilityBuildingCode)
        {
            return UtilityBlueprintRegistry.IsUnlocked(utilityBuildingCode);
        }

        public static bool CanPlaceUtilityBuilding(string utilityBuildingCode, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (!UtilityBlueprintRegistry.IsUtilityBuildingCode(utilityBuildingCode))
            {
                return true;
            }

            if (!UtilityBlueprintRegistry.IsUnlocked(utilityBuildingCode))
            {
                errorMessage = "Buy blueprint from Mik Chang first.";
                return false;
            }

            if (UtilityBlueprintRegistry.IsBuilt(utilityBuildingCode))
            {
                errorMessage = "Utility building already built.";
                return false;
            }

            if (UtilityUbPlacementGateRules.TryGetPlacementBlockReason(utilityBuildingCode, out string ubBlock))
            {
                errorMessage = ubBlock;
                return false;
            }

            return true;
        }
    }
}
