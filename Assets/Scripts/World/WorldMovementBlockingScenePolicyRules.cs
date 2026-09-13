using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Map;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.World
{
    /// <summary>Which scenes use open-world movement blocking (dungeon keeps its own clamps).</summary>
    public static class WorldMovementBlockingScenePolicyRules
    {
        private const string DungeonSceneName = "Dungeon";

        /// <summary>NC integration toggle. true = paused (no open-world blocking); false = active.
        /// Re-enabled 2026-06-24 for Phase NC checkpoints — set true again only to fully pause NC.</summary>
        public const bool TemporarilyDisableNc = false;

        /// <summary>PlayMode tests that build synthetic scenes (e.g. death-penalty warp) set this so
        /// runtime collider/clamp bootstrap stays inert and does not perturb harness object positions.
        /// Mirrors the existing per-test isolation flags (BlockSceneLoadForTests / SuppressRestoreForTests).</summary>
        public static bool SuppressForTests;

        public static bool ShouldApplyOpenWorldBlocking()
        {
            if (TemporarilyDisableNc || SuppressForTests)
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
