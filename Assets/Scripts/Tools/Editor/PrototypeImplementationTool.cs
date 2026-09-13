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
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using System;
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
            GameObject dungeonRoot = new GameObject("DungeonRoot");
            GameObject ground = new GameObject("DungeonGround");
            ground.transform.SetParent(dungeonRoot.transform, false);
            SpriteRenderer groundRenderer = ground.AddComponent<SpriteRenderer>();
            groundRenderer.color = new Color(0.16f, 0.16f, 0.2f, 1f);
            ground.transform.localScale = new Vector3(12f, 8f, 1f);

            PlayerStats playerStats = EnsurePlayerRig();
            EnsureCameraFollow(playerStats);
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
            CityFinanceSystem cityFinance = EnsureChildComponent<CityFinanceSystem>(root, "CityFinanceSystem");
            DelinquencySystem delinquency = EnsureChildComponent<DelinquencySystem>(root, "DelinquencySystem");
            LoanSharkApeNpc apeNpc = EnsureChildComponent<LoanSharkApeNpc>(root, "LoanSharkApeNpc");
            PassiveIncomeSystem passiveIncome = EnsureChildComponent<PassiveIncomeSystem>(root, "PassiveIncomeSystem");
            MarketSystem market = EnsureChildComponent<MarketSystem>(root, "MarketSystem");
            PriceVolatilitySystem priceVol = EnsureChildComponent<PriceVolatilitySystem>(root, "PriceVolatilitySystem");
            ItemSinkSystem sink = EnsureChildComponent<ItemSinkSystem>(root, "ItemSinkSystem");
            SaveSystem save = EnsureChildComponent<SaveSystem>(root, "SaveSystem");
            GamePhaseManager gamePhaseMgr = EnsureChildComponent<GamePhaseManager>(root, "GamePhaseManager");
            UIManager uiManager = EnsureChildComponent<UIManager>(root, "UIManager");
            RaidAlertUI raidAlert = EnsureChildComponent<RaidAlertUI>(root, "RaidAlertUI");
            CityDefenseSystem cityDefense = EnsureChildComponent<CityDefenseSystem>(root, "CityDefenseSystem");

            AssignBootstrapReferences(
                bootstrapper, csv, ledger, inventory, time, daily, season, weather, zones, tilemap, farm, fatigue,
                heroRoster, heroSpecBalance, heroGradeExchange, bossHeart, bossRaid, dungeon, city, cityFinance, delinquency, passiveIncome, market, priceVol, sink, save);

            AssignBossRaidReferences(bossRaid, time, cityDefense, raidAlert);
            AssignMarketReferences(market, priceVol);
            AssignBossHeartReferences(bossHeart);
            EnsureBasicWorldLayout(zones);
            PlayerStats playerStats = EnsurePlayerRig();
            AssignSaveSystemReferences(save, ledger, heroRoster, playerStats);
            EnsureCameraFollow(playerStats);
            PositionLoanNpc(apeNpc);
            EnsureUiManagerStatusText(uiManager);
            WireUiManagerPanels(uiManager);
            EnsureHeroManagementButtons(heroRoster, heroGradeExchange);
            EnsureBuildingInfoPanel(city);
            EnsureHouseAndSleepSystem(daily, fatigue, save, playerStats);
            EnsureMainCamera();
            WireGameBootstrapperExtendedReferences(bootstrapper, uiManager, gamePhaseMgr, apeNpc, playerStats);
        }

        private static void WireGameBootstrapperExtendedReferences(
            GameBootstrapper bootstrapper,
            UIManager uiManager,
            GamePhaseManager gamePhaseManager,
            LoanSharkApeNpc loanShark,
            PlayerStats playerStats)
        {
            if (bootstrapper == null)
            {
                return;
            }

            GameObject heroGo = GameObject.Find("HeroManagementPanel");
            HeroManagementPanel heroPanel = heroGo != null ? heroGo.GetComponent<HeroManagementPanel>() : null;

            SerializedObject so = new SerializedObject(bootstrapper);
            SetBootstrapRef(so, "uiManager", uiManager);
            SetBootstrapRef(so, "gamePhaseManager", gamePhaseManager);
            SetBootstrapRef(so, "loanSharkApeNpc", loanShark);
            SetBootstrapRef(so, "playerStats", playerStats);
            SetBootstrapRef(so, "heroManagementPanel", heroPanel);
            so.ApplyModifiedPropertiesWithoutUndo();

            if (uiManager != null)
            {
                MarketSystem market = UnityEngine.Object.FindFirstObjectByType<MarketSystem>();
                if (market != null)
                {
                    uiManager.BindMarketSystem(market);
                }
            }
        }

        private static void SetBootstrapRef(SerializedObject so, string fieldName, UnityEngine.Object value)
        {
            SerializedProperty prop = so.FindProperty(fieldName);
            if (prop != null)
            {
                prop.objectReferenceValue = value;
            }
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
            CityFinanceSystem cityFinance,
            DelinquencySystem delinquency,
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
            so.FindProperty("cityFinance").objectReferenceValue = cityFinance;
            so.FindProperty("delinquencySystem").objectReferenceValue = delinquency;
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

        private static void AssignSaveSystemReferences(
            SaveSystem saveSystem,
            LedgerSystem ledger,
            HeroRosterSystem heroRoster,
            PlayerStats playerStats)
        {
            if (saveSystem == null)
            {
                return;
            }

            SerializedObject so = new SerializedObject(saveSystem);
            so.FindProperty("ledger").objectReferenceValue = ledger;
            so.FindProperty("heroRoster").objectReferenceValue = heroRoster;
            so.FindProperty("playerStats").objectReferenceValue = playerStats;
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
            panelRt.sizeDelta = new Vector2(260f, 260f);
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

            TMP_InputField heroIdInput = EnsureInputField(
                panelGo,
                "HeroIdInput",
                "Hero ID (e.g. HERO_A)",
                "HERO_FALLBACK",
                new Vector2(0f, -84f));

            TMP_InputField heartIdInput = EnsureInputField(
                panelGo,
                "HeartIdInput",
                "Heart ID (e.g. HEART_T1)",
                "HEART_T1",
                new Vector2(0f, -118f));

            Button berserkerButton = EnsureActionButton(panelGo, "BerserkerButton", "Use Heart: Berserker", new Vector2(0f, -154f));
            Button guardianButton = EnsureActionButton(panelGo, "GuardianButton", "Use Heart: Guardian", new Vector2(0f, -188f));
            Button traderButton = EnsureActionButton(panelGo, "TraderButton", "Use Heart: Trader", new Vector2(0f, -222f));

            SerializedObject panelSo = new SerializedObject(panel);
            panelSo.FindProperty("roster").objectReferenceValue = heroRoster;
            panelSo.FindProperty("exchange").objectReferenceValue = heroGradeExchange;
            panelSo.FindProperty("statusText").objectReferenceValue = statusText;
            panelSo.FindProperty("swapCooldownText").objectReferenceValue = cooldownText;
            panelSo.FindProperty("heroIdInput").objectReferenceValue = heroIdInput;
            panelSo.FindProperty("heartIdInput").objectReferenceValue = heartIdInput;
            panelSo.FindProperty("berserkerButton").objectReferenceValue = berserkerButton;
            panelSo.FindProperty("guardianButton").objectReferenceValue = guardianButton;
            panelSo.FindProperty("traderButton").objectReferenceValue = traderButton;
            panelSo.ApplyModifiedPropertiesWithoutUndo();

            ClearPersistentListeners(berserkerButton.onClick);
            ClearPersistentListeners(guardianButton.onClick);
            ClearPersistentListeners(traderButton.onClick);
            UnityEventTools.AddPersistentListener(berserkerButton.onClick, panel.ApplyBerserkerPathDefault);
            UnityEventTools.AddPersistentListener(guardianButton.onClick, panel.ApplyGuardianPathDefault);
            UnityEventTools.AddPersistentListener(traderButton.onClick, panel.ApplyTraderPathDefault);
        }

        private static void EnsureBuildingInfoPanel(CityBuildingSystem citySystem)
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

            GameObject panelGo = EnsureUiChild(canvasGo, "BuildingInfoPanel");
            RectTransform panelRt = EnsureRectTransform(panelGo);
            panelRt.anchorMin = new Vector2(0f, 1f);
            panelRt.anchorMax = new Vector2(0f, 1f);
            panelRt.pivot = new Vector2(0f, 1f);
            panelRt.anchoredPosition = new Vector2(20f, -20f);
            panelRt.sizeDelta = new Vector2(340f, 220f);
            EnsureImage(panelGo, new Color(0.08f, 0.08f, 0.08f, 0.6f));

            BuildingInfoPanel panel = panelGo.GetComponent<BuildingInfoPanel>();
            if (panel == null)
            {
                panel = panelGo.AddComponent<BuildingInfoPanel>();
            }

            TextMeshProUGUI buildingIdText = EnsurePanelLabel(panelGo, "BuildingIdText", "Building: -", new Vector2(0f, -14f), 26f);
            TextMeshProUGUI requiredHeartText = EnsurePanelLabel(panelGo, "RequiredHeartText", "Unlock heart: -", new Vector2(0f, -42f), 24f);
            TextMeshProUGUI upgradePreviewText = EnsurePanelLabel(panelGo, "UpgradePreviewText", "Next upgrade: N/A", new Vector2(0f, -74f), 30f);
            TextMeshProUGUI repairPreviewText = EnsurePanelLabel(panelGo, "RepairPreviewText", "Repair cost: N/A", new Vector2(0f, -108f), 30f);
            TextMeshProUGUI statusText = EnsurePanelLabel(panelGo, "StatusText", "Building panel ready", new Vector2(0f, -146f), 54f);
            statusText.enableWordWrapping = true;

            SerializedObject panelSo = new SerializedObject(panel);
            panelSo.FindProperty("buildingIdText").objectReferenceValue = buildingIdText;
            panelSo.FindProperty("requiredHeartText").objectReferenceValue = requiredHeartText;
            panelSo.FindProperty("upgradePreviewText").objectReferenceValue = upgradePreviewText;
            panelSo.FindProperty("repairPreviewText").objectReferenceValue = repairPreviewText;
            panelSo.FindProperty("statusText").objectReferenceValue = statusText;
            panelSo.FindProperty("citySystem").objectReferenceValue = citySystem;
            panelSo.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void EnsureUiManagerStatusText(UIManager uiManager)
        {
            if (uiManager == null)
            {
                return;
            }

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

            GameObject labelGo = EnsureUiChild(canvasGo, "GlobalStatusText");
            RectTransform labelRt = EnsureRectTransform(labelGo);
            labelRt.anchorMin = new Vector2(0.5f, 0f);
            labelRt.anchorMax = new Vector2(0.5f, 0f);
            labelRt.pivot = new Vector2(0.5f, 0f);
            labelRt.anchoredPosition = new Vector2(0f, 16f);
            labelRt.sizeDelta = new Vector2(760f, 88f);

            TextMeshProUGUI label = EnsureTmpText(labelGo, "Status: Ready");
            label.fontSize = 16;
            label.alignment = TextAlignmentOptions.Center;
            label.enableWordWrapping = true;

            Button clearButton = EnsureActionButton(canvasGo, "ClearStatusButton", "Clear Status", new Vector2(0f, 106f));
            RectTransform clearButtonRt = EnsureRectTransform(clearButton.gameObject);
            clearButtonRt.anchorMin = new Vector2(0.5f, 0f);
            clearButtonRt.anchorMax = new Vector2(0.5f, 0f);
            clearButtonRt.pivot = new Vector2(0.5f, 0f);
            clearButtonRt.anchoredPosition = new Vector2(0f, 110f);
            clearButtonRt.sizeDelta = new Vector2(180f, 28f);

            SerializedObject managerSo = new SerializedObject(uiManager);
            managerSo.FindProperty("globalStatusText").objectReferenceValue = label;
            managerSo.FindProperty("clearStatusButton").objectReferenceValue = clearButton;
            managerSo.FindProperty("maxStatusHistory").intValue = 3;
            managerSo.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void WireUiManagerPanels(UIManager uiManager)
        {
            if (uiManager == null)
            {
                return;
            }

            GameObject tutorial = GameObject.Find("TutorialOverlay");
            GameObject hero = GameObject.Find("HeroManagementPanel");
            GameObject building = GameObject.Find("BuildingInfoPanel");
            GameObject raid = GameObject.Find("RaidAlertUI");
            GameObject economy = GameObject.Find("EconomyDashboard");
            GameObject hud = GameObject.Find("GameHUD");
            GameObject farmUi = GameObject.Find("FarmUI");

            SerializedObject so = new SerializedObject(uiManager);
            so.FindProperty("tutorialOverlay").objectReferenceValue = tutorial;
            so.FindProperty("heroPanel").objectReferenceValue = hero;
            so.FindProperty("buildingPanel").objectReferenceValue = building;
            so.FindProperty("raidAlert").objectReferenceValue = raid;
            so.FindProperty("economyDashboard").objectReferenceValue = economy;
            so.FindProperty("gameHud").objectReferenceValue = hud;
            so.FindProperty("farmUi").objectReferenceValue = farmUi;
            so.ApplyModifiedPropertiesWithoutUndo();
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

        private static TextMeshProUGUI EnsurePanelLabel(GameObject parent, string name, string text, Vector2 anchoredPos, float height)
        {
            GameObject labelGo = EnsureUiChild(parent, name);
            RectTransform labelRt = EnsureRectTransform(labelGo);
            labelRt.anchorMin = new Vector2(0.5f, 1f);
            labelRt.anchorMax = new Vector2(0.5f, 1f);
            labelRt.pivot = new Vector2(0.5f, 1f);
            labelRt.anchoredPosition = anchoredPos;
            labelRt.sizeDelta = new Vector2(320f, height);

            TextMeshProUGUI label = EnsureTmpText(labelGo, text);
            label.fontSize = 16;
            label.alignment = TextAlignmentOptions.MidlineLeft;
            return label;
        }

        private static TMP_InputField EnsureInputField(
            GameObject parent,
            string name,
            string placeholder,
            string initialValue,
            Vector2 anchoredPos)
        {
            GameObject fieldGo = EnsureUiChild(parent, name);
            RectTransform fieldRt = EnsureRectTransform(fieldGo);
            fieldRt.anchorMin = new Vector2(0.5f, 1f);
            fieldRt.anchorMax = new Vector2(0.5f, 1f);
            fieldRt.pivot = new Vector2(0.5f, 1f);
            fieldRt.anchoredPosition = anchoredPos;
            fieldRt.sizeDelta = new Vector2(220f, 28f);
            EnsureImage(fieldGo, new Color(0.15f, 0.15f, 0.15f, 0.95f));

            TMP_InputField input = fieldGo.GetComponent<TMP_InputField>();
            if (input == null)
            {
                input = fieldGo.AddComponent<TMP_InputField>();
            }

            GameObject textAreaGo = EnsureUiChild(fieldGo, "Text Area");
            RectTransform textAreaRt = EnsureRectTransform(textAreaGo);
            textAreaRt.anchorMin = Vector2.zero;
            textAreaRt.anchorMax = Vector2.one;
            textAreaRt.offsetMin = new Vector2(8f, 4f);
            textAreaRt.offsetMax = new Vector2(-8f, -4f);

            GameObject textGo = EnsureUiChild(textAreaGo, "Text");
            RectTransform textRt = EnsureRectTransform(textGo);
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = Vector2.one;
            textRt.offsetMin = Vector2.zero;
            textRt.offsetMax = Vector2.zero;
            TextMeshProUGUI textComponent = EnsureTmpText(textGo, initialValue);
            textComponent.alignment = TextAlignmentOptions.MidlineLeft;
            textComponent.fontSize = 16;

            GameObject placeholderGo = EnsureUiChild(textAreaGo, "Placeholder");
            RectTransform placeholderRt = EnsureRectTransform(placeholderGo);
            placeholderRt.anchorMin = Vector2.zero;
            placeholderRt.anchorMax = Vector2.one;
            placeholderRt.offsetMin = Vector2.zero;
            placeholderRt.offsetMax = Vector2.zero;
            TextMeshProUGUI placeholderComponent = EnsureTmpText(placeholderGo, placeholder);
            placeholderComponent.alignment = TextAlignmentOptions.MidlineLeft;
            placeholderComponent.fontSize = 16;
            placeholderComponent.color = new Color(1f, 1f, 1f, 0.35f);

            input.textViewport = textAreaRt;
            input.textComponent = textComponent;
            input.placeholder = placeholderComponent;
            input.text = initialValue;
            input.lineType = TMP_InputField.LineType.SingleLine;

            return input;
        }

        private static void EnsureEventSystem()
        {
            EventSystem eventSystem = EventSystem.current;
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

        private static PlayerStats EnsurePlayerRig()
        {
            GameObject playerGo = EnsureSceneObject("Player");
            playerGo.tag = "Player";
            playerGo.transform.position = Vector3.zero;
            EnsurePlaceholderSquare(playerGo, "PlayerPlaceholder", new Color(0.2f, 0.9f, 0.25f, 1f), 10);

            Rigidbody2D rb = playerGo.GetComponent<Rigidbody2D>();
            if (rb == null)
            {
                rb = playerGo.AddComponent<Rigidbody2D>();
            }
            rb.gravityScale = 0f;
            rb.freezeRotation = true;

            if (playerGo.GetComponent<CapsuleCollider2D>() == null)
            {
                playerGo.AddComponent<CapsuleCollider2D>();
            }

            PlayerAnimator animator = playerGo.GetComponent<PlayerAnimator>();
            if (animator == null)
            {
                animator = playerGo.AddComponent<PlayerAnimator>();
            }

            PlayerController controller = playerGo.GetComponent<PlayerController>();
            if (controller == null)
            {
                controller = playerGo.AddComponent<PlayerController>();
            }

            SerializedObject controllerSo = new SerializedObject(controller);
            controllerSo.FindProperty("animator").objectReferenceValue = animator;
            controllerSo.ApplyModifiedPropertiesWithoutUndo();

            PlayerStats stats = playerGo.GetComponent<PlayerStats>();
            if (stats == null)
            {
                stats = playerGo.AddComponent<PlayerStats>();
            }

            return stats;
        }

        private static void EnsureCameraFollow(PlayerStats playerStats)
        {
            EnsureMainCamera();
            Camera main = Camera.main;
            if (main == null)
            {
                return;
            }

            CameraFollow2D follow = main.GetComponent<CameraFollow2D>();
            if (follow == null)
            {
                follow = main.gameObject.AddComponent<CameraFollow2D>();
            }

            if (playerStats != null)
            {
                follow.Initialize(playerStats.transform);
            }

            if (!main.orthographic)
            {
                main.orthographic = true;
            }
            main.orthographicSize = 5f;
            main.transform.position = new Vector3(0f, 0f, -10f);
        }

        private static void EnsureBasicWorldLayout(MapZoneManager zoneManager)
        {
            GameObject ground = EnsureSceneObject("Ground");
            ground.transform.position = Vector3.zero;
            SpriteRenderer groundRenderer = ground.GetComponent<SpriteRenderer>();
            if (groundRenderer == null)
            {
                groundRenderer = ground.AddComponent<SpriteRenderer>();
            }
            groundRenderer.color = new Color(0.15f, 0.35f, 0.18f, 1f);
            ground.transform.localScale = new Vector3(12f, 8f, 1f);

            EnsureZone("FarmZone", new Vector3(-3f, 0f, 0f), new Vector2(3f, 3f), ZoneType.Farm, zoneManager);
            EnsureZone("CityZone", new Vector3(3f, 0f, 0f), new Vector2(3f, 3f), ZoneType.City, zoneManager);

            GameObject dungeonGate = EnsureZone("DungeonGateZone", new Vector3(0f, 2.5f, 0f), new Vector2(2f, 1.5f), ZoneType.DungeonEntrance, zoneManager);
            if (dungeonGate.GetComponent<DungeonGate>() == null)
            {
                dungeonGate.AddComponent<DungeonGate>();
            }
        }

        private static GameObject EnsureZone(
            string name,
            Vector3 position,
            Vector2 size,
            ZoneType zoneType,
            MapZoneManager zoneManager)
        {
            GameObject zoneGo = EnsureSceneObject(name);
            zoneGo.transform.position = position;
            EnsureZonePlaceholder(zoneGo, zoneType, size);
            BoxCollider2D collider = zoneGo.GetComponent<BoxCollider2D>();
            if (collider == null)
            {
                collider = zoneGo.AddComponent<BoxCollider2D>();
            }
            collider.isTrigger = true;
            collider.size = size;

            ZoneTrigger trigger = zoneGo.GetComponent<ZoneTrigger>();
            if (trigger == null)
            {
                trigger = zoneGo.AddComponent<ZoneTrigger>();
            }

            SerializedObject so = new SerializedObject(trigger);
            so.FindProperty("zoneType").enumValueIndex = (int)zoneType;
            so.FindProperty("zoneManager").objectReferenceValue = zoneManager;
            so.ApplyModifiedPropertiesWithoutUndo();
            return zoneGo;
        }

        private static void EnsureZonePlaceholder(GameObject zoneGo, ZoneType zoneType, Vector2 size)
        {
            Color color = zoneType switch
            {
                ZoneType.Farm => new Color(0.45f, 0.28f, 0.15f, 0.7f),
                ZoneType.City => new Color(0.55f, 0.55f, 0.55f, 0.7f),
                ZoneType.DungeonEntrance => new Color(0.55f, 0.25f, 0.7f, 0.8f),
                _ => new Color(1f, 1f, 1f, 0.4f)
            };

            EnsurePlaceholderSquare(zoneGo, $"{zoneGo.name}_Placeholder", color, 2, size);
        }

        private static void EnsurePlaceholderSquare(
            GameObject gameObject,
            string textureName,
            Color color,
            int sortingOrder,
            Vector2? worldSize = null)
        {
            SpriteRenderer renderer = gameObject.GetComponent<SpriteRenderer>();
            if (renderer == null)
            {
                renderer = gameObject.AddComponent<SpriteRenderer>();
            }

            renderer.sprite = CreateSolidSquareSprite(textureName, color);
            renderer.sortingOrder = sortingOrder;
            Vector2 size = worldSize ?? Vector2.one;
            gameObject.transform.localScale = new Vector3(size.x, size.y, 1f);
        }

        private static Sprite CreateSolidSquareSprite(string textureName, Color color)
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

        private static void PositionLoanNpc(LoanSharkApeNpc apeNpc)
        {
            if (apeNpc == null)
            {
                return;
            }

            apeNpc.transform.position = new Vector3(2f, 0f, 0f);
        }

        private static void EnsureHouseAndSleepSystem(
            DailyCycleSystem dailyCycleSystem,
            FatigueSystem fatigueSystem,
            SaveSystem saveSystem,
            PlayerStats playerStats)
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

            GameObject sleepPanelGo = EnsureUiChild(canvasGo, "SleepPanel");
            RectTransform sleepPanelRt = EnsureRectTransform(sleepPanelGo);
            sleepPanelRt.anchorMin = new Vector2(0.5f, 0.5f);
            sleepPanelRt.anchorMax = new Vector2(0.5f, 0.5f);
            sleepPanelRt.pivot = new Vector2(0.5f, 0.5f);
            sleepPanelRt.anchoredPosition = Vector2.zero;
            sleepPanelRt.sizeDelta = new Vector2(360f, 180f);
            EnsureImage(sleepPanelGo, new Color(0.05f, 0.05f, 0.08f, 0.85f));

            Component sleepPanel = EnsureComponentByTypeName(sleepPanelGo, "FantasyMerchant.UI.SleepPanel");

            GameObject summaryPanelGo = EnsureUiChild(canvasGo, "DailySummaryPanel");
            RectTransform summaryRt = EnsureRectTransform(summaryPanelGo);
            summaryRt.anchorMin = new Vector2(0.5f, 0.5f);
            summaryRt.anchorMax = new Vector2(0.5f, 0.5f);
            summaryRt.pivot = new Vector2(0.5f, 0.5f);
            summaryRt.anchoredPosition = Vector2.zero;
            summaryRt.sizeDelta = new Vector2(420f, 220f);
            EnsureImage(summaryPanelGo, new Color(0.08f, 0.08f, 0.12f, 0.92f));

            Component summaryPanel = EnsureComponentByTypeName(summaryPanelGo, "FantasyMerchant.UI.DailySummaryPanel");

            TextMeshProUGUI summaryText = EnsurePanelLabel(summaryPanelGo, "SummaryText", "Daily Summary Ready", new Vector2(0f, -22f), 96f);
            summaryText.alignment = TextAlignmentOptions.Center;
            Button summaryCloseButton = EnsureActionButton(summaryPanelGo, "CloseButton", "Close", new Vector2(0f, -156f));
            if (summaryPanel != null)
            {
                SerializedObject summarySo = new SerializedObject(summaryPanel);
                summarySo.FindProperty("summaryText").objectReferenceValue = summaryText;
                summarySo.FindProperty("closeButton").objectReferenceValue = summaryCloseButton;
                summarySo.ApplyModifiedPropertiesWithoutUndo();
            }

            TextMeshProUGUI sleepStatus = EnsurePanelLabel(sleepPanelGo, "StatusText", "Sleep to start a new day", new Vector2(0f, -24f), 46f);
            sleepStatus.alignment = TextAlignmentOptions.Center;
            Button sleepButton = EnsureActionButton(sleepPanelGo, "SleepButton", "Sleep", new Vector2(0f, -94f));
            Button closeButton = EnsureActionButton(sleepPanelGo, "CloseButton", "Close", new Vector2(0f, -132f));

            if (sleepPanel != null)
            {
                SerializedObject sleepSo = new SerializedObject(sleepPanel);
                sleepSo.FindProperty("dailyCycleSystem").objectReferenceValue = dailyCycleSystem;
                sleepSo.FindProperty("playerStats").objectReferenceValue = playerStats;
                sleepSo.FindProperty("fatigueSystem").objectReferenceValue = fatigueSystem;
                sleepSo.FindProperty("saveSystem").objectReferenceValue = saveSystem;
                sleepSo.FindProperty("dailySummaryPanel").objectReferenceValue = summaryPanelGo;
                sleepSo.FindProperty("sleepButton").objectReferenceValue = sleepButton;
                sleepSo.FindProperty("closeButton").objectReferenceValue = closeButton;
                sleepSo.FindProperty("statusText").objectReferenceValue = sleepStatus;
                sleepSo.ApplyModifiedPropertiesWithoutUndo();
            }

            GameObject houseGo = EnsureSceneObject("House");
            houseGo.transform.position = new Vector3(-1.5f, -1.8f, 0f);
            EnsurePlaceholderSquare(houseGo, "HousePlaceholder", new Color(0.2f, 0.4f, 0.85f, 1f), 6, new Vector2(1f, 1f));
            if (houseGo.GetComponent<BoxCollider2D>() == null)
            {
                houseGo.AddComponent<BoxCollider2D>();
            }

            Component houseInteraction = EnsureComponentByTypeName(houseGo, "FantasyMerchant.Map.HouseInteraction");
            if (houseInteraction != null)
            {
                SerializedObject houseSo = new SerializedObject(houseInteraction);
                houseSo.FindProperty("sleepPanel").objectReferenceValue = sleepPanel;
                houseSo.FindProperty("playerTransform").objectReferenceValue = playerStats != null ? playerStats.transform : null;
                houseSo.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static Component EnsureComponentByTypeName(GameObject target, string fullTypeName)
        {
            if (target == null || string.IsNullOrWhiteSpace(fullTypeName))
            {
                return null;
            }

            Component existing = target.GetComponent(fullTypeName);
            if (existing != null)
            {
                return existing;
            }

            Type resolved = Type.GetType(fullTypeName);
            if (resolved == null)
            {
                for (int i = 0; i < AppDomain.CurrentDomain.GetAssemblies().Length; i++)
                {
                    var assembly = AppDomain.CurrentDomain.GetAssemblies()[i];
                    resolved = assembly.GetType(fullTypeName);
                    if (resolved != null)
                    {
                        break;
                    }
                }
            }

            if (resolved == null || !typeof(Component).IsAssignableFrom(resolved))
            {
                return null;
            }

            return target.GetComponent(resolved) ?? target.AddComponent(resolved);
        }
    }
}
