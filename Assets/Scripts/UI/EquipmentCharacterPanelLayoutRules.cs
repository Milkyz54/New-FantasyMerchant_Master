using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>RO-lite equipment window layout constants (§HS9-UI phase A).</summary>
    public static class EquipmentCharacterPanelLayoutRules
    {
        public static readonly Vector2 PanelSize = EquipmentCharacterPanelMockupLayoutRules.PanelSize;
        public const int SortOrderWhenOpen = short.MaxValue - 4;
        public const int SortOrderWhenClosed = short.MaxValue - 24;

        public static readonly Vector2 WeaponSlotOffset = new Vector2(-148f, 118f);
        public static readonly Vector2 ArmorSlotOffset = new Vector2(148f, 118f);
        public static readonly Vector2 PreviewOffset = new Vector2(0f, 108f);
        public static readonly Vector2 PreviewSize = new Vector2(128f, 160f);
        public static readonly Vector2 BagListHeaderOffset = EquipmentCharacterPanelMockupLayoutRules.BagListHeaderOffset;
        public static readonly Vector2 BagListOffset = EquipmentCharacterPanelMockupLayoutRules.BagListOffset;
        public static readonly Vector2 BagListSize = EquipmentCharacterPanelMockupLayoutRules.BagListSize;
        public static readonly Vector2 StatsOffset = EquipmentCharacterPanelMockupLayoutRules.StatsOffset;
        public static readonly Vector2 DurabilityOffset = EquipmentCharacterPanelMockupLayoutRules.DurabilityOffset;
        public static readonly Vector2 DurabilitySize = EquipmentCharacterPanelMockupLayoutRules.DurabilitySize;
    }
}
