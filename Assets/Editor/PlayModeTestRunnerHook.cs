using FantasyMerchant.Core;
using UnityEditor;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;

[InitializeOnLoad]
internal static class PlayModeTestRunnerHook
{
    static PlayModeTestRunnerHook()
    {
        ScriptableObject.CreateInstance<TestRunnerApi>().RegisterCallbacks(new Hook());
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
    }

    private static void OnPlayModeStateChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.EnteredEditMode)
        {
            EditorPrefs.DeleteKey(PlayModeTestRuntimeGuard.EditorPrefsKey);
        }
    }

    private sealed class Hook : ICallbacks
    {
        public void RunStarted(ITestAdaptor testsToRun)
        {
            if (ContainsPlayModeAssembly(testsToRun))
            {
                EditorPrefs.SetBool(PlayModeTestRuntimeGuard.EditorPrefsKey, true);
            }
        }

        public void RunFinished(ITestResultAdaptor result)
        {
            EditorPrefs.DeleteKey(PlayModeTestRuntimeGuard.EditorPrefsKey);
        }

        public void TestStarted(ITestAdaptor test)
        {
        }

        public void TestFinished(ITestResultAdaptor result)
        {
        }

        private static bool ContainsPlayModeAssembly(ITestAdaptor node)
        {
            if (node == null)
            {
                return false;
            }

            string assemblyName = node.TypeInfo?.Assembly?.GetName().Name;
            if (!string.IsNullOrEmpty(assemblyName)
                && assemblyName.IndexOf("Tests.PlayMode", System.StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return true;
            }

            if (!node.HasChildren)
            {
                return false;
            }

            foreach (ITestAdaptor child in node.Children)
            {
                if (ContainsPlayModeAssembly(child))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
