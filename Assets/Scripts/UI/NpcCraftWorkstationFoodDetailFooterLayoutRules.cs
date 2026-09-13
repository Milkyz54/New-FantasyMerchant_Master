namespace FantasyMerchant.UI
{
    /// <summary>Panel-space Y for food craft footer above Close (§FC).</summary>
    public static class NpcCraftWorkstationFoodDetailFooterLayoutRules
    {
        public const float CloseCenterYOffset = 30f;
        public const float CloseButtonHeight = 36f;
        public const float GapAboveClose = 10f;
        public const float GapHintToAction = 6f;
        public const float HintHeight = 32f;
        public const float ActionHeight = 40f;
        public const float DetailContentBottomPad = 12f;

        public static float GetCloseCenterY(float halfPanelHeight) => -halfPanelHeight + CloseCenterYOffset;

        public static float GetActionCenterY(float halfPanelHeight)
        {
            float closeTop = GetCloseCenterY(halfPanelHeight) + CloseButtonHeight * 0.5f;
            float actionBottom = closeTop + GapAboveClose;
            return actionBottom + ActionHeight * 0.5f;
        }

        public static float GetHintCenterY(float halfPanelHeight)
        {
            float actionTop = GetActionCenterY(halfPanelHeight) + ActionHeight * 0.5f;
            float hintBottom = actionTop + GapHintToAction;
            return hintBottom + HintHeight * 0.5f;
        }
    }
}
