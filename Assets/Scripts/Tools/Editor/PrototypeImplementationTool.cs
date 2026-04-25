using FantasyMerchant.City;
using FantasyMerchant.Combat.BossHeart;
using FantasyMerchant.Combat.BossRaid;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using FantasyMerchant.Hero;
using FantasyMerchant.Map;
using FantasyMerchant.UI;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

namespace FantasyMerchant.Tools.Editor
{
    public static class PrototypeImplementationTool
    {
        [MenuItem("Tools/FantasyMerchant/Setup/Setup All (Recommended)")]
        public static void SetupAllRecommended()
        {
            CreateRequiredFolders();
            CreateBootstrapScene();
            CreateGameSceneSkeleton();
            ApplyBuildSettings();
            ValidateProjectReadiness();
            Debug.Log("[Setup] Setup All completed.");
        }

        [MenuItem("Tools/FantasyMerchant/Setup/Create Required Folders")]
        public static void CreateRequiredFolders()
        {
            string[] folders =
            {
                "Assets/Resources/Data",
                "Assets/Scenes",
                "Assets/Prefabs/Player",
                "Assets/Prefabs/Enemies",
                "Assets/Prefabs/Buildings",
                "Assets/Scripts/Core",
                "Assets/Scripts/Player",
                "Assets/Scripts/Map",
                "Assets/Scripts/Farm",
                "Assets/Scripts/Hero",
                "Assets/Scripts/Combat/BossHeart",
                "Assets/Scripts/Combat/Dungeon",
                "Assets/Scripts/Combat/BossRaid",
                "Assets/Scripts/City",
                "Assets/Scripts/Economy",
                "Assets/Scripts/UI",
                "Assets/Scripts/Environment",
                "Assets/Scripts/Tools",
                "Assets/Tests/Editor"
            };

            foreach (string folder in folders)
            {
                if (!AssetDatabase.IsValidFolder(folder))
                {
                    EnsureFolder(folder);
                }
            }

            AssetDatabase.Refresh();
            Debug.Log("[Setup] Required folders created.");
        }

        [MenuItem("Tools/FantasyMerchant/Setup/Create Bootstrap Scene")]
        public static void CreateBootstrapScene()
        {
            CreateRequiredFolders();
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            BuildMainSceneObjects();
            EditorSceneManager.SaveScene(scene, "Assets/Scenes/Main.unity");
            Debug.Log("[Setup] Main scene (bootstrap) created.");
        }

        [MenuItem("Tools/FantasyMerchant/Setup/Create Game Scene Skeleton")]
        public static void CreateGameSceneSkeleton()
        {
            CreateRequiredFolders();
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            new GameObject("DungeonRoot");
            EditorSceneManager.SaveScene(scene, "Assets/Scenes/Dungeon.unity");
            Debug.Log("[Setup] Dungeon scene skeleton created.");
        }

        [MenuItem("Tools/FantasyMerchant/Setup/Rebuild Main Scene Objects")]
        public static void RebuildMainSceneObjects()
        {
            CreateRequiredFolders();
            SceneAsset main = AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Scenes/Main.unity");
            if (main == null)
            {
                CreateBootstrapScene();
                return;
            }

            EditorSceneManager.OpenScene("Assets/Scenes/Main.unity", OpenSceneMode.Single);
            BuildMainSceneObjects();
            EditorSceneManager.SaveOpenScenes();
            Debug.Log("[Setup] Main scene objects rebuilt and bound.");
        }

        [MenuItem("Tools/FantasyMerchant/Setup/Apply Build Settings")]
        public static void ApplyBuildSettings()
        {
            SceneAsset main = AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Scenes/Main.unity");
            SceneAsset dungeon = AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Scenes/Dungeon.unity");
            if (main == null || dungeon == null)
            {
                Debug.LogWarning("[Setup] Scenes missing. Create scenes first.");
                return;
            }

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene("Assets/Scenes/Main.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/Dungeon.unity", true)
            };
        }

