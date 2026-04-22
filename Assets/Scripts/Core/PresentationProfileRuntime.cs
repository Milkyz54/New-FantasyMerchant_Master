using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public static class PresentationProfileRuntime
{
    public const string ResourcePath = "Config/GamePresentationProfile";
    static GamePresentationProfile _cached;

    public static GamePresentationProfile Current
    {
        get
        {
            if (_cached != null) return _cached;
            _cached = Resources.Load<GamePresentationProfile>(ResourcePath);
            if (_cached == null)
            {
                _cached = ScriptableObject.CreateInstance<GamePresentationProfile>();
                _cached.profileName = "Runtime Fallback";
            }
            return _cached;
        }
    }

    public static bool HasSavedProfile()
        => Resources.Load<GamePresentationProfile>(ResourcePath) != null;

    public static bool ValidateOptionalAssetPaths(out string report)
    {
        var profile = Current;
        int missing = 0;
        System.Text.StringBuilder sb = new();
        sb.AppendLine("[Presentation] Optional asset mapping report");
        missing += ValidatePath(profile.playerIdleSpritePath, typeof(Sprite), "playerIdleSpritePath", sb);
        missing += ValidatePath(profile.townTilesetPath, typeof(Texture2D), "townTilesetPath", sb);
        missing += ValidatePath(profile.shopPanelSpritePath, typeof(Sprite), "shopPanelSpritePath", sb);
        missing += ValidatePath(profile.slashVfxPrefabPath, typeof(GameObject), "slashVfxPrefabPath", sb);
        missing += ValidatePath(profile.clickSfxPath, typeof(AudioClip), "clickSfxPath", sb);
        missing += ValidatePath(profile.bgmTownPath, typeof(AudioClip), "bgmTownPath", sb);

        if (missing == 0)
            sb.AppendLine("[Presentation] All optional mappings currently resolve.");
        else
            sb.AppendLine($"[Presentation] Missing optional mappings: {missing}");

        report = sb.ToString();
        return missing == 0;
    }

    static int ValidatePath(string path, System.Type type, string label, System.Text.StringBuilder sb)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            sb.AppendLine($"- {label}: empty path (placeholder mode)");
            return 0;
        }

        Object loaded = TryLoad(path, type);
        if (loaded != null)
        {
            sb.AppendLine($"- {label}: OK ({path})");
            return 0;
        }

        sb.AppendLine($"- {label}: missing ({path})");
        return 1;
    }

    static Object TryLoad(string path, System.Type type)
    {
        if (string.IsNullOrWhiteSpace(path))
            return null;

        // Support legacy values that point to Resources style path.
        string resourcesPath = NormalizeResourcesPath(path);
        if (!string.IsNullOrWhiteSpace(resourcesPath))
        {
            var fromResources = Resources.Load(resourcesPath, type);
            if (fromResources != null) return fromResources;
        }

#if UNITY_EDITOR
        if (path.StartsWith("Assets/", System.StringComparison.OrdinalIgnoreCase))
            return AssetDatabase.LoadAssetAtPath(path, type);
#endif
        return null;
    }

    static string NormalizeResourcesPath(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return string.Empty;
        if (!path.StartsWith("Assets/", System.StringComparison.OrdinalIgnoreCase))
            return path;

        const string marker = "/Resources/";
        int idx = path.IndexOf(marker, System.StringComparison.OrdinalIgnoreCase);
        if (idx < 0) return string.Empty;

        string after = path[(idx + marker.Length)..];
        int dot = after.LastIndexOf('.');
        if (dot > 0) after = after[..dot];
        return after;
    }
}
