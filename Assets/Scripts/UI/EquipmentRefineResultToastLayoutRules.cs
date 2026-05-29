using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Toast placement above Crafting Station header (§WC-B).</summary>
    public static class EquipmentRefineResultToastLayoutRules
    {
        public static readonly Vector2 ToastSize = new Vector2(420f, 42f);
        public const int FontSize = 16;

        /// <summary>Screen-center anchor — just above workstation panel top edge.</summary>
        public static Vector2 ToastAnchoredPosition =>
            new Vector2(0f, NpcCraftWorkstationLayoutRules.PanelSize.y * 0.5f + 22f);
    }
}
