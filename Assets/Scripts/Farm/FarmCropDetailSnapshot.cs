namespace FantasyMerchant.Farm
{
    /// <summary>Read-only crop detail for farm plot click UI.</summary>
    public readonly struct FarmCropDetailSnapshot
    {
        public readonly string CropDisplayName;
        public readonly bool ReadyToHarvest;
        public readonly bool IsWilted;
        public readonly int MinutesUntilHarvest;

        public FarmCropDetailSnapshot(
            string cropDisplayName,
            bool readyToHarvest,
            bool isWilted,
            int minutesUntilHarvest)
        {
            CropDisplayName = cropDisplayName ?? string.Empty;
            ReadyToHarvest = readyToHarvest;
            IsWilted = isWilted;
            MinutesUntilHarvest = minutesUntilHarvest;
        }
    }
}
