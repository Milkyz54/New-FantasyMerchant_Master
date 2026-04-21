using UnityEngine;

public static class BootstrapAutoRunner
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void EnsureBootstrapperExists()
    {
        if (Object.FindAnyObjectByType<GameBootstrapper>() != null)
            return;

        var go = new GameObject("GameBootstrapper");
        Object.DontDestroyOnLoad(go);
        go.AddComponent<GameBootstrapper>();
    }
}
