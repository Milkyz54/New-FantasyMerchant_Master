namespace FantasyMerchant.Farm
{
    /// <summary>World resource node kinds gathered with a farm tool (FT-2).</summary>
    public enum FarmGatherKind
    {
        Tree = 0,
        Rock = 1,
        GrassBush = 2,
        ClayDeposit = 3,
        IronDeposit = 4
    }

    /// <summary>Outcome of attempting to gather a node given the player's tool state.</summary>
    public enum FarmGatherOutcome
    {
        Success = 0,
        NoTool = 1,
        ToolBroken = 2,
        WrongTool = 3
    }

    /// <summary>What a gather node requires and yields. Pure data — resolved from <see cref="FarmGatherKind"/>.</summary>
    public readonly struct FarmGatherSpec
    {
        public readonly string RequiredToolId;
        public readonly string OutputItemId;
        public readonly int OutputQuantity;
        public readonly int DurabilityCost;
        public readonly string ActionVerb;
        public readonly int RespawnDays;

        public FarmGatherSpec(string requiredToolId, string outputItemId, int outputQuantity, int durabilityCost, string actionVerb, int respawnDays)
        {
            RequiredToolId = requiredToolId;
            OutputItemId = outputItemId;
            OutputQuantity = outputQuantity;
            DurabilityCost = durabilityCost;
            ActionVerb = actionVerb;
            RespawnDays = respawnDays;
        }

        public bool IsValid =>
            !string.IsNullOrWhiteSpace(RequiredToolId) && !string.IsNullOrWhiteSpace(OutputItemId) && OutputQuantity > 0;
    }

    /// <summary>
    /// FT-2 tool gathering rules. Common-tier tools gather the base material for each node kind.
    /// Rare-tier tools / rare drops (RareWood, SpecialFiber) are handled later (FT-3).
    /// </summary>
    public static class FarmGatherRules
    {
        public const int DefaultDurabilityCost = 1;

        // In-game days before a depleted node regrows. Tuned per resource.
        public const int TreeRespawnDays = 3;
        public const int RockRespawnDays = 4;
        public const int GrassRespawnDays = 2;
        public const int ClayRespawnDays = 4;

        public static FarmGatherSpec GetSpec(FarmGatherKind kind)
        {
            switch (kind)
            {
                case FarmGatherKind.Tree:
                    return new FarmGatherSpec("Axe", "WoodLog", 2, DefaultDurabilityCost, "Chop", TreeRespawnDays);
                case FarmGatherKind.Rock:
                    // TL-SH01 "LMB ที่หิน → ได้ หิน (MT-ST01)": plain stone, 8 gold. StoneOre (40) is a dungeon mineral.
                    return new FarmGatherSpec("Shovel", "GatherStone", 2, DefaultDurabilityCost, "Mine", RockRespawnDays);
                case FarmGatherKind.GrassBush:
                    return new FarmGatherSpec("Sickle", "WildGrass", 2, DefaultDurabilityCost, "Cut", GrassRespawnDays);
                case FarmGatherKind.IronDeposit:
                    return new FarmGatherSpec("Shovel", "IronOre", 1, DefaultDurabilityCost, "Mine", 5);
                case FarmGatherKind.ClayDeposit:
                    return new FarmGatherSpec("Hoe", "Clay", 2, DefaultDurabilityCost, "Dig", ClayRespawnDays);
                default:
                    return default;
            }
        }

        /// <summary>Pure decision: can the player gather given how many tools they hold and the tool's durability.</summary>
        public static FarmGatherOutcome ResolveOutcome(int toolCount, int toolDurability)
        {
            if (toolCount <= 0)
            {
                return FarmGatherOutcome.NoTool;
            }

            if (toolDurability <= 0)
            {
                return FarmGatherOutcome.ToolBroken;
            }

            return FarmGatherOutcome.Success;
        }

        /// <summary>
        /// FT-2b: equipped-tool decision. Gathering succeeds only when the currently equipped tool
        /// matches the node's required tool, the hero still owns it, and it is not broken.
        /// </summary>
        public static FarmGatherOutcome ResolveEquippedOutcome(
            string equippedToolId, string requiredToolId, int ownedCount, int toolDurability)
        {
            if (string.IsNullOrWhiteSpace(equippedToolId))
            {
                return FarmGatherOutcome.NoTool;
            }

            if (!FarmToolEquipRules.IsSameTool(equippedToolId, requiredToolId))
            {
                return FarmGatherOutcome.WrongTool;
            }

            if (ownedCount <= 0)
            {
                return FarmGatherOutcome.NoTool;
            }

            if (toolDurability <= 0)
            {
                return FarmGatherOutcome.ToolBroken;
            }

            return FarmGatherOutcome.Success;
        }
    }
}