        [MenuItem("Tools/FantasyMerchant/Setup/Validate Project Readiness")]
        public static void ValidateProjectReadiness()
        {
            bool ok = true;
            ok &= CheckFolder("Assets/Scripts/Core");
            ok &= CheckFolder("Assets/Scripts/Player");
            ok &= CheckFolder("Assets/Scripts/Map");
            ok &= CheckFolder("Assets/Scripts/Farm");
            ok &= CheckFolder("Assets/Scripts/Combat/BossHeart");
            ok &= CheckFolder("Assets/Scripts/Combat/Dungeon");
            ok &= CheckFolder("Assets/Scripts/Combat/BossRaid");
            ok &= CheckFolder("Assets/Tests/Editor");
            ok &= CheckFile("Assets/Scenes/Main.unity");
            ok &= CheckFile("Assets/Scenes/Dungeon.unity");
            Debug.Log(ok ? "[Validate] PASS" : "[Validate] Missing required structure.");
        }

        private static bool CheckFolder(string path)
        {
            return AssetDatabase.IsValidFolder(path);
        }

        private static bool CheckFile(string path)
        {
            return AssetDatabase.LoadMainAssetAtPath(path) != null;
        }

        private static void EnsureFolder(string folder)
        {
            string[] parts = folder.Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, parts[i]);
                }

                current = next;
            }
        }

        private static void BuildMainSceneObjects()
        {
            GameObject root = EnsureRoot("Systems");
            GameBootstrapper bootstrapper = EnsureChildComponent<GameBootstrapper>(root, "GameBootstrapper");

            CsvDataLibrary csv = EnsureChildComponent<CsvDataLibrary>(root, "CsvDataLibrary");
            LedgerSystem ledger = EnsureChildComponent<LedgerSystem>(root, "LedgerSystem");
            InventorySystem inventory = EnsureChildComponent<InventorySystem>(root, "InventorySystem");
            TimeSystem time = EnsureChildComponent<TimeSystem>(root, "TimeSystem");
            DailyCycleSystem daily = EnsureChildComponent<DailyCycleSystem>(root, "DailyCycleSystem");
            SeasonSystem season = EnsureChildComponent<SeasonSystem>(root, "SeasonSystem");
            WeatherSystem weather = EnsureChildComponent<WeatherSystem>(root, "WeatherSystem");
            MapZoneManager zones = EnsureChildComponent<MapZoneManager>(root, "MapZoneManager");
            TilemapLoader tilemap = EnsureChildComponent<TilemapLoader>(root, "TilemapLoader");
            FarmSystem farm = EnsureChildComponent<FarmSystem>(root, "FarmSystem");
            FatigueSystem fatigue = EnsureChildComponent<FatigueSystem>(root, "FatigueSystem");
            HeroRosterSystem heroRoster = EnsureChildComponent<HeroRosterSystem>(root, "HeroRosterSystem");
            HeroSpecializationBalanceTable heroSpecBalance = EnsureChildComponent<HeroSpecializationBalanceTable>(root, "HeroSpecializationBalanceTable");
            HeroGradeExchangeSystem heroGradeExchange = EnsureChildComponent<HeroGradeExchangeSystem>(root, "HeroGradeExchangeSystem");
            BossHeartManager bossHeart = EnsureChildComponent<BossHeartManager>(root, "BossHeartManager");
            BossRaidManager bossRaid = EnsureChildComponent<BossRaidManager>(root, "BossRaidManager");
            DungeonSystem dungeon = EnsureChildComponent<DungeonSystem>(root, "DungeonSystem");
            CityBuildingSystem city = EnsureChildComponent<CityBuildingSystem>(root, "CityBuildingSystem");
            PassiveIncomeSystem passiveIncome = EnsureChildComponent<PassiveIncomeSystem>(root, "PassiveIncomeSystem");
            MarketSystem market = EnsureChildComponent<MarketSystem>(root, "MarketSystem");
            PriceVolatilitySystem priceVol = EnsureChildComponent<PriceVolatilitySystem>(root, "PriceVolatilitySystem");
            ItemSinkSystem sink = EnsureChildComponent<ItemSinkSystem>(root, "ItemSinkSystem");
            SaveSystem save = EnsureChildComponent<SaveSystem>(root, "SaveSystem");
            UIManager uiManager = EnsureChildComponent<UIManager>(root, "UIManager");
            RaidAlertUI raidAlert = EnsureChildComponent<RaidAlertUI>(root, "RaidAlertUI");
            CityDefenseSystem cityDefense = EnsureChildComponent<CityDefenseSystem>(root, "CityDefenseSystem");

            AssignBootstrapReferences(
                bootstrapper, csv, ledger, inventory, time, daily, season, weather, zones, tilemap, farm, fatigue,
                heroRoster, heroSpecBalance, heroGradeExchange, bossHeart, bossRaid, dungeon, city, passiveIncome, market, priceVol, sink, save);

            AssignBossRaidReferences(bossRaid, time, cityDefense, raidAlert);
            AssignMarketReferences(market, priceVol);
            AssignBossHeartReferences(bossHeart);
            EnsureHeroManagementButtons(heroRoster, heroGradeExchange);
            EnsureMainCamera();
        }

        private static void AssignBootstrapReferences(
            GameBootstrapper bootstrapper,
            CsvDataLibrary csv,
            LedgerSystem ledger,
            InventorySystem inventory,
            TimeSystem time,
            DailyCycleSystem daily,
            SeasonSystem season,
            WeatherSystem weather,
            MapZoneManager zones,
            TilemapLoader tilemap,
            FarmSystem farm,
            FatigueSystem fatigue,
            HeroRosterSystem heroRoster,
            HeroSpecializationBalanceTable heroSpecBalance,
            HeroGradeExchangeSystem heroGradeExchange,
            BossHeartManager bossHeart,
            BossRaidManager bossRaid,
            DungeonSystem dungeon,
            CityBuildingSystem city,
            PassiveIncomeSystem passiveIncome,
            MarketSystem market,
            PriceVolatilitySystem priceVol,
            ItemSinkSystem sink,
            SaveSystem save)
        {
            SerializedObject so = new SerializedObject(bootstrapper);
            so.FindProperty("csvLib").objectReferenceValue = csv;
            so.FindProperty("ledger").objectReferenceValue = ledger;
            so.FindProperty("inventory").objectReferenceValue = inventory;
            so.FindProperty("time").objectReferenceValue = time;
            so.FindProperty("dailyCycle").objectReferenceValue = daily;
            so.FindProperty("seasonSystem").objectReferenceValue = season;
            so.FindProperty("weatherSystem").objectReferenceValue = weather;
            so.FindProperty("zoneManager").objectReferenceValue = zones;
            so.FindProperty("tilemapLoader").objectReferenceValue = tilemap;
            so.FindProperty("farmSystem").objectReferenceValue = farm;
            so.FindProperty("fatigue").objectReferenceValue = fatigue;
            so.FindProperty("heroRoster").objectReferenceValue = heroRoster;
            so.FindProperty("heroSpecializationBalance").objectReferenceValue = heroSpecBalance;
            so.FindProperty("heroGradeExchange").objectReferenceValue = heroGradeExchange;
            so.FindProperty("bossHeart").objectReferenceValue = bossHeart;
            so.FindProperty("bossRaid").objectReferenceValue = bossRaid;
            so.FindProperty("dungeonSystem").objectReferenceValue = dungeon;
            so.FindProperty("city").objectReferenceValue = city;
            so.FindProperty("passiveIncome").objectReferenceValue = passiveIncome;
            so.FindProperty("market").objectReferenceValue = market;
            so.FindProperty("priceVolatility").objectReferenceValue = priceVol;
            so.FindProperty("itemSink").objectReferenceValue = sink;
            so.FindProperty("saveSystem").objectReferenceValue = save;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void AssignBossRaidReferences(
            BossRaidManager bossRaid,
            TimeSystem time,
            CityDefenseSystem cityDefense,
            RaidAlertUI raidAlert)
        {
            SerializedObject so = new SerializedObject(bossRaid);
            so.FindProperty("timeSystem").objectReferenceValue = time;
            so.FindProperty("defenseSystem").objectReferenceValue = cityDefense;
            so.FindProperty("alertUI").objectReferenceValue = raidAlert;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void AssignMarketReferences(MarketSystem market, PriceVolatilitySystem priceVolatility)
        {
            SerializedObject so = new SerializedObject(market);
            so.FindProperty("priceVolatility").objectReferenceValue = priceVolatility;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void AssignBossHeartReferences(BossHeartManager manager)
        {
            BossHeartTableLoader loader = EnsureChildComponent<BossHeartTableLoader>(manager.transform.parent.gameObject, "BossHeartTableLoader");
            BossHeartDropCalculator calc = EnsureChildComponent<BossHeartDropCalculator>(manager.transform.parent.gameObject, "BossHeartDropCalculator");
            SerializedObject so = new SerializedObject(manager);
            so.FindProperty("tableLoader").objectReferenceValue = loader;
            so.FindProperty("dropCalculator").objectReferenceValue = calc;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void EnsureHeroManagementButtons(HeroRosterSystem heroRoster, HeroGradeExchangeSystem heroGradeExchange)
        {
            GameObject canvasGo = EnsureSceneObject("UI Root");
            Canvas canvas = canvasGo.GetComponent<Canvas>();
            if (canvas == null)
            {
                canvas = canvasGo.AddComponent<Canvas>();
            }

            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            if (canvasGo.GetComponent<CanvasScaler>() == null)
            {
                canvasGo.AddComponent<CanvasScaler>();
            }

            if (canvasGo.GetComponent<GraphicRaycaster>() == null)
            {
                canvasGo.AddComponent<GraphicRaycaster>();
            }

            EnsureEventSystem();

            GameObject panelGo = EnsureUiChild(canvasGo, "HeroManagementPanel");
            RectTransform panelRt = EnsureRectTransform(panelGo);
            panelRt.anchorMin = new Vector2(1f, 1f);
            panelRt.anchorMax = new Vector2(1f, 1f);
            panelRt.pivot = new Vector2(1f, 1f);
            panelRt.anchoredPosition = new Vector2(-20f, -20f);
            panelRt.sizeDelta = new Vector2(260f, 200f);
            EnsureImage(panelGo, new Color(0.08f, 0.08f, 0.08f, 0.6f));

            HeroManagementPanel panel = panelGo.GetComponent<HeroManagementPanel>();
            if (panel == null)
            {
                panel = panelGo.AddComponent<HeroManagementPanel>();
            }

            GameObject statusGo = EnsureUiChild(panelGo, "StatusText");
            TextMeshProUGUI statusText = EnsureTmpText(statusGo, "Hero panel ready");
            RectTransform statusRt = EnsureRectTransform(statusGo);
            statusRt.anchorMin = new Vector2(0f, 1f);
            statusRt.anchorMax = new Vector2(1f, 1f);
            statusRt.pivot = new Vector2(0.5f, 1f);
            statusRt.anchoredPosition = new Vector2(0f, -12f);
            statusRt.sizeDelta = new Vector2(-20f, 50f);

            GameObject cooldownGo = EnsureUiChild(panelGo, "SwapCooldownText");
            TextMeshProUGUI cooldownText = EnsureTmpText(cooldownGo, "Swap cooldown: Ready");
            RectTransform cooldownRt = EnsureRectTransform(cooldownGo);
            cooldownRt.anchorMin = new Vector2(0f, 1f);
            cooldownRt.anchorMax = new Vector2(1f, 1f);
            cooldownRt.pivot = new Vector2(0.5f, 1f);
            cooldownRt.anchoredPosition = new Vector2(0f, -52f);
            cooldownRt.sizeDelta = new Vector2(-20f, 30f);

            Button berserkerButton = EnsureActionButton(panelGo, "BerserkerButton", "Use Heart: Berserker", new Vector2(0f, -90f));
            Button guardianButton = EnsureActionButton(panelGo, "GuardianButton", "Use Heart: Guardian", new Vector2(0f, -126f));
            Button traderButton = EnsureActionButton(panelGo, "TraderButton", "Use Heart: Trader", new Vector2(0f, -162f));

            SerializedObject panelSo = new SerializedObject(panel);
            panelSo.FindProperty("roster").objectReferenceValue = heroRoster;
            panelSo.FindProperty("exchange").objectReferenceValue = heroGradeExchange;
            panelSo.FindProperty("statusText").objectReferenceValue = statusText;
            panelSo.FindProperty("swapCooldownText").objectReferenceValue = cooldownText;
            panelSo.ApplyModifiedPropertiesWithoutUndo();

            ClearPersistentListeners(berserkerButton.onClick);
            ClearPersistentListeners(guardianButton.onClick);
            ClearPersistentListeners(traderButton.onClick);
            UnityEventTools.AddPersistentListener(berserkerButton.onClick, panel.ApplyBerserkerPathDefault);
            UnityEventTools.AddPersistentListener(guardianButton.onClick, panel.ApplyGuardianPathDefault);
            UnityEventTools.AddPersistentListener(traderButton.onClick, panel.ApplyTraderPathDefault);
        }

        private static GameObject EnsureRoot(string name)
        {
            GameObject existing = GameObject.Find(name);
            return existing != null ? existing : new GameObject(name);
        }

        private static GameObject EnsureSceneObject(string name)
        {
            GameObject existing = GameObject.Find(name);
            return existing != null ? existing : new GameObject(name);
        }

        private static T EnsureChildComponent<T>(GameObject root, string childName) where T : Component
        {
            Transform child = root.transform.Find(childName);
            GameObject go = child != null ? child.gameObject : new GameObject(childName);
            go.transform.SetParent(root.transform, false);
            T component = go.GetComponent<T>();
            if (component == null)
            {
                component = go.AddComponent<T>();
            }

            return component;
        }

        private static GameObject EnsureUiChild(GameObject parent, string childName)
        {
            Transform child = parent.transform.Find(childName);
            GameObject go = child != null ? child.gameObject : new GameObject(childName);
            go.transform.SetParent(parent.transform, false);
            EnsureRectTransform(go);
            return go;
        }

        private static RectTransform EnsureRectTransform(GameObject gameObject)
        {
            RectTransform rect = gameObject.GetComponent<RectTransform>();
            if (rect == null)
            {
                rect = gameObject.AddComponent<RectTransform>();
            }

            return rect;
        }

        private static void EnsureImage(GameObject gameObject, Color color)
        {
            Image image = gameObject.GetComponent<Image>();
            if (image == null)
            {
                image = gameObject.AddComponent<Image>();
            }

            image.color = color;
        }

        private static TextMeshProUGUI EnsureTmpText(GameObject gameObject, string text)
        {
            TextMeshProUGUI tmp = gameObject.GetComponent<TextMeshProUGUI>();
            if (tmp == null)
            {
                tmp = gameObject.AddComponent<TextMeshProUGUI>();
            }

            tmp.text = text;
            tmp.fontSize = 20;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;
            return tmp;
        }

        private static Button EnsureActionButton(GameObject parent, string name, string label, Vector2 anchoredPos)
        {
            GameObject buttonGo = EnsureUiChild(parent, name);
            RectTransform buttonRt = EnsureRectTransform(buttonGo);
            buttonRt.anchorMin = new Vector2(0.5f, 1f);
            buttonRt.anchorMax = new Vector2(0.5f, 1f);
            buttonRt.pivot = new Vector2(0.5f, 1f);
            buttonRt.anchoredPosition = anchoredPos;
            buttonRt.sizeDelta = new Vector2(220f, 30f);
            EnsureImage(buttonGo, new Color(0.2f, 0.2f, 0.2f, 0.95f));

            Button button = buttonGo.GetComponent<Button>();
            if (button == null)
            {
                button = buttonGo.AddComponent<Button>();
            }

            GameObject labelGo = EnsureUiChild(buttonGo, "Label");
            RectTransform labelRt = EnsureRectTransform(labelGo);
            labelRt.anchorMin = Vector2.zero;
            labelRt.anchorMax = Vector2.one;
            labelRt.offsetMin = Vector2.zero;
            labelRt.offsetMax = Vector2.zero;
            TextMeshProUGUI labelText = EnsureTmpText(labelGo, label);
            labelText.fontSize = 18;
            return button;
        }

        private static void EnsureEventSystem()
        {
            EventSystem eventSystem = Object.FindAnyObjectByType<EventSystem>();
            if (eventSystem != null)
            {
                return;
            }

            GameObject eventSystemGo = new GameObject("EventSystem");
            eventSystemGo.AddComponent<EventSystem>();
            eventSystemGo.AddComponent<StandaloneInputModule>();
        }

        private static void ClearPersistentListeners(UnityEngine.Events.UnityEvent unityEvent)
        {
            for (int i = unityEvent.GetPersistentEventCount() - 1; i >= 0; i--)
            {
                UnityEventTools.RemovePersistentListener(unityEvent, i);
            }
        }

        private static void EnsureMainCamera()
        {
            Camera main = Camera.main;
            if (main != null)
            {
                return;
            }

            GameObject cameraGo = new GameObject("Main Camera");
            cameraGo.tag = "MainCamera";
            cameraGo.AddComponent<Camera>();
        }
    }
}
