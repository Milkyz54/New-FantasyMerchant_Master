using System.IO;
using FantasyMerchant.Runtime;
using UnityEditor;
using UnityEngine;

public static class ProjectAutoSetupTool
{
    [MenuItem("FantasyMerchant/Project Setup/Prepare Project For Asset Store")]
    public static void PrepareProjectForAssetStore()
    {
        EnsureFolder("Assets/Art");
        EnsureFolder("Assets/Art/AssetStore");
        EnsureFolder("Assets/Art/AssetStore/_Incoming");
        EnsureFolder("Assets/Art/Production");
        EnsureFolder("Assets/Art/Production/Characters");
        EnsureFolder("Assets/Art/Production/Environment");
        EnsureFolder("Assets/Art/Production/UI");
        EnsureFolder("Assets/Art/Production/VFX");
        EnsureFolder("Assets/Art/Production/Audio");
        EnsureFolder("Assets/Art/Production/Prefabs");
        EnsureFolder("Assets/Art/Production/Materials");
        EnsureFolder("Assets/Art/Production/Animations");
        EnsureFolder("Assets/Art/Production/Tilesets");
        EnsureFolder("Assets/Resources");
        EnsureFolder("Assets/Resources/Config");

        EnsurePresentationProfileAsset();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[ProjectAutoSetup] Project prepared for Asset Store imports.");
    }

    [MenuItem("FantasyMerchant/Project Setup/Validate Ready To Play")]
    public static void ValidateReadyToPlay()
    {
        bool startupOk = ValidatePreflight();
        bool hasProfile = AssetDatabase.LoadAssetAtPath<GamePresentationProfile>("Assets/Resources/Config/GamePresentationProfile.asset") != null;

        if (!hasProfile)
            Debug.LogWarning("[ProjectAutoSetup] Missing GamePresentationProfile asset. The game still runs with runtime fallback.");

        if (startupOk)
            Debug.Log("[ProjectAutoSetup] Ready-to-play validation passed.");
        else
            Debug.LogError("[ProjectAutoSetup] Validation failed. Resolve StartupHealth failures first.");
    }

    [MenuItem("FantasyMerchant/Project Setup/Auto Organize Incoming Asset Store Pack")]
    public static void AutoOrganizeIncomingAssetStorePack()
    {
        PrepareProjectForAssetStore();

        var result = AssetStoreAutoOrganizer.OrganizeIncomingAssets();
        Debug.Log($"[ProjectAutoSetup] Auto-organize done. moved={result.movedCount} skipped={result.skippedCount}");
        if (result.movedCount > 0)
        {
            foreach (var line in result.moved)
                Debug.Log($"[ProjectAutoSetup] {line}");
        }
        if (result.skippedCount > 0)
        {
            foreach (var line in result.skipped)
                Debug.LogWarning($"[ProjectAutoSetup] {line}");
        }
    }

    [MenuItem("FantasyMerchant/Project Setup/Run Full Import Pipeline (One Click)")]
    public static void RunFullImportPipeline()
    {
        PrepareProjectForAssetStore();
        AutoOrganizeIncomingAssetStorePack();

        if (!GamePresentationProfileAutoMapper.TryAutoMapDefaultProfile(out string mapMessage))
            Debug.LogWarning($"[ProjectAutoSetup] Auto map profile failed: {mapMessage}");
        else
            Debug.Log($"[ProjectAutoSetup] {mapMessage}");

        ValidateReadyToPlay();
    }

    static bool ValidatePreflight()
    {
        bool ok = true;
        string[] requiredFolders =
        {
            "Assets/Scripts",
            "Assets/Scenes",
            "Assets/Resources/Data",
            "Assets/Art/AssetStore/_Incoming",
            "Assets/Art/Production"
        };

        foreach (string folder in requiredFolders)
        {
            if (AssetDatabase.IsValidFolder(folder)) continue;
            Debug.LogError($"[ProjectAutoSetup] Missing folder: {folder}");
            ok = false;
        }

        if (EditorBuildSettings.scenes == null || EditorBuildSettings.scenes.Length == 0)
        {
            Debug.LogError("[ProjectAutoSetup] No build scenes configured.");
            ok = false;
        }

        if (PlayerSettings.companyName == "DefaultCompany")
            Debug.LogWarning("[ProjectAutoSetup] Company name is still template value.");

        if (PlayerSettings.applicationIdentifier == "com.DefaultCompany.2D-URP")
            Debug.LogWarning("[ProjectAutoSetup] Application identifier is still template value.");

        return ok;
    }

    static void EnsurePresentationProfileAsset()
    {
        const string path = "Assets/Resources/Config/GamePresentationProfile.asset";
        var existing = AssetDatabase.LoadAssetAtPath<GamePresentationProfile>(path);
        if (existing != null)
            return;

        var profile = ScriptableObject.CreateInstance<GamePresentationProfile>();
        profile.profileName = "Default Placeholder";
        profile.notes = "Auto-created profile. Replace paths after importing Asset Store packs.";
        AssetDatabase.CreateAsset(profile, path);
    }

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path))
            return;

        string parent = Path.GetDirectoryName(path)?.Replace("\\", "/");
        string name = Path.GetFileName(path);
        if (!string.IsNullOrWhiteSpace(parent) && !AssetDatabase.IsValidFolder(parent))
            EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, name);
    }
}
