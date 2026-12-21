namespace FantasyMerchant.City
{
    /// <summary>Minimal placement view for synergy scan (EditMode + runtime).</summary>
    public readonly struct BuildingSynergyPlacementSnapshot
    {
        public BuildingSynergyPlacementSnapshot(string instanceGuid, string buildingId, float worldX, float worldY, string scene = null)
        {
            InstanceGuid = instanceGuid ?? string.Empty;
            BuildingId = buildingId ?? string.Empty;
            WorldX = worldX;
            WorldY = worldY;
            Scene = string.IsNullOrWhiteSpace(scene) ? FantasyMerchant.Map.CityNavContext.MainSceneName : scene.Trim();
        }

        public string Scene { get; }
        public string InstanceGuid { get; }
        public string BuildingId { get; }
        public float WorldX { get; }
        public float WorldY { get; }
    }
}
