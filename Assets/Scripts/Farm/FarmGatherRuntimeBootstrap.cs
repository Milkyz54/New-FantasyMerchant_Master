using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Farm
{
    /// <summary>
    /// FT-2: spawns gather nodes at runtime so the gathering loop is playable without editing scene
    /// assets. New system only — does not touch existing scene objects or systems.
    /// FT-2b: nodes are scattered across each scene's play rect by <see cref="FarmGatherRuntimeSpawner"/>,
    /// which skips spots occupied by colliders (house / warps / buildings). Many in Main / ForestZone /
    /// LakeZone, only a few in CityIndoor. Areas / counts are tunable here.
    /// </summary>
    public static class FarmGatherRuntimeBootstrap
    {
        private const string RuntimeRootName = "FarmGatherRuntimeRoot";

        private readonly struct SceneSpawnConfig
        {
            public readonly Bounds Area;
            public readonly int Count;
            public readonly float Spacing;

            public SceneSpawnConfig(Bounds area, int count, float spacing)
            {
                Area = area;
                Count = count;
                Spacing = spacing;
            }
        }

        // Bounds(center, full-size). Spread wide so nodes cover the whole map; overlap-skip keeps them
        // off the house / warps / shops. CityIndoor (commercial) intentionally gets only a few.
        private static readonly Dictionary<string, SceneSpawnConfig> ConfigByScene =
            new Dictionary<string, SceneSpawnConfig>(System.StringComparer.OrdinalIgnoreCase)
            {
                // 11 is how many ever fitted on the old, smaller yard; the wider one must not hand out more.
                ["Main"] = new SceneSpawnConfig(new Bounds(Vector3.zero, new Vector3(48f, 24f, 0.1f)), 11, 2.4f),
                ["ForestZone"] = new SceneSpawnConfig(new Bounds(Vector3.zero, new Vector3(24f, 14f, 0.1f)), 18, 2.4f),
                // The dry sand lies mostly west of the pier.
                ["LakeZone"] = new SceneSpawnConfig(new Bounds(new Vector3(-5.25f, 0f, 0f), new Vector3(36f, 14f, 0.1f)), 16, 2.4f),
                // On the lawn below the building lots; the streets belong to the shops.
                ["CityIndoor"] = new SceneSpawnConfig(new Bounds(new Vector3(18f, -14.4f, 0f), new Vector3(32f, 4.4f, 0.1f)), 4, 2.2f),
            };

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
            if (!scene.IsValid() || !ConfigByScene.TryGetValue(scene.name, out SceneSpawnConfig cfg))
            {
                return;
            }

            GameObject root = EnsureRuntimeRoot(scene);
            if (root.GetComponent<FarmGatherRuntimeSpawner>() != null)
            {
                return;
            }

            FarmGatherRuntimeSpawner spawner = root.AddComponent<FarmGatherRuntimeSpawner>();
            spawner.Area = cfg.Area;
            spawner.TargetCount = cfg.Count;
            spawner.Spacing = cfg.Spacing;
        }

        private static GameObject EnsureRuntimeRoot(Scene scene)
        {
            // Search only within the target scene so additively-loaded scenes never clobber each other.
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
