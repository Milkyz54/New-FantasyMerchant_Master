using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Core
{
    /// <summary>
    /// Detects Unity Play Mode Test Runner so gameplay boot/load hooks do not hijack the init test scene.
    /// </summary>
    public static class PlayModeTestRuntimeGuard
    {
        public const string EditorPrefsKey = "FantasyMerchant.PlayModeTestRun";

        public static bool IsPlayModeTestRunActive
        {
            get
            {
#if UNITY_EDITOR
                return UnityEditor.EditorPrefs.GetBool(EditorPrefsKey, false);
#else
                return false;
#endif
            }
        }

        public static bool IsInitTestRunnerScene(Scene scene)
        {
            if (!scene.IsValid())
            {
                return false;
            }

            string name = scene.name ?? string.Empty;
            if (name.IndexOf("InitTestScene", System.StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return true;
            }

            string path = scene.path ?? string.Empty;
            return path.IndexOf("InitTestScene", System.StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public static bool ShouldSuppressGameplayBoot()
        {
            if (IsPlayModeTestRunActive)
            {
                return true;
            }

            return IsInitTestRunnerScene(SceneManager.GetActiveScene());
        }
    }
}
