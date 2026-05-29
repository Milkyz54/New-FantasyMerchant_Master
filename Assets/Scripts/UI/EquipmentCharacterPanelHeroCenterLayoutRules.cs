using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Hero-center Panel Q layout — portrait middle, slots around (§WC-B).</summary>
    public static class EquipmentCharacterPanelHeroCenterLayoutRules
    {
        /// <summary>Offsets from top of equip zone (negative Y = downward).</summary>
        public static readonly Vector2 HeroPortraitOffset = new Vector2(0f, -178f);
        public static readonly Vector2 HeroPortraitSize = new Vector2(152f, 178f);

        public static readonly Vector2 HeadOffset = new Vector2(0f, -58f);
        public static readonly Vector2 WeaponOffset = new Vector2(-210f, -178f);
        public static readonly Vector2 BodyOffset = new Vector2(210f, -178f);
        public static readonly Vector2 RingLeftOffset = new Vector2(-210f, -272f);
        public static readonly Vector2 RingRightOffset = new Vector2(210f, -272f);

        public static readonly Vector2 SlotSize = new Vector2(72f, 80f);
        public static readonly Vector2 SlotIconSize = new Vector2(42f, 42f);
        public const int HeroPortraitSpriteSize = 192;
    }
}
