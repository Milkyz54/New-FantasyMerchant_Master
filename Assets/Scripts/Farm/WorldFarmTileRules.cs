namespace FantasyMerchant.Farm
{
    /// <summary>Lifecycle of a world farm tile created by tilling bare ground with a Hoe (FT-3).</summary>
    public enum WorldFarmTileState
    {
        Untilled = 0,
        Tilled = 1,
        Seeded = 2,
        Growing = 3,
        Ready = 4
    }

    /// <summary>
    /// FT-3 world farming — pure rules for the equipped-tool farming loop (till → plant → water →
    /// harvest) on a <see cref="WorldFarmTile"/>. New system only; does not touch the legacy
    /// FarmTile / FarmPanel / FP001 paths. Tool gating reuses <see cref="FarmGatherRules"/>.
    /// </summary>
    public static class WorldFarmTileRules
    {
        public const string HoeToolId = "Hoe";
        public const string ClayItemId = "Clay";

        // Tilling bare ground yields clay (GameData: ดินเหนียว MT-CL01 จากการขุดพื้นสร้างแปลง).
        public const int TillClayYield = 1;
        public const int HoeDurabilityCost = 1;

        public static bool CanTill(WorldFarmTileState state) => state == WorldFarmTileState.Untilled;

        public static bool CanPlant(WorldFarmTileState state) => state == WorldFarmTileState.Tilled;

        public static bool HasCrop(WorldFarmTileState state) =>
            state == WorldFarmTileState.Seeded ||
            state == WorldFarmTileState.Growing ||
            state == WorldFarmTileState.Ready;
    }
}
