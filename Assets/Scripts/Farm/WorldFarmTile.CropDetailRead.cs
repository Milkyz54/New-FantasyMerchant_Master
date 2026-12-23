namespace FantasyMerchant.Farm
{
    public sealed partial class WorldFarmTile
    {
        public float PlotGrowthProgress => plotGrowthProgress;
        public bool IsCropWilted => isWilted;
        public int ElapsedGrowthDays => elapsedGrowthDays;
        public bool IsWateredToday => wateredForGrowthToday;
    }
}
