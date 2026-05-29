using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Farm
{
    /// <summary>
    /// FT-3: installs the free-form tilling controller at runtime so the hero can prepare plant plots
    /// ANYWHERE (equip Hoe + press [E] on open ground). Main only (per design). New system — does not
    /// touch existing scene objects or the legacy farm.
    /// </summary>
    public static class WorldFarmRuntimeBootstrap
    {
        private const string RuntimeRootName = "WorldFarmRuntimeRoot";
        private const string TargetScene = "Main";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AfterSceneLoad()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
            TryApply(SceneManager.GetActiveScene());
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            TryApply(scene);
        }

        internal static void TryApply(Scene scene)
        {
            if (!scene.IsValid() ||
                !string.Equals(scene.name, TargetScene, System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            GameObject root = EnsureRuntimeRoot(scene);
            if (root.GetComponent<WorldFarmTillController>() != null)
            {
                return;
            }

            root.AddComponent<WorldFarmTillController>();
        }

        private static GameObject EnsureRuntimeRoot(Scene scene)
        {
            GameObject[] roots = scene.GetRootGameObjects();
            for (int i = 0; i < roots.Length; i++)
            {
                if (roots[i] != null && roots[i].name == RuntimeRootName)
                {
                    return roots[i];
                }
            }

            GameObject root = new GameObject(RuntimeRootName);
            SceneManager.MoveGameObjectToScene(root, scene);
            return root;
        }
    }
}
