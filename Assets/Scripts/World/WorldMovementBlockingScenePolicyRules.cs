using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Map;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.World
{
    /// <summary>Which scenes use open-world movement blocking (dungeon keeps its own clamps).</summary>
    public static class WorldMovementBlockingScenePolicyRules
    {
        private const string DungeonSceneName = "Dungeon";

        /// <summary>NC integration paused — set false when re-running Phase NC checkpoints.</summary>
        public const bool TemporarilyDisableNc = true;

        public static bool ShouldApplyOpenWorldBlocking()
        {
            if (TemporarilyDisableNc)
            {
                return false;
            }

            Scene scene = SceneManager.GetActiveScene();
            if (!scene.IsValid())
            {
                return true;
            }

            return !string.Equals(scene.name, DungeonSceneName, System.StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsLakeBiomeScene()
        {
            Scene scene = SceneManager.GetActiveScene();
            return scene.IsValid()
                && string.Equals(scene.name, LakeNavContext.LakeSceneName, System.StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsForestScene()
        {
            Scene scene = SceneManager.GetActiveScene();
            return scene.IsValid()
                && string.Equals(scene.name, ForestNavContext.ForestSceneName, System.StringComparison.OrdinalIgnoreCase);
        }
    }
}
