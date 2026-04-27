using System.Text;
using UnityEngine;

namespace FantasyMerchant.Runtime
{
    public static class PresentationProfileRuntime
    {
        public static bool ValidateOptionalAssetPaths(out string report)
        {
            GamePresentationProfile profile = Resources.Load<GamePresentationProfile>("Config/GamePresentationProfile");
            if (profile == null)
            {
                report = "[PresentationProfileRuntime] Missing profile: Resources/Config/GamePresentationProfile.asset";
                return false;
            }

            bool ok = true;
            var builder = new StringBuilder();
            builder.AppendLine("[PresentationProfileRuntime] Mapping validation result:");

            ok &= ValidatePath(profile.playerIdleSpritePath, "Player Idle Sprite", builder);
            ok &= ValidatePath(profile.townTilesetPath, "Town Tileset", builder);
            ok &= ValidatePath(profile.shopPanelSpritePath, "Shop Panel Sprite", builder);
            ok &= ValidatePath(profile.slashVfxPrefabPath, "Slash VFX Prefab", builder);
            ok &= ValidatePath(profile.clickSfxPath, "Click SFX", builder);
            ok &= ValidatePath(profile.bgmTownPath, "BGM Town", builder);

            builder.AppendLine(ok ? "Status: OK" : "Status: Missing optional assets found");
            report = builder.ToString();
            return ok;
        }

        private static bool ValidatePath(string path, string label, StringBuilder builder)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                builder.AppendLine($"- {label}: (empty)");
                return false;
            }

            Object asset = Resources.Load(NormalizeResourcesPath(path));
            bool found = asset != null;
            builder.AppendLine(found
                ? $"- {label}: OK ({path})"
                : $"- {label}: Missing ({path})");
            return found;
        }

        private static string NormalizeResourcesPath(string path)
        {
            string normalized = path.Replace("\\", "/");
            const string assetsPrefix = "Assets/Resources/";
            if (normalized.StartsWith(assetsPrefix))
            {
                normalized = normalized.Substring(assetsPrefix.Length);
            }

            int extensionIndex = normalized.LastIndexOf('.');
            if (extensionIndex > 0)
            {
                normalized = normalized.Substring(0, extensionIndex);
            }

            return normalized;
        }
    }
}
