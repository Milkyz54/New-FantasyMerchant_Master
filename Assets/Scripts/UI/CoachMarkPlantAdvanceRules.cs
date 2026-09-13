namespace FantasyMerchant.UI
{
    /// <summary>Catch-up rules when the player plants before CoachMark UI caught up to step 6.</summary>
    public static class CoachMarkPlantAdvanceRules
    {
        public const int PlantAdvanceTargetStep = 6;
        public const int PlantAdvanceMinSaveStep = 4;

        public static bool ShouldFinalizePlantAdvance(int saveStep) =>
            saveStep >= PlantAdvanceMinSaveStep && saveStep <= PlantAdvanceTargetStep;
    }
}
