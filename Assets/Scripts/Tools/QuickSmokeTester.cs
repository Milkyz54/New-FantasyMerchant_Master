using UnityEngine;

// Quick smoke tests for CSV parsing and JSON roundtrip. Runs at startup in development/editor.
public static class QuickSmokeTester
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    public static void RunSmokeTests()
    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        Debug.Log("[SmokeTest] Starting quick smoke tests...");
        TestCsvParsing();
        TestJsonRoundtrip();
        Debug.Log("[SmokeTest] Completed quick smoke tests.");
#endif
    }

    static void TestCsvParsing()
    {
        string csv = "id,name,desc\n1,\"Hello, \""""World\""\"\",\"A field with comma\"\n2,Simple,No quotes";
        var rows = CsvReflectionMapper.ParseText<SmokeCsvRow>(csv);
        Debug.Log($"[SmokeTest] CSV parsed rows={rows.Count}");
        foreach (var r in rows)
            Debug.Log($"[SmokeTest] row id={r.id} name={r.name} desc={r.desc}");
    }

    static void TestJsonRoundtrip()
    {
        var obj = new SmokeSave { saveVersion = SaveManager.CurrentSaveVersion, timestamp = System.DateTime.Now.ToString(), value = 42 };
        string json = JsonUtility.ToJson(obj);
        var parsed = JsonUtility.FromJson<SmokeSave>(json);
        Debug.Log($"[SmokeTest] JSON roundtrip ok: version={parsed.saveVersion} value={parsed.value}");
    }

    [System.Serializable]
    class SmokeCsvRow { public int id; public string name; public string desc; }
    [System.Serializable]
    class SmokeSave { public string saveVersion; public string timestamp; public int value; }
}
