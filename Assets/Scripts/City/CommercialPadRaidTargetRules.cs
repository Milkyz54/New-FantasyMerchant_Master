namespace FantasyMerchant.City
{
    /// <summary>
    /// Raid scope — the city raid boss walks to the nearest <see cref="CityBuilding"/>, and until now the
    /// only one standing in the commerce zone was the market hall, so everything the player actually built
    /// (cafés, restaurants, theme parks) was ignored by the siege and could never be damaged or repaired.
    /// Player buildings become raid targets, but strictly on the commercial building pad: that is the one
    /// zone the boss attacks, and repairs are meant to stay scoped to it. A shop the player dropped on the
    /// farm or in the forest must not inherit siege durability.
    /// </summary>
    public static class CommercialPadRaidTargetRules
    {
        public static bool ShouldBeRaidTarget(string buildingId, bool isInCommerceScene, bool isOnBuildingPad)
        {
            return !string.IsNullOrWhiteSpace(buildingId) && isInCommerceScene && isOnBuildingPad;
        }
    }
}
