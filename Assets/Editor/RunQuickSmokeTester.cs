using UnityEditor;
using UnityEngine;

public static class RunQuickSmokeTester
{
    [MenuItem("Tools/Run Quick Smoke Tester")]
    public static void Run()
    {
        var tester = GameObject.FindObjectOfType<QuickSmokeTester>();
        if (tester == null)
        {
            Debug.LogWarning("QuickSmokeTester not found in scene. Please add the QuickSmokeTester MonoBehaviour to a GameObject in the open scene.");
            return;
        }
        tester.RunSmokeTests();
        Debug.Log("Quick smoke tests invoked.");
    }
}
