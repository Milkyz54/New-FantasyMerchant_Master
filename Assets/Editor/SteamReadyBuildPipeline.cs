using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;

namespace FantasyMerchant.Editor
{
    public static class SteamReadyBuildPipeline
    {
        private const string BuildRoot = "Builds";
        private const string ProductName = "FantasyMerchant";

        [MenuItem("FantasyMerchant/Build/Windows (Steam Ready)")]
        public static void BuildWindows()
        {
            RunBuild(BuildTarget.StandaloneWindows64, Path.Combine(BuildRoot, "Windows", $"{ProductName}.exe"));
        }

        [MenuItem("FantasyMerchant/Build/macOS (Steam Ready)")]
        public static void BuildMacOS()
        {
            RunBuild(BuildTarget.StandaloneOSX, Path.Combine(BuildRoot, "macOS", $"{ProductName}.app"));
        }

        [MenuItem("FantasyMerchant/Build/Validate Build Gate")]
        public static void ValidateBuildGate()
        {
            string[] scenes = GetEnabledScenes();
            if (scenes.Length == 0)
                throw new InvalidOperationException("No enabled scenes in Build Settings.");

            if (!scenes.Any(scene => scene.EndsWith("Main.unity", StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Main.unity is not part of enabled build scenes.");

            if (!scenes.Any(scene => scene.EndsWith("Dungeon.unity", StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Dungeon.unity is not part of enabled build scenes.");

            if (PlayerSettings.companyName == "DefaultCompany")
                throw new InvalidOperationException("PlayerSettings.companyName must be production-ready.");

            if (PlayerSettings.applicationIdentifier == "com.DefaultCompany.2D-URP")
                throw new InvalidOperationException("applicationIdentifier is still template value.");

            UnityEngine.Debug.Log("[SteamReadyBuildPipeline] Build gate validation passed.");
        }

        private static void RunBuild(BuildTarget target, string outputPath)
        {
            ValidateBuildGate();

            BuildTargetGroup group = BuildPipeline.GetBuildTargetGroup(target);
            if (!BuildPipeline.IsBuildTargetSupported(group, target))
            {
                throw new InvalidOperationException(
                    $"Build target {target} is not installed or unsupported on this machine. " +
                    "Unity Hub → Installs → your Editor version → Add modules → enable " +
                    (target == BuildTarget.StandaloneWindows64
                        ? "Windows Build Support (Mono or IL2CPP)."
                        : "macOS Build Support (Mono)."));
            }

            string fullOutput = Path.GetFullPath(outputPath);
            string dir = Path.GetDirectoryName(fullOutput);
            if (!string.IsNullOrWhiteSpace(dir))
                Directory.CreateDirectory(dir);

            var options = new BuildPlayerOptions
            {
                scenes = GetEnabledScenes(),
                target = target,
                locationPathName = fullOutput,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new Exception(
                    $"Build failed for {target}: {report.summary.result} " +
                    $"(totalErrors={report.summary.totalErrors}, totalWarnings={report.summary.totalWarnings}). " +
                    "If errors mention UnityEditor, ensure editor-only tools live in an asmdef with includePlatforms: Editor only.");
            }

            UnityEngine.Debug.Log($"[SteamReadyBuildPipeline] Build succeeded: {target} -> {fullOutput}");
        }

        private static string[] GetEnabledScenes()
        {
            return EditorBuildSettings.scenes
                .Where(scene => scene.enabled)
                .Select(scene => scene.path)
                .ToArray();
        }
    }
}
