namespace FantasyMerchant.City
{
    /// <summary>Minimal placement view for synergy scan (EditMode + runtime).</summary>
    public readonly struct BuildingSynergyPlacementSnapshot
    {
        public BuildingSynergyPlacementSnapshot(string instanceGuid, string buildingId, float worldX, float worldY)
        {
            InstanceGuid = instanceGuid ?? string.Empty;
            BuildingId = buildingId ?? string.Empty;
            WorldX = worldX;
            WorldY = worldY;
        }

        public string InstanceGuid { get; }
        public string BuildingId { get; }
        public float WorldX { get; }
        public float WorldY { get; }
    }
}
