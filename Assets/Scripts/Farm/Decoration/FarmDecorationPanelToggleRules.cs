namespace FantasyMerchant.Farm
{
    public static class FarmDecorationPanelToggleRules
    {
        public static bool ShouldOpen(bool isOpen, bool canUsePanel) => canUsePanel && !isOpen;

        public static bool ShouldClose(bool isOpen, bool canUsePanel) => isOpen && !canUsePanel;

        public static bool ComputeNextOpenState(bool isOpen, bool canUsePanel)
        {
            if (!canUsePanel)
            {
                return false;
            }

            return !isOpen;
        }
    }
}
