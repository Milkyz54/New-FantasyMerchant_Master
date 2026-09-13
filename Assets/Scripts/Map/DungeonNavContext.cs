using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>Where to load and spawn the player after exiting Dungeon (set at gate before enter).</summary>
    public static class DungeonNavContext
    {
        public static string ReturnSceneName { get; private set; } = ForestNavContext.ForestSceneName;

        public static Vector3 ReturnWorldPosition { get; private set; }

        public static bool HasReturn { get; private set; }

        public static void SetReturn(string sceneName, Vector3 worldPosition)
        {
            ReturnSceneName = string.IsNullOrWhiteSpace(sceneName)
                ? ForestNavContext.ForestSceneName
                : sceneName.Trim();
            worldPosition.z = 0f;
            ReturnWorldPosition = worldPosition;
            HasReturn = true;
        }

        public static string GetReturnSceneName(string fallbackSceneName)
        {
            return HasReturn ? ReturnSceneName : fallbackSceneName;
        }

        public static void Clear()
        {
            HasReturn = false;
            ReturnSceneName = ForestNavContext.ForestSceneName;
            ReturnWorldPosition = Vector3.zero;
        }
    }
}
