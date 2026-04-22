using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class AssetStoreAutoOrganizer
{
    private const string IncomingRoot = "Assets/Art/AssetStore/_Incoming";
    private const string ProductionRoot = "Assets/Art/Production";

    [Serializable]
    public class OrganizeResult
    {
        public int movedCount;
        public int skippedCount;
        public List<string> moved = new();
        public List<string> skipped = new();
    }

    public static OrganizeResult OrganizeIncomingAssets()
    {
        var result = new OrganizeResult();
        if (!AssetDatabase.IsValidFolder(IncomingRoot))
        {
            result.skipped.Add($"Incoming folder missing: {IncomingRoot}");
            result.skippedCount++;
            return result;
        }

        string[] guids = AssetDatabase.FindAssets(string.Empty, new[] { IncomingRoot });
        foreach (string guid in guids)
        {
            string sourcePath = AssetDatabase.GUIDToAssetPath(guid);
            if (string.IsNullOrWhiteSpace(sourcePath) || AssetDatabase.IsValidFolder(sourcePath))
                continue;
            if (sourcePath.EndsWith(".meta", StringComparison.OrdinalIgnoreCase))
                continue;

            string destinationFolder = ResolveDestinationFolder(sourcePath);
            if (string.IsNullOrWhiteSpace(destinationFolder))
            {
                result.skipped.Add($"Skipped (unsupported type): {sourcePath}");
                result.skippedCount++;
                continue;
            }

            EnsureFolder(destinationFolder);
            string targetPath = AssetDatabase.GenerateUniqueAssetPath($"{destinationFolder}/{Path.GetFileName(sourcePath)}");
            if (string.Equals(sourcePath, targetPath, StringComparison.OrdinalIgnoreCase))
                continue;

            string moveError = AssetDatabase.MoveAsset(sourcePath, targetPath);
            if (string.IsNullOrWhiteSpace(moveError))
            {
                result.moved.Add($"{sourcePath} -> {targetPath}");
                result.movedCount++;
            }
            else
            {
                result.skipped.Add($"Move failed: {sourcePath} ({moveError})");
                result.skippedCount++;
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        return result;
    }

    static string ResolveDestinationFolder(string sourcePath)
    {
        string ext = Path.GetExtension(sourcePath).ToLowerInvariant();
        string name = Path.GetFileNameWithoutExtension(sourcePath).ToLowerInvariant();

        if (ext is ".png" or ".jpg" or ".jpeg" or ".psd" or ".tga")
        {
            if (ContainsAny(name, "ui", "icon", "button", "panel", "hud", "menu"))
                return $"{ProductionRoot}/UI";
            if (ContainsAny(name, "tile", "tileset", "tilemap"))
                return $"{ProductionRoot}/Tilesets";
            if (ContainsAny(name, "char", "player", "hero", "npc", "enemy", "monster"))
                return $"{ProductionRoot}/Characters";
            return $"{ProductionRoot}/Environment";
        }

        if (ext is ".wav" or ".mp3" or ".ogg" or ".aiff")
            return $"{ProductionRoot}/Audio";
        if (ext is ".prefab")
            return ContainsAny(name, "vfx", "fx", "slash", "hit", "explosion", "spark")
                ? $"{ProductionRoot}/VFX"
                : $"{ProductionRoot}/Prefabs";
        if (ext is ".anim" or ".controller" or ".overridecontroller" or ".mask")
            return $"{ProductionRoot}/Animations";
        if (ext is ".mat" or ".shader" or ".shadergraph")
            return $"{ProductionRoot}/Materials";
        if (ext is ".fbx")
            return $"{ProductionRoot}/Characters";

        return string.Empty;
    }

    static bool ContainsAny(string input, params string[] needles)
    {
        foreach (var needle in needles)
        {
            if (input.Contains(needle, StringComparison.OrdinalIgnoreCase))
                return true;
        }
        return false;
    }

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path)?.Replace("\\", "/");
        string name = Path.GetFileName(path);
        if (!string.IsNullOrWhiteSpace(parent) && !AssetDatabase.IsValidFolder(parent))
            EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, name);
    }
}
