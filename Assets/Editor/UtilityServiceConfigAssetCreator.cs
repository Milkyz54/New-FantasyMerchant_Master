using FantasyMerchant.Utilities;
using UnityEditor;
using UnityEngine;

public static class UtilityServiceConfigAssetCreator
{
    private const string AssetPath = "Assets/Resources/Data/UtilityServiceConfig.asset";

    [MenuItem("FantasyMerchant/Utilities/Create UtilityServiceConfig Asset")]
    public static void CreateAsset()
    {
        UtilityServiceConfig existing = AssetDatabase.LoadAssetAtPath<UtilityServiceConfig>(AssetPath);
        if (existing != null)
        {
            Debug.Log($"[Utilities] Config already exists at {AssetPath}");
            Selection.activeObject = existing;
            return;
        }

        UtilityServiceConfig config = UtilityServiceConfig.CreateRuntimeDefaults();
        System.IO.Directory.CreateDirectory(Application.dataPath + "/Resources/Data");
        AssetDatabase.CreateAsset(config, AssetPath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Selection.activeObject = config;
        Debug.Log($"[Utilities] Created {AssetPath}");
    }
}
