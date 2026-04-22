using UnityEngine;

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

        Object loaded = Resources.Load(path, type);
        if (loaded != null)
        {
            sb.AppendLine($"- {label}: OK ({path})");
            return 0;
        }

        sb.AppendLine($"- {label}: missing ({path})");
        return 1;
    }
}
