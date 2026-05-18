using System;
using System.IO;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Map;
using FantasyMerchant.NPC;
using FantasyMerchant.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Tools.Editor
{
    public static class ZoneSceneSetupTool
    {
        private const string ForestScenePath = "Assets/Scenes/ForestZone.unity";
        private const string CityScenePath = "Assets/Scenes/CityIndoor.unity";
        private const string MainScenePath = "Assets/Scenes/Main.unity";

        [MenuItem("FantasyMerchant/Zone Scenes/Create ForestZone + CityIndoor Scenes")]
        public static void CreateZoneScenes()
        {
            EnsureScenesFolder();
            CreateForestZoneScene();
            CreateCityIndoorScene();
            AddScenesToBuildSettings();
            AssetDatabase.SaveAssets();
            Debug.Log("[OK] ForestZone + CityIndoor scenes created and added to Build Settings.");
        }

        [MenuItem("FantasyMerchant/Zone Scenes/Wire Main Warp Gates")]
        public static void WireMainWarpGates()
        {
            Scene scene = EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
            EnsureCommerceHubGate(new Vector3(8f, -2f, 0f));
            EnsureForestZoneGate(new Vector3(-10f, 0f, 0f));
            EnsureInteractionManagerInScene();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, MainScenePath);
            Debug.Log("[OK] Main warp gates saved.");
        }

        [MenuItem("FantasyMerchant/Zone Scenes/Apply Main Cleanup (disable moved content)")]
        public static void ApplyMainCleanup()
        {
            Scene scene = EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
            SetActiveByName("NpcShopSeedMerchant", false);
            SetActiveByName("NpcShopLivestockMerchant", false);
            SetActiveByName("NpcShopMaterialMerchant", false);
            SetActiveByName("NpcShopBuildingMerchant", false);
            SetActiveByName("DungeonGate", false);
            SetActiveByName("WaterZone", false);
            SetActiveByName("KappaNpcPlaceholder", false);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, MainScenePath);
            Debug.Log("[OK] Main cleanup: disabled merchants, legacy dungeon gate, and kappa water on Main.");
        }

        [MenuItem("FantasyMerchant/Zone Scenes/Setup All (Scenes + Main Gates + Cleanup)")]
        public static void SetupAll()
        {
            CreateZoneScenes();
            WireMainWarpGates();
            ApplyMainCleanup();
        }

        /// <summary>Batch entry: scenes + Main gates only (keeps Main merchants active for Step 1 safety).</summary>
        public static void SetupScenesAndGatesWithoutCleanup()
        {
            CreateZoneScenes();
            WireMainWarpGates();
            AssetDatabase.SaveAssets();
            Debug.Log("[OK] Zone scenes + Main warp gates (cleanup NOT applied).");
        }

        private static void EnsureScenesFolder()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            {
                AssetDatabase.CreateFolder("Assets", "Scenes");
            }
        }

        private static void CreateForestZoneScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EnsurePlayerAndCamera(scene, new Vector3(-12f, 0f, 0f), 9.5f);
            EnsureInteractionManagerInScene();
            EnsureMapZoneManagerInScene();

            GameObject root = EnsureZoneRoot(scene, "ForestRoot");
            EnsureGround(scene, root.transform, "ForestTrail", new Vector3(0f, 0f, 0f), new Vector3(28f, 6f, 1f),
                new Color(0.2f, 0.55f, 0.25f, 1f));

            EnsureTriggerZone(scene, root.transform, "ForestExitPortal", new Vector3(-12f, 0f, 0f), new Vector3(2f, 2f, 1f),
                new Color(0.4f, 0.7f, 0.4f, 1f), typeof(ForestExitPortal));

            GameObject water = EnsureObject(scene, "WaterZone", new Vector3(0f, 0f, 0f), new Color(0f, 0.75f, 0.9f, 1f), 1,
                new Vector3(4f, 2f, 1f));
            water.transform.SetParent(root.transform, false);
            EnsureKappaPlaceholder(scene, water.transform.position + new Vector3(1.1f, 0f, 0f));

            GameObject gate = EnsureObject(scene, "DungeonGate", new Vector3(12f, 0f, 0f), Color.red, 2, new Vector3(2f, 2f, 1f));
            gate.transform.SetParent(root.transform, false);
            EnsureTriggerCollider(gate);
            gate.AddComponent<DungeonGate>();
            ZoneTrigger zoneTrigger = gate.AddComponent<ZoneTrigger>();
            zoneTrigger.Configure(ZoneType.DungeonEntrance, null);

            EditorSceneManager.SaveScene(scene, ForestScenePath);
        }

        private static void CreateCityIndoorScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EnsurePlayerAndCamera(scene, new Vector3(0f, 0f, 0f), 8f);
            EnsureInteractionManagerInScene();

            GameObject root = EnsureZoneRoot(scene, "CityIndoorRoot");
            EnsureGround(scene, root.transform, "CityFloor", Vector3.zero, new Vector3(24f, 14f, 1f),
                new Color(0.45f, 0.42f, 0.38f, 1f));

            EnsureShopArea(scene, root.transform, "ShopArea_Seed", new Vector3(-6f, 2f, 0f), NpcMerchantShopKind.SeedShop);
            EnsureShopArea(scene, root.transform, "ShopArea_Livestock", new Vector3(-2f, 2f, 0f), NpcMerchantShopKind.LivestockShop);
            EnsureShopArea(scene, root.transform, "ShopArea_Material", new Vector3(2f, 2f, 0f), NpcMerchantShopKind.MaterialShop);
            EnsureShopArea(scene, root.transform, "ShopArea_Building", new Vector3(6f, 2f, 0f), NpcMerchantShopKind.BuildingShop);
            EnsureShopArea(scene, root.transform, "ShopArea_Amusement", new Vector3(0f, -3f, 0f), null, new Color(0.9f, 0.5f, 0.2f, 1f));

            EnsureTriggerZone(scene, root.transform, "CityExitDoor", new Vector3(0f, -6f, 0f), new Vector3(3f, 1.5f, 1f),
                new Color(0.55f, 0.35f, 0.2f, 1f), typeof(CityExitPortal));

            EditorSceneManager.SaveScene(scene, CityScenePath);
        }

        private static void EnsureCommerceHubGate(Vector3 position)
        {
            Scene scene = SceneManager.GetActiveScene();
            GameObject gate = EnsureObject(scene, "CommerceHubGate", position, new Color(0.95f, 0.85f, 0.2f, 1f), 6,
                new Vector3(2.5f, 2f, 1f));
            EnsureTriggerCollider(gate);
            if (gate.GetComponent<CommerceHubWarp>() == null)
            {
                gate.AddComponent<CommerceHubWarp>();
            }

            Transform festival = gate.transform.Find("FestivalAnchor");
            if (festival == null)
            {
                GameObject anchor = new GameObject("FestivalAnchor");
                anchor.transform.SetParent(gate.transform, false);
                anchor.transform.localPosition = Vector3.zero;
            }
        }

        private static void EnsureForestZoneGate(Vector3 position)
        {
            Scene scene = SceneManager.GetActiveScene();
            GameObject gate = EnsureObject(scene, "ForestZoneGate", position, new Color(0.15f, 0.5f, 0.2f, 1f), 6,
                new Vector3(2.5f, 2f, 1f));
            EnsureTriggerCollider(gate);
            if (gate.GetComponent<ForestZoneWarp>() == null)
            {
                gate.AddComponent<ForestZoneWarp>();
            }
        }

        private static void EnsureShopArea(Scene scene, Transform parent, string name, Vector3 localPos, NpcMerchantShopKind? kind,
            Color? colorOverride = null)
        {
            Color color = colorOverride ?? new Color(0.35f, 0.55f, 0.85f, 1f);
            GameObject area = EnsureObject(scene, name, parent.position + localPos, color, 4, new Vector3(2.5f, 2f, 1f));
            area.transform.SetParent(parent, false);
            area.transform.localPosition = localPos;
            EnsureTriggerCollider(area);

            if (kind.HasValue)
            {
                NpcShopMerchantNpc merchant = area.GetComponent<NpcShopMerchantNpc>();
                if (merchant == null)
                {
                    merchant = area.AddComponent<NpcShopMerchantNpc>();
                }

                merchant.Configure(kind.Value);
            }
        }

        private static void EnsureTriggerZone(Scene scene, Transform parent, string name, Vector3 localPos, Vector3 scale, Color color,
            Type portalType)
        {
            GameObject go = EnsureObject(scene, name, parent.position + localPos, color, 5, scale);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            EnsureTriggerCollider(go);
            if (portalType != null && go.GetComponent(portalType) == null)
            {
                go.AddComponent(portalType);
            }
        }

        private static GameObject EnsureZoneRoot(Scene scene, string name)
        {
            GameObject root = FindNamedInScene(scene, name);
            if (root == null)
            {
                root = new GameObject(name);
                SceneManager.MoveGameObjectToScene(root, scene);
            }

            return root;
        }

        private static void EnsureGround(Scene scene, Transform parent, string name, Vector3 localPos, Vector3 scale, Color color)
        {
            GameObject floor = EnsureObject(scene, name, parent.position + localPos, color, 0, scale);
            floor.transform.SetParent(parent, false);
            floor.transform.localPosition = localPos;
        }

        private static void EnsureKappaPlaceholder(Scene scene, Vector3 position)
        {
            GameObject go = FindNamedInScene(scene, "KappaNpcPlaceholder");
            if (go == null)
            {
                go = new GameObject("KappaNpcPlaceholder");
                SceneManager.MoveGameObjectToScene(go, scene);
            }

            go.transform.position = position;
            EnsureTriggerCollider(go);
            if (go.GetComponent<KappaNpc>() == null)
            {
                go.AddComponent<KappaNpc>();
            }

            go.SetActive(false);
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

        private static void AddScenesToBuildSettings()
        {
            string[] paths = { ForestScenePath, CityScenePath };
            var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>(
                EditorBuildSettings.scenes);
            for (int i = 0; i < paths.Length; i++)
            {
                string path = paths[i];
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

        private static void SetActiveByName(string objectName, bool active)
        {
            GameObject[] all = UnityEngine.Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include,
                FindObjectsSortMode.None);
            for (int i = 0; i < all.Length; i++)
            {
                GameObject go = all[i];
                if (go != null && go.name == objectName)
                {
                    go.SetActive(active);
                }
            }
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
                    GameObject go = all[i].gameObject;
                    if (go.CompareTag("Player"))
                    {
                        return go;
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

        private static void EnsureInteractionManagerInScene()
        {
            if (UnityEngine.Object.FindFirstObjectByType<InteractionManager>() != null)
            {
                return;
            }

            GameObject managerGo = new GameObject("InteractionManager");
            managerGo.AddComponent<InteractionManager>();
        }

        private static void EnsureMapZoneManagerInScene()
        {
            if (UnityEngine.Object.FindFirstObjectByType<MapZoneManager>() != null)
            {
                return;
            }

            GameObject managerGo = new GameObject("MapZoneManager");
            managerGo.AddComponent<MapZoneManager>();
        }

        private static GameObject EnsureObject(Scene scene, string name, Vector3 position, Color color, int sortingOrder,
            Vector3 scale)
        {
            GameObject go = FindNamedInScene(scene, name);
            if (go == null)
            {
                go = new GameObject(name);
                SceneManager.MoveGameObjectToScene(go, scene);
            }

            go.transform.position = position;
            go.transform.localScale = scale;
            SpriteRenderer renderer = go.GetComponent<SpriteRenderer>();
            if (renderer == null)
            {
                renderer = go.AddComponent<SpriteRenderer>();
            }

            renderer.sprite = CreateSquareSprite(name + "_Sprite", color);
            renderer.color = color;
            renderer.sortingOrder = sortingOrder;
            return go;
        }

        private static void EnsureTriggerCollider(GameObject go)
        {
            BoxCollider2D collider = go.GetComponent<BoxCollider2D>();
            if (collider == null)
            {
                collider = go.AddComponent<BoxCollider2D>();
            }

            collider.isTrigger = true;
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

        private static Sprite CreateSquareSprite(string spriteName, Color color)
        {
            Texture2D tex = new Texture2D(32, 32, TextureFormat.RGBA32, false);
            Color[] pixels = new Color[32 * 32];
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = color;
            }

            tex.SetPixels(pixels);
            tex.Apply();
            tex.name = spriteName;
            return Sprite.Create(tex, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f), 32f);
        }
    }
}
