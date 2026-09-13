namespace FantasyMerchant.Economy
{
    /// <summary>High-level item classification for RMB priority and farm tool dispatch (FPF-1 / FE-PF-4).</summary>
    public enum ItemType
    {
        Unknown = 0,
        Material = 1,
        Seed = 2,
        Consumable = 3,
        Equipment = 4,
        FarmTool = 5,
        Currency = 6,
        Resource = 7
    }

    /// <summary>Farm tool subtype for equipped-tool actions (FPF-7 / FE-PF-4).</summary>
    public enum FarmToolSubType
    {
        None = 0,
        FishingRod = 1,
        WateringCan = 2,
        Shovel = 3,
        Axe = 4,
        Sickle = 5,
        Hoe = 6
    }
}
