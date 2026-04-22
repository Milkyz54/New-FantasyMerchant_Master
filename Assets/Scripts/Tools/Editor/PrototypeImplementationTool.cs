using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class PrototypeImplementationTool
{
    [MenuItem("Tools/FantasyMerchant/Setup/Setup All (Recommended)")]
    public static void SetupAllRecommended()
    {
        CreateRequiredFolders();
        CreateBootstrapScene();
        CreateGameSceneSkeleton();
        CreatePlaceholderTextures();
        CreateScriptableObjectSeeds();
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
            "Assets/Scripts/Core",
            "Assets/Scripts/Economy",
            "Assets/Scripts/Combat",
            "Assets/Scripts/Hero",
            "Assets/Scripts/Farm",
            "Assets/Scripts/Items",
            "Assets/Scripts/City",
            "Assets/Scripts/UI",
            "Assets/Scripts/Tools",
            "Assets/Prefabs/UI",
            "Assets/Prefabs/Buildings",
            "Assets/Prefabs/Heroes",
            "Assets/Prefabs/VFX",
            "Assets/Scenes",
            "Assets/ScriptableObjects/Buildings",
            "Assets/ScriptableObjects/Weapons",
            "Assets/Archive",
            "Assets/Doc"
        };

        foreach (var folder in folders)
            if (!AssetDatabase.IsValidFolder(folder))
                EnsureFolder(folder);

        AssetDatabase.Refresh();
        Debug.Log("[Setup] Required folders created.");
    }

    [MenuItem("Tools/FantasyMerchant/Setup/Create Bootstrap Scene")]
    public static void CreateBootstrapScene()
    {
        CreateRequiredFolders();
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var go = new GameObject("GameBootstrapper");
        go.AddComponent<GameBootstrapper>();
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Bootstrap.unity");
        Debug.Log("[Setup] Bootstrap scene created.");
    }

    [MenuItem("Tools/FantasyMerchant/Setup/Create Game Scene Skeleton")]
    public static void CreateGameSceneSkeleton()
    {
        CreateRequiredFolders();
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var canvasGo = new GameObject("HUDCanvas");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGo.AddComponent<UnityEngine.UI.CanvasScaler>();
        canvasGo.AddComponent<UnityEngine.UI.GraphicRaycaster>();

        CreateWithComponent<HUDController>("HUDController", canvasGo.transform);
        CreateWithComponent<WarningUIController>("AlertContainer", canvasGo.transform);
        CreateWithComponent<NotificationUIController>("NotificationContainer", canvasGo.transform);

        var mainPanel = new GameObject("MainPanel");
        mainPanel.transform.SetParent(canvasGo.transform, false);

        CreateWithComponent<InventoryUI>("InventoryPanel", mainPanel.transform);
        CreateWithComponent<HeroRosterUI>("HeroRosterPanel", mainPanel.transform);
        CreateWithComponent<DungeonUI>("DungeonPanel", mainPanel.transform);
        CreateWithComponent<BuildingCatalogUI>("BuildingCatalogPanel", mainPanel.transform);
        CreateWithComponent<FarmPlotUI>("FarmPanel", mainPanel.transform);
        CreateWithComponent<CraftingUI>("CraftingPanel", mainPanel.transform);
        CreateWithComponent<EconomyDashboardUI>("DashboardPanel", mainPanel.transform);
        CreateWithComponent<PriceTickerUI>("PriceTickerPanel", mainPanel.transform);
        CreateWithComponent<LoginUI>("LoginPanel", mainPanel.transform);
        CreateWithComponent<InvasionUI>("InvasionPanel", mainPanel.transform);

        CreateWithComponent<BuildingPlacementUI>("CityGrid", null);
        CreateWithComponent<GameSceneAutoBinder>("GameSceneAutoBinder", null);

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Game.unity");
        Debug.Log("[Setup] Game scene skeleton created.");
    }

    [MenuItem("Tools/FantasyMerchant/Setup/Create Placeholder Textures")]
    public static void CreatePlaceholderTextures()
    {
        CreateRequiredFolders();
        CreateSolidTexture("Assets/Prefabs/Heroes/HeroPlaceholder.png", 64, 64, new Color32(0x4A, 0x90, 0xD9, 0xFF));
        CreateSolidTexture("Assets/Prefabs/Buildings/BuildingPlaceholder.png", 64, 64, new Color32(0x7C, 0xB3, 0x42, 0xFF));
        CreateSolidTexture("Assets/Prefabs/UI/ItemPlaceholder.png", 32, 32, new Color32(0xFF, 0xA7, 0x26, 0xFF));
        AssetDatabase.Refresh();
        Debug.Log("[Setup] Placeholder textures generated.");
    }

    [MenuItem("Tools/FantasyMerchant/Setup/Create ScriptableObject Seeds")]
    public static void CreateScriptableObjectSeeds()
    {
        CreateRequiredFolders();
        CreateBuildingAsset("Assets/ScriptableObjects/Buildings/Building_House.asset", "BLD001", 200, 1, 5, 8);
        CreateBuildingAsset("Assets/ScriptableObjects/Buildings/Building_Market.asset", "BLD002", 250, 1, 20, 12);
        CreateBuildingAsset("Assets/ScriptableObjects/Buildings/Building_Farm.asset", "BLD003", 300, 1, 15, 10);

        CreateWeaponAsset("Assets/ScriptableObjects/Weapons/Weapon_IronSword.asset", "EQ001", 100, 3, 6, "RP009");
        CreateWeaponAsset("Assets/ScriptableObjects/Weapons/Weapon_HunterBow.asset", "EQ002", 90, 3, 5, "RP009");
        CreateWeaponAsset("Assets/ScriptableObjects/Weapons/Weapon_CrystalStaff.asset", "EQ003", 80, 3, 6, "RS005");
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[Setup] ScriptableObject seed assets created.");
    }

    [MenuItem("Tools/FantasyMerchant/Setup/Apply Build Settings")]
    public static void ApplyBuildSettings()
    {
        var bootstrap = AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Scenes/Bootstrap.unity");
        var game = AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Scenes/Game.unity");
        if (bootstrap == null || game == null)
        {
            Debug.LogWarning("[Setup] Scenes missing. Create scenes first.");
            return;
        }

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/Bootstrap.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Game.unity", true)
        };
        Debug.Log("[Setup] Build settings updated (Bootstrap index 0).");
    }

    [MenuItem("Tools/FantasyMerchant/Setup/Validate Project Readiness")]
    public static void ValidateProjectReadiness()
    {
        bool ok = true;
        ok &= CheckFolder("Assets/Scenes");
        ok &= CheckFolder("Assets/Resources/Data");
        ok &= CheckFolder("Assets/ScriptableObjects/Buildings");
        ok &= CheckFolder("Assets/ScriptableObjects/Weapons");
        ok &= CheckFile("Assets/Scenes/Bootstrap.unity");
        ok &= CheckFile("Assets/Scenes/Game.unity");
        ok &= CheckFile("Assets/Archive/Archive.asmdef");
        ok &= CheckFile("Assets/Scripts/Tools/AssetStoreAdapter.cs");
        ok &= CheckFile("Assets/Scripts/UI/HUDController.cs");
        ok &= CheckFile("Assets/Scripts/UI/LoginUI.cs");
        ok &= CheckFile("Assets/Scripts/UI/InventoryUI.cs");
        ok &= CheckFile("Assets/Scripts/UI/MarketUI.cs");
        ok &= CheckFile("Assets/Scripts/UI/CraftingUI.cs");
        ok &= CheckFile("Assets/Scripts/UI/DungeonUI.cs");
        ok &= CheckFile("Assets/Scripts/UI/InvasionUI.cs");
        ok &= CheckFile("Assets/Scripts/UI/HeroRosterUI.cs");
        ok &= CheckFile("Assets/Scripts/UI/FarmPlotUI.cs");
        ok &= CheckFile("Assets/Scripts/Tools/GameSceneAutoBinder.cs");

        var scenes = EditorBuildSettings.scenes;
        if (scenes == null || scenes.Length < 2 ||
            scenes[0].path != "Assets/Scenes/Bootstrap.unity" ||
            scenes[1].path != "Assets/Scenes/Game.unity")
        {
            Debug.LogWarning("[Validate] Build settings ยังไม่ตรง (ต้อง Bootstrap index 0, Game index 1)");
            ok = false;
        }

        if (ok) Debug.Log("[Validate] Project readiness PASS");
        else Debug.LogWarning("[Validate] Project readiness has missing items. Run Setup All (Recommended).");
    }

    static bool CheckFolder(string path)
    {
        bool exists = AssetDatabase.IsValidFolder(path);
        if (!exists) Debug.LogWarning($"[Validate] Missing folder: {path}");
        return exists;
    }

    static bool CheckFile(string path)
    {
        bool exists = AssetDatabase.LoadMainAssetAtPath(path) != null;
        if (!exists) Debug.LogWarning($"[Validate] Missing file: {path}");
        return exists;
    }

    static void EnsureFolder(string folder)
    {
        var parts = folder.Split('/');
        string current = parts[0];
        for (int i = 1; i < parts.Length; i++)
        {
            string next = current + "/" + parts[i];
            if (!AssetDatabase.IsValidFolder(next))
                AssetDatabase.CreateFolder(current, parts[i]);
            current = next;
        }
    }

    static GameObject CreateWithComponent<T>(string name, Transform parent) where T : Component
    {
        var go = new GameObject(name);
        if (parent != null) go.transform.SetParent(parent, false);
        go.AddComponent<T>();
        return go;
    }

    static void CreateSolidTexture(string path, int width, int height, Color color)
    {
        var tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
        var pixels = new Color[width * height];
        for (int i = 0; i < pixels.Length; i++) pixels[i] = color;
        tex.SetPixels(pixels);
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
    }

    static void CreateBuildingAsset(string path, string id, int maxDur, int decay, int income, int upkeep)
    {
        if (AssetDatabase.LoadAssetAtPath<BuildingDurabilityData>(path) != null) return;
        var asset = ScriptableObject.CreateInstance<BuildingDurabilityData>();
        asset.buildingID = id;
        asset.buildingNameTH = id;
        asset.maxDurability = maxDur;
        asset.decayPerDay = decay;
        asset.passiveIncome_perDay = income;
        asset.upkeepCost_perDay = upkeep;
        asset.repairGoldCost = Mathf.Max(1, upkeep * 2);
        AssetDatabase.CreateAsset(asset, path);
    }

    static void CreateWeaponAsset(string path, string id, int maxDur, int lossDungeon, int lossBoss, string repairItem)
    {
        if (AssetDatabase.LoadAssetAtPath<WeaponDurabilityData>(path) != null) return;
        var asset = ScriptableObject.CreateInstance<WeaponDurabilityData>();
        asset.weaponID = id;
        asset.weaponNameTH = id;
        asset.maxDurability = maxDur;
        asset.lossPerUse_Dungeon = lossDungeon;
        asset.lossPerBossHit = lossBoss;
        asset.repairItem1ID = repairItem;
        asset.repairItem1Qty = 1;
        AssetDatabase.CreateAsset(asset, path);
    }
}
