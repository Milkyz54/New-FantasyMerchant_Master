using FantasyMerchant.House;

namespace FantasyMerchant.Farm
{
    /// <summary>§D-2 — outdoor farm decoration panel closes while hero is inside house interior (still on Main scene).</summary>
    public static class FarmDecorationPanelHouseInteriorScopeRules
    {
        public static bool IsInsideHouseInterior()
        {
            HouseInteriorManager interior = HouseInteriorManager.Instance;
            return interior != null && interior.IsInsideHouse;
        }
    }
}
