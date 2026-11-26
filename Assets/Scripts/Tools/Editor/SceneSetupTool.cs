using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using FantasyMerchant.UI;
using TMPro;
using UnityEngine.UI;
using FantasyMerchant.NPC;
using FantasyMerchant.Core;
using FantasyMerchant.Combat.BossRaid;
using FantasyMerchant.City;
using FantasyMerchant.Farm;
using FantasyMerchant.Economy;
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

            // Destroy all existing KappaNpcPlaceholder objects from prior test runs.
            // Keep this at the start of setup to avoid hierarchy spam.
            GameObject[] existingObjects = UnityEngine.Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None);
            for (int i = 0; i < existingObjects.Length; i++)
            {
                GameObject go = existingObjects[i];
                if (go != null && go.name.Contains("KappaNpcPlaceholder", StringComparison.Ordinal))
                {
                    GameObject.DestroyImmediate(go);
                }
            }

            // Cleanup orphan HP bar objects that may remain at scene root
            // and render as legacy red bars in the top-left.
            GameObject[] all = UnityEngine.Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None);
            for (int i = 0; i < all.Length; i++)
            {
                GameObject go = all[i];
                if (go == null)
                {
                    continue;
                }

                bool isLegacyHpObject = go.name == "HPBarCanvas" || go.name == "HPBarUI";
                if (!isLegacyHpObject)
                {
                    continue;
                }
                if (!IsUnderCombatOwner(go.transform))
                {
                    GameObject.DestroyImmediate(go);
                }
            }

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
            FarmTile[] farmTiles = EnsureFarmTilesUnderFarmZone(farmZone);
            Component farmInteraction = EnsureComponent(farmZone, "FantasyMerchant.Farm.FarmInteraction");

            GameObject dungeonGate = EnsureObject("DungeonGate", new Vector3(15f, 0f, 0f), Color.red, sortingOrder: 2, scale: new Vector3(2f, 2f, 1f));
            EnsureTriggerCollider(dungeonGate);

            GameObject cityZone = EnsureObject("CityZone", new Vector3(5f, -3f, 0f), Color.yellow, sortingOrder: 2, scale: new Vector3(2f, 2f, 1f));
            EnsureTriggerCollider(cityZone);

            GameObject loanSharkApeNpc = EnsureObject(
                "LoanSharkApeNpc",
                new Vector3(-6f, 3f, 0f),
                new Color(0.45f, 0.25f, 0.08f, 1f),
                sortingOrder: 9,
                scale: Vector3.one);
            EnsureComponent(loanSharkApeNpc, "FantasyMerchant.City.LoanSharkApeNpc");

            GameObject testEnemy = EnsureObject("TestEnemy", new Vector3(3f, 0f, 0f), new Color(1f, 0.55f, 0f, 1f), sortingOrder: 8, scale: Vector3.one);
            EnsureComponent(testEnemy, "UnityEngine.BoxCollider2D");
            EnsureComponent(testEnemy, "FantasyMerchant.Combat.Dungeon.SimpleEnemy");
            Rigidbody2D testEnemyBody = EnsureRigidbody(testEnemy);
            testEnemyBody.gravityScale = 0f;
            testEnemyBody.freezeRotation = true;
            testEnemyBody.bodyType = RigidbodyType2D.Kinematic;
            EnsureComponent(testEnemy, "FantasyMerchant.Combat.Dungeon.EnemyChaseAI");
            GameObject hpBarCanvas = EnsureWorldSpaceCanvas(testEnemy, "HPBarCanvas");
            Component hpBar = EnsureComponent(hpBarCanvas, "FantasyMerchant.UI.HPBarUI");
            WireEnemyHpBar(testEnemy, hpBar);

            GameObject canvas = EnsureCanvas();
            GameObject sleepPanel = EnsureUiPanel(canvas, "SleepPanel", active: false);
            Component sleepPanelComponent = EnsureComponent(sleepPanel, "FantasyMerchant.UI.SleepPanel");
            GameObject dailySummaryPanel = EnsureUiPanel(canvas, "DailySummaryPanel", active: false);
            EnsureComponent(dailySummaryPanel, "FantasyMerchant.UI.DailySummaryPanel");
            GameObject farmPanel = EnsureUiPanel(canvas, "FarmPanel", active: false);
            FarmPanel farmPanelComponent = farmPanel.GetComponent<FarmPanel>();
            if (farmPanelComponent == null)
            {
                farmPanelComponent = farmPanel.AddComponent<FarmPanel>();
            }
            EnsureFarmPanelUi(farmPanel, farmPanelComponent);

            EnsureFarmInteractionWiring(farmInteraction, farmPanelComponent, farmTiles);
            EnsureInteractionManagerInScene();

            EnsureHouseSleepReference(house, sleepPanel, player);
            EnsureSleepSummaryReference(sleepPanelComponent, dailySummaryPanel);
            EnsureGamePhaseManagerWiring();
            EnsureDelinquencyDailyCycleWiring();
            EnsureUiManagerWiring(canvas);
            EnsureMainCamera(8f);

            // Water zone (used for Kappa spawning).
            GameObject waterZone = EnsureObject(
                "WaterZone",
                new Vector3(0f, 1.5f, 0f),
                new Color(0f, 0.75f, 0.9f, 1f),
                sortingOrder: 1,
                scale: new Vector3(2f, 1f, 1f));

            // Remove all existing placeholders from previous setup/tests first.
            GameObject[] allObjects = UnityEngine.Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None);
            for (int i = 0; i < allObjects.Length; i++)
            {
                GameObject go = allObjects[i];
                if (go == null)
                {
                    continue;
                }

                if (go.name == "KappaNpcPlaceholder")
                {
                    GameObject.DestroyImmediate(go);
                }
            }

            // Create one placeholder only (inactive until KappaSpawnSystem activates it at runtime).
            GameObject kappaPlaceholder = new GameObject("KappaNpcPlaceholder");
            kappaPlaceholder.transform.position = waterZone.transform.position + new Vector3(1.1f, 0f, 0f);
            kappaPlaceholder.transform.localScale = Vector3.one;
            SpriteRenderer kappaRenderer = kappaPlaceholder.AddComponent<SpriteRenderer>();
            kappaRenderer.sprite = CreateSquareSprite("KappaNpcPlaceholder_Sprite", new Color(0.6f, 0f, 1f, 1f));
            kappaRenderer.color = new Color(0.6f, 0f, 1f, 1f);
            kappaRenderer.sortingOrder = 2;

            BoxCollider2D kappaCol = kappaPlaceholder.GetComponent<BoxCollider2D>();
            if (kappaCol == null)
            {
                kappaCol = kappaPlaceholder.AddComponent<BoxCollider2D>();
            }
            kappaCol.isTrigger = true;

            if (kappaPlaceholder.GetComponent<KappaNpc>() == null)
            {
                kappaPlaceholder.AddComponent<KappaNpc>();
            }

            kappaPlaceholder.SetActive(false);

            EnsureBossRaidTestHarness(canvas);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, MainScenePath);
            SetupStaminaHUD();
            Debug.Log("✅ Scene setup complete!");
        }

        [MenuItem("FantasyMerchant/Ensure UIManager In Main Scene")]
        public static void EnsureUiManagerInMainSceneMenu()
        {
            EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
            EnsureUiManagerWiring(EnsureCanvas());
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), MainScenePath);
            Debug.Log("✅ UIManager + GameBootstrapper.uiManager wiring saved.");
        }

        private static void EnsureUiManagerWiring(GameObject canvas)
        {
            if (canvas == null)
            {
                return;
            }

            GameBootstrapper bootstrap = UnityEngine.Object.FindFirstObjectByType<GameBootstrapper>();
            if (bootstrap == null)
            {
                Debug.LogWarning("[SceneSetupTool] GameBootstrapper not found — skip UIManager wiring.");
                return;
            }

            SerializedObject bso = new SerializedObject(bootstrap);
            SerializedProperty uiProp = bso.FindProperty("uiManager");
            if (uiProp != null && uiProp.objectReferenceValue != null)
            {
                return;
            }

            Transform systems = GameObject.Find("Systems")?.transform;
            GameObject uiHost = GameObject.Find("UIManager");
            UIManager uiMgr = uiHost != null ? uiHost.GetComponent<UIManager>() : null;
            if (uiMgr == null)
            {
                uiHost = new GameObject("UIManager");
                if (systems != null)
                {
                    uiHost.transform.SetParent(systems, false);
                }

                uiMgr = uiHost.AddComponent<UIManager>();
            }

            Transform ct = canvas.transform;
            Transform labelTf = ct.Find("GlobalStatusText");
            GameObject labelGo = labelTf != null ? labelTf.gameObject : new GameObject("GlobalStatusText");
            if (labelTf == null)
            {
                labelGo.transform.SetParent(ct, false);
                RectTransform rt = labelGo.AddComponent<RectTransform>();
                rt.anchorMin = new Vector2(0.5f, 0f);
                rt.anchorMax = new Vector2(0.5f, 0f);
                rt.pivot = new Vector2(0.5f, 0f);
                rt.anchoredPosition = new Vector2(0f, 16f);
                rt.sizeDelta = new Vector2(760f, 88f);
            }

            TextMeshProUGUI label = labelGo.GetComponent<TextMeshProUGUI>();
            if (label == null)
            {
                label = labelGo.AddComponent<TextMeshProUGUI>();
            }

            label.text = string.Empty;
            label.fontSize = 16;
            label.alignment = TextAlignmentOptions.Center;
            label.enableWordWrapping = true;
            TMP_FontAsset font = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
            if (font != null)
            {
                label.font = font;
            }

            Transform clearTf = ct.Find("ClearStatusButton");
            GameObject clearGo = clearTf != null ? clearTf.gameObject : new GameObject("ClearStatusButton");
            if (clearTf == null)
            {
                clearGo.transform.SetParent(ct, false);
                RectTransform brt = clearGo.AddComponent<RectTransform>();
                brt.anchorMin = new Vector2(0.5f, 0f);
                brt.anchorMax = new Vector2(0.5f, 0f);
                brt.pivot = new Vector2(0.5f, 0f);
                brt.anchoredPosition = new Vector2(0f, 110f);
                brt.sizeDelta = new Vector2(180f, 28f);
                Image img = clearGo.AddComponent<Image>();
                img.color = new Color(0.2f, 0.2f, 0.2f, 0.95f);
                clearGo.AddComponent<Button>();
                GameObject cap = new GameObject("Caption");
                cap.transform.SetParent(clearGo.transform, false);
                RectTransform crt = cap.AddComponent<RectTransform>();
                crt.anchorMin = Vector2.zero;
                crt.anchorMax = Vector2.one;
                crt.offsetMin = Vector2.zero;
                crt.offsetMax = Vector2.zero;
                TextMeshProUGUI capTmp = cap.AddComponent<TextMeshProUGUI>();
                capTmp.text = "Clear Status";
                capTmp.alignment = TextAlignmentOptions.Center;
                capTmp.fontSize = 16;
                if (font != null)
                {
                    capTmp.font = font;
                }
            }

            Button clearBtn = clearGo.GetComponent<Button>();
            if (clearBtn == null)
            {
                clearBtn = clearGo.AddComponent<Button>();
            }

            SerializedObject uso = new SerializedObject(uiMgr);
            uso.FindProperty("globalStatusText").objectReferenceValue = label;
            uso.FindProperty("clearStatusButton").objectReferenceValue = clearBtn;
            uso.FindProperty("maxStatusHistory").intValue = 3;
            uso.ApplyModifiedPropertiesWithoutUndo();

            MarketSystem market = UnityEngine.Object.FindFirstObjectByType<MarketSystem>();
            if (market != null)
            {
                uiMgr.BindMarketSystem(market);
            }

            if (uiProp != null)
            {
                uiProp.objectReferenceValue = uiMgr;
            }

            bso.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>
        /// Removes extra <see cref="KappaNpc"/> roots named exactly "KappaNpcPlaceholder", keeping one deterministic instance.
        /// </summary>
        [MenuItem("FantasyMerchant/Cleanup Duplicate KappaNpcPlaceholders")]
        public static void CleanupDuplicateKappaNpcPlaceholders()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            Scene scene = EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
            List<GameObject> placeholders = new List<GameObject>(32);
            GameObject[] roots = scene.GetRootGameObjects();
            for (int r = 0; r < roots.Length; r++)
            {
                CollectKappaPlaceholdersRecursive(roots[r].transform, placeholders);
            }

            if (placeholders.Count <= 1)
            {
                Debug.Log($"Kappa cleanup: found {placeholders.Count} KappaNpcPlaceholder with KappaNpc. Nothing to remove.");
                return;
            }

            placeholders.Sort((a, b) => a.GetInstanceID().CompareTo(b.GetInstanceID()));
            int removed = 0;
            for (int i = 1; i < placeholders.Count; i++)
            {
                if (placeholders[i] != null)
                {
                    UnityEngine.Object.DestroyImmediate(placeholders[i]);
                    removed++;
                }
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, MainScenePath);
            Debug.Log($"Kappa cleanup: kept 1 placeholder, removed {removed} duplicate(s).");
        }

        private static void CollectKappaPlaceholdersRecursive(Transform t, List<GameObject> outList)
        {
            if (t == null)
            {
                return;
            }

            GameObject go = t.gameObject;
            if (go.name == "KappaNpcPlaceholder" && go.GetComponent<KappaNpc>() != null)
            {
                outList.Add(go);
            }

            for (int c = 0; c < t.childCount; c++)
            {
                CollectKappaPlaceholdersRecursive(t.GetChild(c), outList);
            }
        }

        private static void EnsureFarmInteractionWiring(Component farmInteraction, FarmPanel farmPanel, FarmTile[] farmTiles)
        {
            if (farmInteraction == null)
            {
                return;
            }

            FarmSystem farmSystem = UnityEngine.Object.FindFirstObjectByType<FarmSystem>();
            SerializedObject so = new SerializedObject(farmInteraction);
            SerializedProperty farmPanelProp = so.FindProperty("farmPanel");
            if (farmPanelProp != null)
            {
                farmPanelProp.objectReferenceValue = farmPanel;
            }

            SerializedProperty farmSystemProp = so.FindProperty("farmSystem");
            if (farmSystemProp != null)
            {
                farmSystemProp.objectReferenceValue = farmSystem;
            }

            so.ApplyModifiedPropertiesWithoutUndo();

            if (farmPanel == null)
            {
                return;
            }

            SerializedObject panelSo = new SerializedObject(farmPanel);
            SerializedProperty panelSystem = panelSo.FindProperty("farmSystem");
            if (panelSystem != null)
            {
                panelSystem.objectReferenceValue = farmSystem;
            }

            SerializedProperty panelTiles = panelSo.FindProperty("farmTiles");
            if (panelTiles != null && panelTiles.isArray)
            {
                FarmTile[] tiles = farmTiles ?? System.Array.Empty<FarmTile>();
                panelTiles.arraySize = tiles.Length;
                for (int i = 0; i < tiles.Length; i++)
                {
                    panelTiles.GetArrayElementAtIndex(i).objectReferenceValue = tiles[i];
                }
            }

            panelSo.ApplyModifiedPropertiesWithoutUndo();
        }

        private static FarmTile[] EnsureFarmTilesUnderFarmZone(GameObject farmZone)
        {
            if (farmZone == null)
            {
                return System.Array.Empty<FarmTile>();
            }

            const int tileCount = 4;
            Vector2[] offsets =
            {
                new Vector2(-0.6f, 0.35f),
                new Vector2(0.6f, 0.35f),
                new Vector2(-0.6f, -0.45f),
                new Vector2(0.6f, -0.45f)
            };

            FarmTile[] tiles = new FarmTile[tileCount];
            for (int i = 0; i < tileCount; i++)
            {
                string tileName = $"FarmTile_{i + 1}";
                Transform existing = farmZone.transform.Find(tileName);
                GameObject tileGo = existing != null ? existing.gameObject : new GameObject(tileName);
                tileGo.transform.SetParent(farmZone.transform, false);
                tileGo.transform.localPosition = new Vector3(offsets[i].x, offsets[i].y, 0f);
                tileGo.transform.localScale = new Vector3(0.45f, 0.45f, 1f);

                SpriteRenderer sr = tileGo.GetComponent<SpriteRenderer>();
                if (sr == null)
                {
                    sr = tileGo.AddComponent<SpriteRenderer>();
                }

                sr.sprite = CreateSquareSprite(tileName + "_Sprite", new Color(0.28f, 0.2f, 0.1f, 1f));
                sr.color = new Color(0.28f, 0.2f, 0.1f, 1f);
                sr.sortingOrder = 3;

                BoxCollider2D col = tileGo.GetComponent<BoxCollider2D>();
                if (col == null)
                {
                    col = tileGo.AddComponent<BoxCollider2D>();
                }

                col.isTrigger = false;
                FarmTile tile = tileGo.GetComponent<FarmTile>();
                if (tile == null)
                {
                    tile = tileGo.AddComponent<FarmTile>();
                }

                tiles[i] = tile;
            }

            return tiles;
        }

        private static void EnsureFarmPanelUi(GameObject farmPanelGo, FarmPanel farmPanelComponent)
        {
            if (farmPanelGo == null)
            {
                return;
            }

            RectTransform panelRect = farmPanelGo.GetComponent<RectTransform>();
            if (panelRect == null)
            {
                panelRect = farmPanelGo.AddComponent<RectTransform>();
            }

            panelRect.anchorMin = new Vector2(0.5f, 0.5f);
            panelRect.anchorMax = new Vector2(0.5f, 0.5f);
            panelRect.pivot = new Vector2(0.5f, 0.5f);
            panelRect.anchoredPosition = Vector2.zero;
            panelRect.sizeDelta = new Vector2(400f, 300f);

            Image panelBg = farmPanelGo.GetComponent<Image>();
            if (panelBg == null)
            {
                panelBg = farmPanelGo.AddComponent<Image>();
            }

            panelBg.color = new Color(0.1f, 0.1f, 0.1f, 0.9f);
            panelBg.raycastTarget = true;

            Canvas panelCanvas = farmPanelGo.GetComponent<Canvas>();
            if (panelCanvas == null)
            {
                panelCanvas = farmPanelGo.AddComponent<Canvas>();
            }

            panelCanvas.overrideSorting = true;
            panelCanvas.sortingOrder = 100;
            EnsureComponent(farmPanelGo, "UnityEngine.UI.GraphicRaycaster");

            TextMeshProUGUI title = EnsurePanelText(farmPanelGo.transform, "Title", "Farm Panel", new Vector2(0f, 120f), 34f);
            title.alignment = TextAlignmentOptions.Center;

            Button plantBtn = EnsurePanelButton(farmPanelGo.transform, "PlantAllButton", "Plant All", new Vector2(0f, 45f));
            Button waterBtn = EnsurePanelButton(farmPanelGo.transform, "WaterAllButton", "Water All", new Vector2(0f, 0f));
            Button harvestBtn = EnsurePanelButton(farmPanelGo.transform, "HarvestAllButton", "Harvest All", new Vector2(0f, -45f));
            Button backBtn = EnsurePanelButton(farmPanelGo.transform, "BackButton", "Back", new Vector2(0f, -105f));
            backBtn.gameObject.SetActive(false);
            Button closeBtn = EnsurePanelButton(farmPanelGo.transform, "CloseButton", "Close", new Vector2(0f, -145f));
            RectTransform closeRect = closeBtn.GetComponent<RectTransform>();
            if (closeRect != null)
            {
                closeRect.sizeDelta = new Vector2(120f, 28f);
            }

            if (farmPanelComponent != null)
            {
                SerializedObject so = new SerializedObject(farmPanelComponent);
                SerializedProperty panelRoot = so.FindProperty("panelRoot");
                if (panelRoot != null)
                {
                    panelRoot.objectReferenceValue = farmPanelGo;
                }

                SerializedProperty plantProp = so.FindProperty("plantAllButton");
                if (plantProp != null)
                {
                    plantProp.objectReferenceValue = plantBtn;
                }

                SerializedProperty waterProp = so.FindProperty("waterAllButton");
                if (waterProp != null)
                {
                    waterProp.objectReferenceValue = waterBtn;
                }

                SerializedProperty harvestProp = so.FindProperty("harvestAllButton");
                if (harvestProp != null)
                {
                    harvestProp.objectReferenceValue = harvestBtn;
                }

                SerializedProperty backProp = so.FindProperty("backButton");
                if (backProp != null)
                {
                    backProp.objectReferenceValue = backBtn;
                }

                SerializedProperty titleProp = so.FindProperty("titleText");
                if (titleProp != null)
                {
                    titleProp.objectReferenceValue = title;
                }

                SerializedProperty closeProp = so.FindProperty("closeButton");
                if (closeProp != null)
                {
                    closeProp.objectReferenceValue = closeBtn;
                }

                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static TextMeshProUGUI EnsurePanelText(Transform parent, string name, string content, Vector2 anchoredPos, float fontSize)
        {
            Transform existing = parent.Find(name);
            GameObject textGo = existing != null ? existing.gameObject : new GameObject(name, typeof(RectTransform));
            textGo.transform.SetParent(parent, false);

            RectTransform rect = textGo.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = new Vector2(320f, 44f);

            TextMeshProUGUI text = textGo.GetComponent<TextMeshProUGUI>();
            if (text == null)
            {
                text = textGo.AddComponent<TextMeshProUGUI>();
            }

            text.text = content;
            text.fontSize = fontSize;
            text.color = Color.white;
            text.raycastTarget = false;
            return text;
        }

        private static Button EnsurePanelButton(Transform parent, string buttonName, string label, Vector2 anchoredPos)
        {
            Transform existing = parent.Find(buttonName);
            GameObject btnGo = existing != null ? existing.gameObject : new GameObject(buttonName, typeof(RectTransform), typeof(Image), typeof(Button));
            btnGo.transform.SetParent(parent, false);

            RectTransform rect = btnGo.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = new Vector2(220f, 34f);

            Image image = btnGo.GetComponent<Image>();
            image.color = new Color(0.2f, 0.45f, 0.2f, 1f);
            image.raycastTarget = true;

            Button button = btnGo.GetComponent<Button>();

            TextMeshProUGUI labelText = EnsurePanelText(btnGo.transform, "Label", label, Vector2.zero, 22f);
            labelText.alignment = TextAlignmentOptions.Center;
            RectTransform labelRect = labelText.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;
            return button;
        }

        private static void EnsureInteractionManagerInScene()
        {
            GameObject existing = GameObject.Find(nameof(InteractionManager));
            if (existing != null)
            {
                EnsureComponent(existing, "FantasyMerchant.Core.InteractionManager");
                return;
            }

            GameObject managerGo = new GameObject(nameof(InteractionManager));
            EnsureComponent(managerGo, "FantasyMerchant.Core.InteractionManager");
        }

        private static bool IsUnderCombatOwner(Transform t)
        {
            Transform cursor = t;
            while (cursor != null)
            {
                Component simpleEnemy = cursor.GetComponent("SimpleEnemy");
                Component raidBossEnemy = cursor.GetComponent("FantasyMerchant.Combat.BossRaid.RaidBossEnemy");
                if (simpleEnemy != null || raidBossEnemy != null)
                {
                    return true;
                }

                cursor = cursor.parent;
            }

            return false;
        }

        [MenuItem("FantasyMerchant/Setup Stamina HUD")]
        public static void SetupStaminaHUD()
        {
            Scene scene = OpenOrCreateMainScene();

            // Best-effort cleanup of legacy stamina/HP bars.
            // (We intentionally limit by name to avoid breaking unrelated UI.)
            GameObject oldPlayerHpCanvas = GameObject.Find("PlayerHpCanvas");
            if (oldPlayerHpCanvas != null)
            {
                GameObject.DestroyImmediate(oldPlayerHpCanvas);
            }

            // Best-effort: remove legacy stamina HUD controller components (script might already be missing).
            GameObject playerGo = GameObject.Find("Player");
            if (playerGo != null)
            {
                Component[] comps = playerGo.GetComponents<Component>();
                for (int i = 0; i < comps.Length; i++)
                {
                    Component comp = comps[i];
                    // Avoid a hard-coded class name token; we only want to catch the legacy controller component.
                    if (comp != null && comp.GetType().Name.StartsWith("StaminaBar") && comp.GetType().Name.EndsWith("Controller"))
                    {
                        GameObject.DestroyImmediate(comp);
                    }
                }
            }

            GameObject legacyCanvas = GameObject.Find("Canvas");
            if (legacyCanvas != null)
            {
                Component[] comps = legacyCanvas.GetComponents<Component>();
                for (int i = 0; i < comps.Length; i++)
                {
                    Component comp = comps[i];
                    if (comp != null && comp.GetType().Name.StartsWith("StaminaBar") && comp.GetType().Name.EndsWith("Controller"))
                    {
                        GameObject.DestroyImmediate(comp);
                    }
                }
            }

            GameObject[] allGos = UnityEngine.Object.FindObjectsByType<GameObject>(
                FindObjectsSortMode.None);
            for (int i = 0; i < allGos.Length; i++)
            {
                GameObject go = allGos[i];
                if (go == null)
                {
                    continue;
                }

                string n = go.name;
                bool shouldDelete = string.IsNullOrEmpty(n)
                    ? false
                    : (n.Contains("StaminaBar") ||
                       n.Contains("HPBar") ||
                       n.Contains("HealthBar") ||
                       n.Contains("PlayerHpCanvas"));

                if (shouldDelete)
                {
                    GameObject.DestroyImmediate(go);
                }
            }

            GameObject canvasGo = EnsureCanvas();

            // Remove legacy red overlay image if it exists on the Canvas root.
            // This avoids the old full-screen HP/stamina red bar covering the UI.
            Image canvasRootImage = canvasGo != null ? canvasGo.GetComponent<Image>() : null;
            if (canvasRootImage != null)
            {
                Color c = canvasRootImage.color;
                bool looksRed = c.a > 0.1f && c.r > 0.6f && c.g < 0.4f && c.b < 0.4f;
                bool looksLikeLegacy = canvasRootImage.gameObject.name.Contains("PlayerHpCanvas");
                if (looksRed || looksLikeLegacy)
                {
                    GameObject.DestroyImmediate(canvasRootImage.gameObject);
                }
            }

            // Create/replace StaminaHUD root
            Transform existing = canvasGo.transform.Find("StaminaHUD");
            if (existing != null)
            {
                GameObject.DestroyImmediate(existing.gameObject);
            }

            GameObject staminaHudGo = new GameObject("StaminaHUD", typeof(RectTransform));
            staminaHudGo.transform.SetParent(canvasGo.transform, false);

            RectTransform hudRect = staminaHudGo.GetComponent<RectTransform>();
            hudRect.anchorMin = new Vector2(0f, 1f);
            hudRect.anchorMax = new Vector2(0f, 1f);
            hudRect.pivot = new Vector2(0f, 1f);
            hudRect.anchoredPosition = new Vector2(160f, -30f);
            hudRect.sizeDelta = new Vector2(300f, 25f);

            StaminaHUD staminaHud = staminaHudGo.AddComponent<StaminaHUD>();

            // BG child
            GameObject bgGO = new GameObject("BG", typeof(RectTransform), typeof(Image));
            bgGO.transform.SetParent(staminaHudGo.transform, false);
            RectTransform bgRect = bgGO.GetComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.pivot = new Vector2(0f, 1f);
            bgRect.offsetMin = Vector2.zero;
            bgRect.offsetMax = Vector2.zero;
            Image bgImg = bgGO.GetComponent<Image>();
            bgImg.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);
            bgImg.raycastTarget = false;

            // Fill child
            GameObject fillGO = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fillGO.transform.SetParent(staminaHudGo.transform, false);
            RectTransform fillRect = fillGO.GetComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.pivot = new Vector2(0f, 1f);
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
            Image fillImg = fillGO.GetComponent<Image>();
            fillImg.color = new Color(0.2f, 0.8f, 0.2f, 1f);
            fillImg.type = Image.Type.Filled;
            fillImg.fillMethod = Image.FillMethod.Horizontal;
            fillImg.fillOrigin = 0;
            fillImg.fillAmount = 1f;
            fillImg.raycastTarget = false;

            // Wire SerializedObject reference: StaminaHUD.fillImage
            SerializedObject so = new SerializedObject(staminaHud);
            SerializedProperty fillProp = so.FindProperty("fillImage");
            if (fillProp != null)
            {
                fillProp.objectReferenceValue = fillImg;
            }
            so.ApplyModifiedPropertiesWithoutUndo();

            SetupHeroSwapCooldownHud(canvasGo);

            SetupPlayerHpHud(canvasGo);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, MainScenePath);
            Debug.Log("✅ Stamina HUD setup complete!");
        }

        private static void SetupPlayerHpHud(GameObject canvasGo)
        {
            if (canvasGo == null)
            {
                return;
            }

            Transform existing = canvasGo.transform.Find("PlayerHpHUD");
            if (existing != null)
            {
                GameObject.DestroyImmediate(existing.gameObject);
            }

            GameObject hpHudGo = new GameObject("PlayerHpHUD", typeof(RectTransform));
            hpHudGo.transform.SetParent(canvasGo.transform, false);

            RectTransform hpRect = hpHudGo.GetComponent<RectTransform>();
            hpRect.anchorMin = new Vector2(0f, 1f);
            hpRect.anchorMax = new Vector2(0f, 1f);
            hpRect.pivot = new Vector2(0f, 1f);
            hpRect.anchoredPosition = new Vector2(160f, -5f);
            hpRect.sizeDelta = new Vector2(300f, 20f);

            PlayerHpHUD hpHud = hpHudGo.AddComponent<PlayerHpHUD>();

            GameObject bgGO = new GameObject("BG", typeof(RectTransform), typeof(Image));
            bgGO.transform.SetParent(hpHudGo.transform, false);
            RectTransform bgRect = bgGO.GetComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.pivot = new Vector2(0f, 1f);
            bgRect.offsetMin = Vector2.zero;
            bgRect.offsetMax = Vector2.zero;
            Image bgImg = bgGO.GetComponent<Image>();
            bgImg.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);
            bgImg.raycastTarget = false;

            GameObject fillGO = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fillGO.transform.SetParent(hpHudGo.transform, false);
            RectTransform fillRect = fillGO.GetComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.pivot = new Vector2(0f, 1f);
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
            Image fillImg = fillGO.GetComponent<Image>();
            fillImg.color = new Color(1f, 0.2f, 0.2f, 1f);
            fillImg.type = Image.Type.Filled;
            fillImg.fillMethod = Image.FillMethod.Horizontal;
            fillImg.fillOrigin = 0;
            fillImg.fillAmount = 1f;
            fillImg.raycastTarget = false;

            SerializedObject so = new SerializedObject(hpHud);
            SerializedProperty hpFillProp = so.FindProperty("hpFillImage");
            if (hpFillProp != null)
            {
                hpFillProp.objectReferenceValue = fillImg;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetupHeroSwapCooldownHud(GameObject canvasGo)
        {
            if (canvasGo == null)
            {
                return;
            }

            Transform existing = canvasGo.transform.Find("HeroSwapCooldownHUD");
            if (existing != null)
            {
                GameObject.DestroyImmediate(existing.gameObject);
            }

            GameObject hudGo = new GameObject("HeroSwapCooldownHUD", typeof(RectTransform));
            hudGo.transform.SetParent(canvasGo.transform, false);
            RectTransform rect = hudGo.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(470f, -30f);
            rect.sizeDelta = new Vector2(140f, 28f);

            GameObject bgGo = new GameObject("BG", typeof(RectTransform), typeof(Image));
            bgGo.transform.SetParent(hudGo.transform, false);
            RectTransform bgRect = bgGo.GetComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.offsetMin = Vector2.zero;
            bgRect.offsetMax = Vector2.zero;
            Image bgImage = bgGo.GetComponent<Image>();
            bgImage.color = new Color(0.12f, 0.12f, 0.12f, 0.78f);
            bgImage.raycastTarget = false;

            GameObject textGo = new GameObject("CooldownText", typeof(RectTransform));
            textGo.transform.SetParent(hudGo.transform, false);
            RectTransform textRect = textGo.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            TextMeshProUGUI text = textGo.AddComponent<TextMeshProUGUI>();
            text.text = "00:00";
            text.alignment = TextAlignmentOptions.Center;
            text.fontSize = 20f;
            text.color = Color.white;
            text.raycastTarget = false;

            HeroSwapCooldownHUD hud = hudGo.AddComponent<HeroSwapCooldownHUD>();
            SerializedObject so = new SerializedObject(hud);
            SerializedProperty textProp = so.FindProperty("cooldownText");
            if (textProp != null)
            {
                textProp.objectReferenceValue = text;
            }
            SerializedProperty rootProp = so.FindProperty("root");
            if (rootProp != null)
            {
                rootProp.objectReferenceValue = hudGo;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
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

        private static void EnsureGamePhaseManagerWiring()
        {
            Type gamePhaseType = ResolveType("FantasyMerchant.Core.GamePhaseManager");
            Type bootstrapperType = ResolveType("FantasyMerchant.Core.GameBootstrapper");
            if (gamePhaseType == null || bootstrapperType == null)
            {
                return;
            }

            GameObject phaseManagerGo = GameObject.Find("GamePhaseManager");
            if (phaseManagerGo == null)
            {
                phaseManagerGo = new GameObject("GamePhaseManager");
            }

            Component gamePhaseManager = phaseManagerGo.GetComponent(gamePhaseType);
            if (gamePhaseManager == null)
            {
                gamePhaseManager = phaseManagerGo.AddComponent(gamePhaseType);
            }

            Component bootstrapper = null;
            GameObject[] all = UnityEngine.Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None);
            for (int i = 0; i < all.Length; i++)
            {
                if (all[i] == null)
                {
                    continue;
                }

                Component candidate = all[i].GetComponent(bootstrapperType);
                if (candidate != null)
                {
                    bootstrapper = candidate;
                    break;
                }
            }

            if (bootstrapper == null)
            {
                GameObject bootstrapperGo = new GameObject("GameBootstrapper");
                bootstrapper = bootstrapperGo.AddComponent(bootstrapperType);
            }

            SerializedObject so = new SerializedObject(bootstrapper);
            SerializedProperty phaseProp = so.FindProperty("gamePhaseManager");
            if (phaseProp != null)
            {
                phaseProp.objectReferenceValue = gamePhaseManager;
            }

            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void EnsureDelinquencyDailyCycleWiring()
        {
            Type delinquencyType = ResolveType("FantasyMerchant.Core.DelinquencySystem");
            Type dailyCycleType = ResolveType("FantasyMerchant.Environment.DailyCycleSystem");
            if (delinquencyType == null || dailyCycleType == null)
            {
                return;
            }

            Component delinquency = null;
            Component dailyCycle = null;
            GameObject[] all = UnityEngine.Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None);
            for (int i = 0; i < all.Length; i++)
            {
                GameObject go = all[i];
                if (go == null)
                {
                    continue;
                }

                if (delinquency == null)
                {
                    delinquency = go.GetComponent(delinquencyType);
                }

                if (dailyCycle == null)
                {
                    dailyCycle = go.GetComponent(dailyCycleType);
                }

                if (delinquency != null && dailyCycle != null)
                {
                    break;
                }
            }

            if (delinquency == null || dailyCycle == null)
            {
                return;
            }

            SerializedObject so = new SerializedObject(delinquency);
            SerializedProperty dailyCycleProp = so.FindProperty("dailyCycleSystem");
            if (dailyCycleProp != null)
            {
                dailyCycleProp.objectReferenceValue = dailyCycle;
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

            // Bind the HP bar to the enemy transform so it renders above the target.
            // HPBarUI uses: worldCanvas.position = followTarget.position + worldOffset
            SerializedObject hpBarSo = new SerializedObject(hpBar);
            SerializedProperty followTargetProp = hpBarSo.FindProperty("followTarget");
            if (followTargetProp != null)
            {
                followTargetProp.objectReferenceValue = enemy.transform;
            }

            SerializedProperty worldOffsetProp = hpBarSo.FindProperty("worldOffset");
            if (worldOffsetProp != null)
            {
                worldOffsetProp.vector3Value = new Vector3(0f, 1.25f, 0f);
            }

            Canvas canvasOnHpBarRoot = hpBar.GetComponent<Canvas>();
            SerializedProperty worldCanvasProp = hpBarSo.FindProperty("worldCanvas");
            if (worldCanvasProp != null && canvasOnHpBarRoot != null)
            {
                worldCanvasProp.objectReferenceValue = canvasOnHpBarRoot;
            }

            hpBarSo.ApplyModifiedPropertiesWithoutUndo();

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

        private static void EnsureBossRaidTestHarness(GameObject canvasGo)
        {
            EnsureFolder("Assets/Resources");
            EnsureFolder("Assets/Resources/Prefabs");

            const string raidPrefabPath = "Assets/Resources/Prefabs/RaidBoss.prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(raidPrefabPath) == null)
            {
                GameObject raidRoot = new GameObject("RaidBoss");
                raidRoot.transform.localScale = new Vector3(2f, 2f, 1f);
                SpriteRenderer sr = raidRoot.AddComponent<SpriteRenderer>();
                sr.sprite = CreateSquareSprite("RaidBossEditorSprite", new Color(0.35f, 0.05f, 0.05f, 1f));
                sr.sortingOrder = 12;
                BoxCollider2D col = raidRoot.AddComponent<BoxCollider2D>();
                col.size = Vector2.one;
                raidRoot.AddComponent<RaidBossEnemy>();
                PrefabUtility.SaveAsPrefabAsset(raidRoot, raidPrefabPath);
                GameObject.DestroyImmediate(raidRoot);
                AssetDatabase.SaveAssets();
            }

            GameObject raidPrefabAsset = AssetDatabase.LoadAssetAtPath<GameObject>(raidPrefabPath);
            RaidBossEnemy raidBossEnemyPrefab = raidPrefabAsset != null ? raidPrefabAsset.GetComponent<RaidBossEnemy>() : null;

            GameObject cityZoneGo = GameObject.Find("CityZone");
            if (cityZoneGo != null)
            {
                Transform markerTransform = cityZoneGo.transform.Find("MARKET_HALL");
                GameObject marker = markerTransform != null
                    ? markerTransform.gameObject
                    : new GameObject("MARKET_HALL");
                marker.transform.SetParent(cityZoneGo.transform, false);
                marker.transform.localPosition = Vector3.zero;
                CityBuilding cb = marker.GetComponent<CityBuilding>();
                if (cb == null)
                {
                    cb = marker.AddComponent<CityBuilding>();
                }

                SerializedObject cso = new SerializedObject(cb);
                SerializedProperty bid = cso.FindProperty("buildingId");
                if (bid != null)
                {
                    bid.stringValue = "MARKET_HALL";
                }

                cso.ApplyModifiedProperties();
            }

            GameObject bootstrapGo = GameObject.Find("GameBootstrapper");
            if (bootstrapGo == null)
            {
                return;
            }

            Transform legacySpawn = bootstrapGo.transform.Find("RaidSpawnPoint");
            if (legacySpawn != null)
            {
                GameObject.DestroyImmediate(legacySpawn.gameObject);
            }

            Transform harnessTf = bootstrapGo.transform.Find("BossRaidHarness");
            GameObject harnessGo = harnessTf != null
                ? harnessTf.gameObject
                : new GameObject("BossRaidHarness");
            harnessGo.transform.SetParent(bootstrapGo.transform, false);

            BossRaidManager raidMgr = harnessGo.GetComponent<BossRaidManager>() ?? harnessGo.AddComponent<BossRaidManager>();

            CityDefenseSystem harnessDefense = harnessGo.GetComponent<CityDefenseSystem>();
            if (harnessDefense != null)
            {
                GameObject.DestroyImmediate(harnessDefense);
            }

            GameObject defenseGo = GameObject.Find("CityDefenseSystem") ?? new GameObject("CityDefenseSystem");
            CityDefenseSystem defense = defenseGo.GetComponent<CityDefenseSystem>() ?? defenseGo.AddComponent<CityDefenseSystem>();

            CityBuildingSystem cityBuildingSystem = UnityEngine.Object.FindFirstObjectByType<CityBuildingSystem>();
            SerializedObject defenseSo = new SerializedObject(defense);
            SerializedProperty cbsProp = defenseSo.FindProperty("cityBuildingSystem");
            if (cbsProp != null)
            {
                cbsProp.objectReferenceValue = cityBuildingSystem;
            }

            defenseSo.ApplyModifiedPropertiesWithoutUndo();

            GameObject spawnPointGo = GameObject.Find("RaidSpawnPoint") ?? new GameObject("RaidSpawnPoint");
            spawnPointGo.transform.position = new Vector3(-15f, 0f, 0f);

            GameObject canvasRoot = canvasGo != null ? canvasGo : GameObject.Find("Canvas");
            if (canvasRoot == null)
            {
                Canvas foundCanvas = UnityEngine.Object.FindFirstObjectByType<Canvas>();
                canvasRoot = foundCanvas != null ? foundCanvas.gameObject : null;
            }

            if (canvasRoot == null)
            {
                canvasRoot = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
                Canvas canvas = canvasRoot.GetComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;

                CanvasScaler scaler = canvasRoot.GetComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920f, 1080f);
                scaler.matchWidthOrHeight = 0.5f;
            }

            RaidAlertUI alertUI = null;
            if (canvasRoot != null)
            {
                alertUI = canvasRoot.GetComponentInChildren<RaidAlertUI>(true);
                if (alertUI == null)
                {
                    GameObject alertGo = new GameObject("RaidAlertUI", typeof(RectTransform), typeof(RaidAlertUI));
                    alertGo.transform.SetParent(canvasRoot.transform, false);
                    RectTransform alertRect = alertGo.GetComponent<RectTransform>();
                    alertRect.anchorMin = Vector2.zero;
                    alertRect.anchorMax = Vector2.one;
                    alertRect.offsetMin = Vector2.zero;
                    alertRect.offsetMax = Vector2.zero;
                    alertUI = alertGo.GetComponent<RaidAlertUI>();
                }

                SerializedObject alertSo = new SerializedObject(alertUI);
                SerializedProperty showAll = alertSo.FindProperty("showRegardlessOfPhase");
                if (showAll != null)
                {
                    showAll.boolValue = true;
                }

                alertSo.ApplyModifiedPropertiesWithoutUndo();
            }

            SerializedObject raidSo = new SerializedObject(raidMgr);
            raidSo.Update();

            SerializedProperty pDef = raidSo.FindProperty("defenseSystem");
            if (pDef != null)
            {
                pDef.objectReferenceValue = defense;
            }

            SerializedProperty pSpawn = raidSo.FindProperty("citySpawnPoint");
            if (pSpawn != null)
            {
                pSpawn.objectReferenceValue = spawnPointGo.transform;
            }

            SerializedProperty pAlert = raidSo.FindProperty("alertUI");
            if (pAlert != null)
            {
                pAlert.objectReferenceValue = alertUI;
            }

            SerializedProperty p3 = raidSo.FindProperty("phase3Only");
            if (p3 != null)
            {
                p3.boolValue = false;
            }

            SerializedProperty soft = raidSo.FindProperty("softIntroRaidMode");
            if (soft != null)
            {
                soft.boolValue = false;
            }

            SerializedProperty waves = raidSo.FindProperty("raidWaves");
            if (waves != null && waves.isArray && raidBossEnemyPrefab != null)
            {
                if (waves.arraySize < 1)
                {
                    waves.arraySize = 1;
                }

                SerializedProperty el0 = waves.GetArrayElementAtIndex(0);
                SerializedProperty bpf = el0.FindPropertyRelative("bossPrefab");
                if (bpf != null)
                {
                    bpf.objectReferenceValue = raidBossEnemyPrefab;
                }

                SerializedProperty bid0 = el0.FindPropertyRelative("bossId");
                if (bid0 != null)
                {
                    bid0.stringValue = "wave_001";
                }

                SerializedProperty hour0 = el0.FindPropertyRelative("raidHour");
                if (hour0 != null)
                {
                    hour0.intValue = 10; // V9 R8 §8.1 (was 22)
                }

                SerializedProperty warn0 = el0.FindPropertyRelative("warningSeconds");
                if (warn0 != null)
                {
                    warn0.floatValue = 10f;
                }

                SerializedProperty gold0 = el0.FindPropertyRelative("goldReward");
                if (gold0 != null)
                {
                    gold0.intValue = 20; // V9 R8 §8.3 RaidClear bonus (was 100)
                }
            }

            raidSo.ApplyModifiedPropertiesWithoutUndo();

            EditorUtility.SetDirty(raidMgr);
            EditorUtility.SetDirty(defense);
            if (alertUI != null)
            {
                EditorUtility.SetDirty(alertUI);
            }

            GameBootstrapper bootstrap = bootstrapGo.GetComponent<GameBootstrapper>();
            if (bootstrap != null)
            {
                SerializedObject bso = new SerializedObject(bootstrap);
                SerializedProperty br = bso.FindProperty("bossRaid");
                if (br != null)
                {
                    br.objectReferenceValue = raidMgr;
                }

                bso.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(bootstrap);
            }

            Scene activeScene = SceneManager.GetActiveScene();
            if (activeScene.IsValid())
            {
                EditorSceneManager.MarkSceneDirty(activeScene);
            }
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            string parent = System.IO.Path.GetDirectoryName(path)?.Replace("\\", "/");
            string leaf = System.IO.Path.GetFileName(path);
            if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
            {
                EnsureFolder(parent);
            }

            if (!string.IsNullOrEmpty(parent) && !string.IsNullOrEmpty(leaf))
            {
                AssetDatabase.CreateFolder(parent, leaf);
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
