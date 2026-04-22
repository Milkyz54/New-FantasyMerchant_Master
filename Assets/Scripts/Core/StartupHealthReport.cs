using System.Collections.Generic;
using System.Text;
using UnityEngine;

public static class StartupHealthReport
{
    public static bool Run()
    {
        var checks = new List<(string name, bool ok)>
        {
            ("CSVLoader", CSVLoader.Instance != null),
            ("GlobalDataLibrary", GlobalDataLibrary.Instance != null),
            ("Inventory", Inventory.Instance != null),
            ("GameTimeManager", GameTimeManager.Instance != null),
            ("EconomicLedger", EconomicLedger.Instance != null),
            ("DynamicMarket", DynamicMarket.Instance != null),
            ("DailyCycleManager", DailyCycleManager.Instance != null),
            ("HeroManager", HeroManager.Instance != null),
            ("DungeonManager", DungeonManager.Instance != null),
            ("BossInvasionManager", BossInvasionManager.Instance != null),
            ("LoginManager", LoginManager.Instance != null),
            ("SaveManager", SaveManager.Instance != null),
            ("GameSessionManager", GameSessionManager.Instance != null),
            ("PresentationProfile", PresentationProfileRuntime.Current != null),
        };

        bool allOk = true;
        var sb = new StringBuilder();
        sb.AppendLine("[StartupHealth] ---- Startup Health Check ----");

        foreach (var check in checks)
        {
            if (!check.ok) allOk = false;
            sb.AppendLine($"[StartupHealth] {(check.ok ? "PASS" : "FAIL")} {check.name}");
        }

        sb.AppendLine($"[StartupHealth] RESULT: {(allOk ? "PASS" : "FAIL")}");
        if (!PresentationProfileRuntime.HasSavedProfile())
            sb.AppendLine("[StartupHealth] INFO: Using runtime fallback presentation profile (import Asset Store packs and create Resources/Config profile when ready).");

        if (PresentationProfileRuntime.Current != null && PresentationProfileRuntime.Current.logMissingPresentationAssets)
        {
            PresentationProfileRuntime.ValidateOptionalAssetPaths(out string presentationReport);
            sb.AppendLine(presentationReport);
        }
        sb.AppendLine("[StartupHealth] --------------------------------");

        if (allOk) Debug.Log(sb.ToString());
        else Debug.LogError(sb.ToString());

        return allOk;
    }
}
