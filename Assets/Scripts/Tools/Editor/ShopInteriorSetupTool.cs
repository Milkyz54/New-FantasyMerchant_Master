using System;
using System.Collections.Generic;
using FantasyMerchant.Core;
using FantasyMerchant.Map;
using FantasyMerchant.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Tools.Editor
{
    /// <summary>Creates empty ShopInterior_* scene shells and registers them in Build Settings.</summary>
    public static class ShopInteriorSetupTool
    {
        private const string ScenesFolder = "Assets/Scenes";

        [MenuItem("FantasyMerchant/Shop Interiors/Create All Shop Interior Scenes")]
        public static void CreateAllShopInteriorScenes()
        {
            EnsureScenesFolder();
            IReadOnlyList<ShopInteriorDef> interiors = ShopInteriorRegistry.Interiors;
            for (int i = 0; i < interiors.Count; i++)
            {
                CreateShopInteriorScene(interiors[i]);
            }

            AddShopInteriorsToBuildSettings();
            AssetDatabase.SaveAssets();
            Debug.Log($"[OK] Created/updated {interiors.Count} shop interior scenes and Build Settings entries.");
        }

        [MenuItem("FantasyMerchant/Shop Interiors/Add Shop Interiors To Build Settings")]
        public static void AddShopInteriorsToBuildSettingsMenu()
        {
            AddShopInteriorsToBuildSettings();
            Debug.Log("[OK] Shop interior scenes added to Build Settings.");
        }

        private static void EnsureScenesFolder()
        {
            if (!AssetDatabase.IsValidFolder(ScenesFolder))
            {
                AssetDatabase.CreateFolder("Assets", "Scenes");
            }
        }

        private static void CreateShopInteriorScene(ShopInteriorDef def)
        {
            string path = $"{ScenesFolder}/{def.SceneName}.unity";
            Scene scene;
            if (System.IO.File.Exists(path))
            {
                scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            }
            else
            {
                scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            }

            EnsurePlayerAndCamera(scene, def.PlayerSpawn, 7f);
            EnsureInteractionManagerInScene();
            FindOrCreateRoot(scene, "ShopInteriorRoot");
            ShopInteriorLegacyForestCleanup.StripLegacyContent(scene);
            EditorSceneManager.SaveScene(scene, path);
        }

        private static void AddShopInteriorsToBuildSettings()
        {
            IReadOnlyList<ShopInteriorDef> interiors = ShopInteriorRegistry.Interiors;
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            for (int i = 0; i < interiors.Count; i++)
            {
                string path = $"{ScenesFolder}/{interiors[i].SceneName}.unity";
                bool found = false;
                for (int s = 0; s < scenes.Count; s++)
                {
                    if (string.Equals(scenes[s].path, path, StringComparison.OrdinalIgnoreCase))
                    {
                        scenes[s] = new EditorBuildSettingsScene(path, true);
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    scenes.Add(new EditorBuildSettingsScene(path, true));
                }
            }

            EditorBuildSettings.scenes = scenes.ToArray();
        }

        private static GameObject FindOrCreateRoot(Scene scene, string name)
        {
            GameObject existing = FindNamedInScene(scene, name);
            if (existing != null)
            {
                return existing;
            }

            GameObject root = new GameObject(name);
            SceneManager.MoveGameObjectToScene(root, scene);
            return root;
        }

        private static void EnsurePlayerAndCamera(Scene scene, Vector3 playerPosition, float orthoSize)
        {
            GameObject player = FindPlayerInScene(scene);
            if (player == null)
            {
                player = new GameObject("Player");
                player.tag = "Player";
                SceneManager.MoveGameObjectToScene(player, scene);
            }

            player.transform.position = playerPosition;
            Rigidbody2D body = player.GetComponent<Rigidbody2D>();
            if (body == null)
            {
                body = player.AddComponent<Rigidbody2D>();
            }

            body.gravityScale = 0f;
            body.freezeRotation = true;
            body.constraints = RigidbodyConstraints2D.FreezeRotation;
            if (player.GetComponent<BoxCollider2D>() == null)
            {
                player.AddComponent<BoxCollider2D>();
            }

            if (player.GetComponent<PlayerController>() == null)
            {
                player.AddComponent<PlayerController>();
            }

            if (player.GetComponent<PlayerStats>() == null)
            {
                player.AddComponent<PlayerStats>();
            }

            Camera cam = FindCameraInScene(scene);
            if (cam == null)
            {
                GameObject camGo = new GameObject("Main Camera");
                camGo.tag = "MainCamera";
                cam = camGo.AddComponent<Camera>();
                SceneManager.MoveGameObjectToScene(cam.gameObject, scene);
            }

            cam.transform.position = new Vector3(playerPosition.x, playerPosition.y, -10f);
            cam.orthographic = true;
            cam.orthographicSize = orthoSize;
            if (cam.GetComponent<CameraFollow2D>() == null)
            {
                CameraFollow2D follow = cam.gameObject.AddComponent<CameraFollow2D>();
                SerializedObject fso = new SerializedObject(follow);
                SerializedProperty targetProp = fso.FindProperty("target");
                if (targetProp != null)
                {
                    targetProp.objectReferenceValue = player.transform;
                }

                fso.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static void EnsureInteractionManagerInScene()
        {
            if (UnityEngine.Object.FindFirstObjectByType<InteractionManager>() != null)
            {
                return;
            }

            new GameObject("InteractionManager").AddComponent<InteractionManager>();
        }

        private static GameObject FindPlayerInScene(Scene scene)
        {
            if (!scene.IsValid())
            {
                return null;
            }

            GameObject[] roots = scene.GetRootGameObjects();
            for (int r = 0; r < roots.Length; r++)
            {
                Transform[] all = roots[r].GetComponentsInChildren<Transform>(true);
                for (int i = 0; i < all.Length; i++)
                {
                    if (all[i].CompareTag("Player"))
                    {
                        return all[i].gameObject;
                    }
                }
            }

            return null;
        }

        private static Camera FindCameraInScene(Scene scene)
        {
            if (!scene.IsValid())
            {
                return null;
            }

            GameObject[] roots = scene.GetRootGameObjects();
            for (int r = 0; r < roots.Length; r++)
            {
                Camera[] cameras = roots[r].GetComponentsInChildren<Camera>(true);
                for (int i = 0; i < cameras.Length; i++)
                {
                    if (cameras[i].CompareTag("MainCamera"))
                    {
                        return cameras[i];
                    }
                }
            }

            return null;
        }

        private static GameObject FindNamedInScene(Scene scene, string name)
        {
            if (!scene.IsValid())
            {
                return null;
            }

            GameObject[] roots = scene.GetRootGameObjects();
            for (int r = 0; r < roots.Length; r++)
            {
                Transform[] all = roots[r].GetComponentsInChildren<Transform>(true);
                for (int i = 0; i < all.Length; i++)
                {
                    if (string.Equals(all[i].name, name, StringComparison.Ordinal))
                    {
                        return all[i].gameObject;
                    }
                }
            }

            return null;
        }
    }
}
