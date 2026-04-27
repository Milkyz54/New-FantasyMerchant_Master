using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Tools.Editor
{
    public static class SceneSetupTool
    {
        private const string MainScenePath = "Assets/Scenes/Main.unity";

        [MenuItem("FantasyMerchant/Setup Main Scene")]
        public static void SetupMainScene()
        {
            Scene scene = OpenOrCreateMainScene();

            GameObject player = EnsureObject("Player", new Vector3(0f, 0f, 0f), Color.white, sortingOrder: 10, scale: Vector3.one);
            Rigidbody2D playerBody = EnsureRigidbody(player);
            playerBody.gravityScale = 0f;
            playerBody.freezeRotation = true;
            EnsureComponent(player, "UnityEngine.BoxCollider2D");
            EnsureComponent(player, "FantasyMerchant.Player.PlayerController");
            player.tag = "Player";

            GameObject house = EnsureObject("House", new Vector3(-5f, 3f, 0f), new Color(0f, 0.5333334f, 1f, 1f), sortingOrder: 5, scale: new Vector3(1.5f, 1.5f, 1f));
            EnsureTriggerCollider(house);
            EnsureComponent(house, "FantasyMerchant.Map.HouseInteraction");
            TrySetTag(house, "Interactable");

            GameObject farmZone = EnsureObject("FarmZone", new Vector3(5f, 3f, 0f), Color.green, sortingOrder: 2, scale: new Vector3(2f, 2f, 1f));
            EnsureTriggerCollider(farmZone);

            GameObject dungeonGate = EnsureObject("DungeonGate", new Vector3(0f, -5f, 0f), Color.red, sortingOrder: 2, scale: new Vector3(2f, 2f, 1f));
            EnsureTriggerCollider(dungeonGate);

            GameObject cityZone = EnsureObject("CityZone", new Vector3(5f, -3f, 0f), Color.yellow, sortingOrder: 2, scale: new Vector3(2f, 2f, 1f));
            EnsureTriggerCollider(cityZone);

            GameObject testEnemy = EnsureObject("TestEnemy", new Vector3(3f, 0f, 0f), new Color(1f, 0.55f, 0f, 1f), sortingOrder: 8, scale: Vector3.one);
            EnsureComponent(testEnemy, "UnityEngine.BoxCollider2D");
            EnsureComponent(testEnemy, "FantasyMerchant.Combat.Dungeon.SimpleEnemy");
            GameObject hpBarCanvas = EnsureWorldSpaceCanvas(testEnemy, "HPBarCanvas");
            Component hpBar = EnsureComponent(hpBarCanvas, "FantasyMerchant.UI.HPBarUI");
            WireEnemyHpBar(testEnemy, hpBar);

            GameObject canvas = EnsureCanvas();
            GameObject sleepPanel = EnsureUiPanel(canvas, "SleepPanel", active: false);
            Component sleepPanelComponent = EnsureComponent(sleepPanel, "FantasyMerchant.UI.SleepPanel");
            GameObject dailySummaryPanel = EnsureUiPanel(canvas, "DailySummaryPanel", active: false);
            EnsureComponent(dailySummaryPanel, "FantasyMerchant.UI.DailySummaryPanel");

            EnsureHouseSleepReference(house, sleepPanel, player);
            EnsureSleepSummaryReference(sleepPanelComponent, dailySummaryPanel);
            EnsureMainCamera(8f);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, MainScenePath);
            Debug.Log("✅ Scene setup complete!");
        }

        private static Scene OpenOrCreateMainScene()
        {
            if (System.IO.File.Exists(MainScenePath))
            {
                return EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, MainScenePath);
            return scene;
        }

        private static GameObject EnsureObject(string name, Vector3 position, Color color, int sortingOrder, Vector3 scale)
        {
            GameObject go = GameObject.Find(name) ?? new GameObject(name);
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

        private static GameObject EnsureCanvas()
        {
            GameObject canvasGo = GameObject.Find("Canvas");
            if (canvasGo == null)
            {
                canvasGo = new GameObject("Canvas");
            }

            Canvas canvas = canvasGo.GetComponent<Canvas>();
            if (canvas == null)
            {
                canvas = canvasGo.AddComponent<Canvas>();
            }

            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            EnsureComponent(canvasGo, "UnityEngine.UI.CanvasScaler");
            EnsureComponent(canvasGo, "UnityEngine.UI.GraphicRaycaster");
            return canvasGo;
        }

        private static GameObject EnsureWorldSpaceCanvas(GameObject parent, string canvasName)
        {
            Transform child = parent.transform.Find(canvasName);
            GameObject canvasObject = child != null ? child.gameObject : new GameObject(canvasName);
            canvasObject.transform.SetParent(parent.transform, false);
            canvasObject.transform.localPosition = new Vector3(0f, 1.2f, 0f);
            canvasObject.transform.localScale = Vector3.one;

            Canvas canvas = canvasObject.GetComponent<Canvas>();
            if (canvas == null)
            {
                canvas = canvasObject.AddComponent<Canvas>();
            }

            canvas.renderMode = RenderMode.WorldSpace;
            EnsureComponent(canvasObject, "UnityEngine.UI.CanvasScaler");
            EnsureComponent(canvasObject, "UnityEngine.UI.GraphicRaycaster");
            return canvasObject;
        }

        private static GameObject EnsureUiPanel(GameObject canvas, string panelName, bool active)
        {
            Transform child = canvas.transform.Find(panelName);
            GameObject panel = child != null ? child.gameObject : new GameObject(panelName);
            panel.transform.SetParent(canvas.transform, false);

            RectTransform rect = panel.GetComponent<RectTransform>();
            if (rect == null)
            {
                rect = panel.AddComponent<RectTransform>();
            }

            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(320f, 180f);
            panel.SetActive(active);
            return panel;
        }

        private static void EnsureHouseSleepReference(GameObject house, GameObject sleepPanel, GameObject player)
        {
            Component houseInteraction = EnsureComponent(house, "FantasyMerchant.Map.HouseInteraction");
            if (houseInteraction == null)
            {
                return;
            }

            SerializedObject so = new SerializedObject(houseInteraction);
            SerializedProperty panelProp = so.FindProperty("sleepPanel");
            if (panelProp != null)
            {
                panelProp.objectReferenceValue = sleepPanel.GetComponent("FantasyMerchant.UI.SleepPanel");
            }

            SerializedProperty playerProp = so.FindProperty("playerTransform");
            if (playerProp != null)
            {
                playerProp.objectReferenceValue = player.transform;
            }

            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void EnsureSleepSummaryReference(Component sleepPanel, GameObject dailySummaryPanel)
        {
            if (sleepPanel == null)
            {
                return;
            }

            SerializedObject so = new SerializedObject(sleepPanel);
            SerializedProperty summaryProp = so.FindProperty("dailySummaryPanel");
            if (summaryProp != null)
            {
                summaryProp.objectReferenceValue = dailySummaryPanel;
            }

            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void WireEnemyHpBar(GameObject enemy, Component hpBar)
        {
            if (enemy == null || hpBar == null)
            {
                return;
            }

            Component simpleEnemy = enemy.GetComponent("FantasyMerchant.Combat.Dungeon.SimpleEnemy");
            if (simpleEnemy == null)
            {
                return;
            }

            SerializedObject so = new SerializedObject(simpleEnemy);
            SerializedProperty hpBarProp = so.FindProperty("hpBarUi");
            if (hpBarProp != null)
            {
                hpBarProp.objectReferenceValue = hpBar;
            }

            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void EnsureMainCamera(float orthographicSize)
        {
            Camera camera = Camera.main;
            if (camera == null)
            {
                GameObject cameraGo = GameObject.Find("Main Camera") ?? new GameObject("Main Camera");
                cameraGo.tag = "MainCamera";
                camera = cameraGo.GetComponent<Camera>();
                if (camera == null)
                {
                    camera = cameraGo.AddComponent<Camera>();
                }
            }

            camera.transform.position = new Vector3(0f, 0f, -10f);
            camera.orthographic = true;
            camera.orthographicSize = orthographicSize;
        }

        private static Rigidbody2D EnsureRigidbody(GameObject target)
        {
            Rigidbody2D body = target.GetComponent<Rigidbody2D>();
            if (body == null)
            {
                body = target.AddComponent<Rigidbody2D>();
            }

            return body;
        }

        private static Component EnsureComponent(GameObject target, string typeName)
        {
            Type type = ResolveType(typeName);
            if (type == null || !typeof(Component).IsAssignableFrom(type))
            {
                return null;
            }

            Component existing = target.GetComponent(type);
            return existing ?? target.AddComponent(type);
        }

        private static Type ResolveType(string typeName)
        {
            Type type = Type.GetType(typeName);
            if (type != null)
            {
                return type;
            }

            return AppDomain.CurrentDomain
                .GetAssemblies()
                .Select(assembly => assembly.GetType(typeName))
                .FirstOrDefault(found => found != null);
        }

        private static void TrySetTag(GameObject target, string tag)
        {
            if (string.IsNullOrWhiteSpace(tag))
            {
                return;
            }

            string[] tags = UnityEditorInternal.InternalEditorUtility.tags;
            for (int i = 0; i < tags.Length; i++)
            {
                if (tags[i] == tag)
                {
                    target.tag = tag;
                    return;
                }
            }
        }

        private static Sprite CreateSquareSprite(string textureName, Color color)
        {
            Texture2D texture = new Texture2D(32, 32, TextureFormat.RGBA32, false)
            {
                name = textureName,
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };

            Color[] pixels = new Color[32 * 32];
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = color;
            }

            texture.SetPixels(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, 32f, 32f), new Vector2(0.5f, 0.5f), 32f);
        }
    }
}
