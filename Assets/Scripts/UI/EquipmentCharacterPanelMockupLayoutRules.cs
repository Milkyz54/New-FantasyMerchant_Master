using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Panel Q layout per mockup v2 — tall window, symmetric slots (§WC-B).</summary>
    public static class EquipmentCharacterPanelMockupLayoutRules
    {
        public static readonly Vector2 PanelSize = new Vector2(520f, 960f);

        public static readonly Vector2 BagListHeaderOffset = new Vector2(0f, -55f);
        public static readonly Vector2 BagListOffset = new Vector2(0f, -168f);
        public static readonly Vector2 BagListSize = new Vector2(460f, 112f);

        public static readonly Vector2 StatsOffset = new Vector2(0f, -292f);
        public static readonly Vector2 StatsLabelSize = new Vector2(460f, 26f);

        public static readonly Vector2 DurabilityOffset = new Vector2(0f, -348f);
        public static readonly Vector2 DurabilitySize = new Vector2(460f, 72f);

        public static readonly Vector2 StatusOffset = new Vector2(0f, -408f);
        public static readonly Vector2 StatusLabelSize = new Vector2(460f, 22f);

        public static readonly Vector2 EquipHintOffset = new Vector2(0f, -432f);
        public static readonly Vector2 EquipHintSize = new Vector2(460f, 20f);
    }
}
