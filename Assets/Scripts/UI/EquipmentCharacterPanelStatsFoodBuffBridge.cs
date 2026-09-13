using FantasyMerchant.Hero;

namespace FantasyMerchant.UI
{
    /// <summary>ATK/DEF + active food buff lines on Q panel stats row (§FC-D).</summary>
    public static class EquipmentCharacterPanelStatsFoodBuffBridge
    {
        public static string BuildSummaryBlock() => EquipmentCharacterPanelStatsBridge.BuildSummaryBlock();
    }
}
