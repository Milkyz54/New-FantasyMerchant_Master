namespace FantasyMerchant.Farm

{

    /// <summary>

    /// C-2: active watering on free-form <see cref="WorldFarmTile"/> (equip WateringCan → E on seeded soil).

    /// Delegates to <see cref="WateringCanAction"/> — does not modify legacy FarmPlot / FarmPanel paths.

    /// </summary>

    public static class ActiveWateringSystem

    {

        public static bool TryWaterOnTile(WorldFarmTile tile) => WateringCanAction.TryWater(tile);

    }

}


