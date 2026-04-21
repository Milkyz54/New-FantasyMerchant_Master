using UnityEditor;
using UnityEngine;

public static class RunQuickSmokeTester
{
    [MenuItem("Tools/Run Quick Smoke Tester")]
    public static void Run()
    {
        QuickSmokeTester.RunSmokeTests();
        Debug.Log("Quick smoke tests invoked.");
    }
}
