using System.Collections.Generic;
using FantasyMerchant.Map;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Farm
{
    public static class WinterForestVisualSync
    {
        private const string RootName = "WinterForestSpawnRoot";
        private static readonly Dictionary<string, GameObject> SceneRoots = new Dictionary<string, GameObject>();

        public static void SyncScene(string sceneName)
        {
            if (string.IsNullOrWhiteSpace(sceneName))
            {
                return;
            }

            Scene scene = SceneManager.GetSceneByName(sceneName);
            if (!scene.IsValid() || !scene.isLoaded)
            {
                return;
            }

            GameObject root = GetOrCreateRoot(scene);
            ClearChildren(root.transform);

            IReadOnlyList<WinterForestSpawnEntry> entries = WinterForestWorldState.ActiveEntries;
            for (int i = 0; i < entries.Count; i++)
            {
                WinterForestSpawnEntry entry = entries[i];
                if (entry == null ||
                    !string.Equals(entry.sceneName, sceneName, System.StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                GameObject go = new GameObject(
                    entry.spawnKind == WinterForestSpawnKind.Deer
                        ? "WinterDeer"
                        : $"WinterSpawn_{entry.spawnKind}");
                go.transform.SetParent(root.transform, false);
                go.transform.position = entry.Position;
                go.SetActive(false);
                if (entry.spawnKind == WinterForestSpawnKind.Deer)
                {
                    go.AddComponent<WinterForestDeerInteract>().Configure(entry);
                }
                else
                {
                    go.AddComponent<WinterForestResourcePickup>().Configure(entry);
                }

                go.SetActive(true);
            }
        }

        public static void SyncAllLoadedScenes()
        {
            SyncScene(WinterForestSpawnRules.ForestSceneName);
        }

        public static void DestroyAllVisuals()
        {
            foreach (KeyValuePair<string, GameObject> pair in SceneRoots)
            {
                if (pair.Value != null)
                {
                    Object.Destroy(pair.Value);
                }
            }

            SceneRoots.Clear();
        }

        private static GameObject GetOrCreateRoot(Scene scene)
        {
            if (SceneRoots.TryGetValue(scene.name, out GameObject cached) && cached != null)
            {
                return cached;
            }

            GameObject[] roots = scene.GetRootGameObjects();
            for (int i = 0; i < roots.Length; i++)
            {
                if (roots[i] != null && roots[i].name == RootName)
                {
                    SceneRoots[scene.name] = roots[i];
                    return roots[i];
                }
            }

            GameObject root = new GameObject(RootName);
            SceneManager.MoveGameObjectToScene(root, scene);
            if (string.Equals(scene.name, ForestNavContext.ForestSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                GameObject forestRoot = GameObject.Find("ForestRoot");
                if (forestRoot != null)
                {
                    root.transform.SetParent(forestRoot.transform, false);
                }
            }

            SceneRoots[scene.name] = root;
            return root;
        }

        private static void ClearChildren(Transform root)
        {
            for (int i = root.childCount - 1; i >= 0; i--)
            {
                Object.Destroy(root.GetChild(i).gameObject);
            }
        }
    }
}
