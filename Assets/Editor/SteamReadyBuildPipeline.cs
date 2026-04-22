using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;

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

        if (!scenes.Any(scene => scene.EndsWith("SampleScene.unity", StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("SampleScene is not part of enabled build scenes.");

        if (PlayerSettings.companyName == "DefaultCompany")
            throw new InvalidOperationException("PlayerSettings.companyName must be production-ready.");

        if (PlayerSettings.applicationIdentifier == "com.DefaultCompany.2D-URP")
            throw new InvalidOperationException("applicationIdentifier is still template value.");

        UnityEngine.Debug.Log("[SteamReadyBuildPipeline] Build gate validation passed.");
    }

    static void RunBuild(BuildTarget target, string outputPath)
    {
        ValidateBuildGate();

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
            throw new Exception($"Build failed for {target}: {report.summary.result}");

        UnityEngine.Debug.Log($"[SteamReadyBuildPipeline] Build succeeded: {target} -> {fullOutput}");
    }

    static string[] GetEnabledScenes()
    {
        return EditorBuildSettings.scenes
            .Where(scene => scene.enabled)
            .Select(scene => scene.path)
            .ToArray();
    }
}
