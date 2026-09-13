namespace FantasyMerchant.Farm
{
    /// <summary>C-2/B-1: pure rules for watering and harvest on free-form <see cref="WorldFarmTile"/>.</summary>
    public static class ActiveWateringRules
    {
        public const string WateringCanItemId = "WateringCan";

        public static bool CanWater(WorldFarmTileState state) =>
            state == WorldFarmTileState.Seeded || state == WorldFarmTileState.Growing;

        public static bool IsWateringCanEquipped(string itemId) =>
            WateringCanToolRules.IsWateringCanItemId(itemId);

        public static bool CanHarvest(WorldFarmTileState state) =>
            state == WorldFarmTileState.Ready;
    }
}
