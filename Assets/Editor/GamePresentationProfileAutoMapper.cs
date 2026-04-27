using System;
using System.Collections.Generic;
using System.IO;
using FantasyMerchant.Runtime;
using UnityEditor;

public static class GamePresentationProfileAutoMapper
{
    public static bool TryAutoMapDefaultProfile(out string message)
    {
        const string profilePath = "Assets/Resources/Config/GamePresentationProfile.asset";
        var profile = AssetDatabase.LoadAssetAtPath<GamePresentationProfile>(profilePath);
        if (profile == null)
        {
            message = $"Profile not found: {profilePath}";
            return false;
        }

        profile.playerIdleSpritePath = FindBest("Assets/Art/Production/Characters", "idle", "Sprite", profile.playerIdleSpritePath);
        profile.townTilesetPath = FindBest("Assets/Art/Production/Tilesets", "tile", "Texture2D", profile.townTilesetPath);
        profile.shopPanelSpritePath = FindBest("Assets/Art/Production/UI", "panel", "Sprite", profile.shopPanelSpritePath);
        profile.slashVfxPrefabPath = FindBest("Assets/Art/Production/VFX", "slash", "GameObject", profile.slashVfxPrefabPath);
        profile.clickSfxPath = FindBest("Assets/Art/Production/Audio", "click", "AudioClip", profile.clickSfxPath);
        profile.bgmTownPath = FindBest("Assets/Art/Production/Audio", "bgm", "AudioClip", profile.bgmTownPath);

        EditorUtility.SetDirty(profile);
        AssetDatabase.SaveAssets();
        message = "Auto-mapped profile using best guess asset paths.";
        return true;
    }

    static string FindBest(string root, string keyword, string typeName, string fallback)
    {
        List<string> options = BuildOptions(root, typeName);
        foreach (var option in options)
        {
            string file = Path.GetFileNameWithoutExtension(option);
            if (file.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                return option;
        }
        return string.IsNullOrWhiteSpace(fallback) ? string.Empty : fallback;
    }

    static List<string> BuildOptions(string root, string typeName)
    {
        var list = new List<string>();
        if (!AssetDatabase.IsValidFolder(root))
            return list;

        string[] guids = AssetDatabase.FindAssets($"t:{typeName}", new[] { root });
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!string.IsNullOrWhiteSpace(path))
                list.Add(path);
        }
        list.Sort(StringComparer.OrdinalIgnoreCase);
        return list;
    }
}
