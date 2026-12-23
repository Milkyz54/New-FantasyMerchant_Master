using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// Where everything stands in the equipment window (Q), counted from its upper left corner. Two pages: the hero with six slots, the
    /// numbers and the buffs on the left; the bag and the wear of the gear on the right.
    /// </summary>
    public static class EquipmentCharacterPanelLayoutRules
    {
        public const int SortOrderWhenOpen = short.MaxValue - 4;
        public const int SortOrderWhenClosed = short.MaxValue - 24;

        public static readonly Vector2 PanelSize = new(1240f, 764f);
        public const float RibbonHeight = 72f, SlotSide = 92f, SlotIcon = 64f, SlotStep = 134f, SlotName = 28f;

        public static readonly Rect Stage = new(28f, 92f, 480f, 432f), Numbers = new(28f, 536f, 480f, 60f), Buffs = new(28f, 608f, 480f, 128f);
        public static readonly Rect BagTitle = new(532f, 88f, 680f, 40f), Bag = new(532f, 130f, 680f, 322f), WearTitle = new(532f, 462f, 680f, 40f), Wear = new(532f, 504f, 680f, 192f), Status = new(532f, 702f, 680f, 40f);

        /// <summary>The upper left corner of a slot on the stage: three on each side of the hero.</summary>
        public static Vector2 SlotAt(bool right, int row) => new(right ? Stage.width - SlotSide - 18f : 18f, 18f + row * SlotStep);
    }
}
