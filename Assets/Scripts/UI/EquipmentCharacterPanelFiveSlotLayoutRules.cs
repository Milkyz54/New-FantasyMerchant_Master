using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Five-slot offsets — use <see cref="EquipmentCharacterPanelHeroCenterLayoutRules"/>.</summary>
    public static class EquipmentCharacterPanelFiveSlotLayoutRules
    {
        public static Vector2 HeadOffset => EquipmentCharacterPanelHeroCenterLayoutRules.HeadOffset;
        public static Vector2 WeaponOffset => EquipmentCharacterPanelHeroCenterLayoutRules.WeaponOffset;
        public static Vector2 BodyOffset => EquipmentCharacterPanelHeroCenterLayoutRules.BodyOffset;
        public static Vector2 RingLeftOffset => EquipmentCharacterPanelHeroCenterLayoutRules.RingLeftOffset;
        public static Vector2 RingRightOffset => EquipmentCharacterPanelHeroCenterLayoutRules.RingRightOffset;
    }
}
