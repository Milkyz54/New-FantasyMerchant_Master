namespace FantasyMerchant.UI
{
    /// <summary>When to show DDOL HP/STA overlay (<see cref="PlayerVitalsGlobalHudBridge"/>).</summary>
    public static class PlayerVitalsGlobalHudRules
    {
        public static bool ShouldShowOverlay(bool isDungeonScene, bool sceneHasPlayerHpHud)
        {
            if (isDungeonScene)
            {
                return false;
            }

            return !sceneHasPlayerHpHud;
        }
    }
}
