using System;

namespace FantasyMerchant.Farm
{
    /// <summary>
    /// Stardew-style scope: the entire <c>Main</c> scene is the farm play area (free till/plant/decoration).
    /// City / dungeon entrance sub-triggers on Main are overlays for hints — they do not block farming.
    /// </summary>
    public static class MainFarmPlayAreaRules
    {
        public const string MainSceneName = FarmDecorationPlacementRules.MainSceneName;

        public static bool IsMainFarmPlayArea(string sceneName) =>
            !string.IsNullOrWhiteSpace(sceneName)
            && string.Equals(sceneName.Trim(), MainSceneName, StringComparison.OrdinalIgnoreCase);
    }
}
