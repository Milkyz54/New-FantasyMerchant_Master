using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    /// <summary>Disables stray <see cref="DungeonGate"/> objects outside ForestZone.</summary>
    public static class DungeonGateSceneSuppressBridge
    {
        private static bool s_hooked;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            if (s_hooked)
            {
                return;
            }

            s_hooked = true;
            SceneManager.sceneLoaded += OnSceneLoaded;
            Apply(SceneManager.GetActiveScene());
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            Apply(scene);

            // GameBootstrapper lays its zones on the same signal; when it hears it later than this, its gate would stay.
            SceneDeferredInvoke.NextFrame(() => Apply(SceneManager.GetActiveScene()));
        }

        private static void Apply(Scene scene)
        {
            if (!scene.IsValid() || DungeonGateSceneRules.IsDungeonEntryAllowedInScene(scene.name))
            {
                return;
            }

            DungeonGate[] gates = Object.FindObjectsByType<DungeonGate>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < gates.Length; i++)
            {
                DungeonGate gate = gates[i];
                if (gate == null)
                {
                    continue;
                }

                Collider2D col = gate.GetComponent<Collider2D>();
                if (col != null)
                {
                    col.enabled = false;
                }

                gate.gameObject.SetActive(false);
            }
        }
    }
}
