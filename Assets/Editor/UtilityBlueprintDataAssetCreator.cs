using FantasyMerchant.Utilities;
using UnityEditor;
using UnityEngine;

public static class UtilityBlueprintDataAssetCreator
{
    private const string AssetPath = "Assets/Resources/Data/UtilityBlueprintData.asset";

    [MenuItem("FantasyMerchant/Utilities/Create UtilityBlueprintData Asset")]
    public static void CreateAsset()
    {
        UtilityBlueprintData existing = AssetDatabase.LoadAssetAtPath<UtilityBlueprintData>(AssetPath);
        if (existing != null)
        {
            Selection.activeObject = existing;
            return;
        }

        UtilityBlueprintData data = UtilityBlueprintData.CreateRuntimeDefaults();
        AssetDatabase.CreateAsset(data, AssetPath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Selection.activeObject = data;
    }
}
