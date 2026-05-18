using FantasyMerchant.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    /// <summary>Creates commerce and forest warp gates on Main when not placed in the scene asset yet.</summary>
    public static class MainZoneWarpBootstrap
    {
        private static bool s_applied;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AfterSceneLoad()
        {
            Scene active = SceneManager.GetActiveScene();
            if (!string.Equals(active.name, CityNavContext.MainSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                s_applied = false;
                return;
            }

            if (s_applied)
            {
                return;
            }

            s_applied = true;
            EnsureLayout();
        }

        internal static void EnsureLayout()
        {
            EnsureWarpGate<CommerceHubWarp>("CommerceHubGate", new Vector3(8f, -2f, 0f),
                new Color(0.95f, 0.85f, 0.2f, 1f));
            EnsureWarpGate<ForestZoneWarp>("ForestZoneGate", new Vector3(-10f, 0f, 0f),
                new Color(0.15f, 0.5f, 0.2f, 1f));

            if (UnityEngine.Object.FindFirstObjectByType<InteractionManager>() == null)
            {
                new GameObject("InteractionManager").AddComponent<InteractionManager>();
            }
        }

        private static void EnsureWarpGate<T>(string name, Vector3 position, Color color) where T : Component
        {
            GameObject gate = GameObject.Find(name);
            if (gate == null)
            {
                gate = new GameObject(name);
                gate.transform.position = position;
                gate.transform.localScale = new Vector3(2.5f, 2f, 1f);
                SpriteRenderer sr = gate.AddComponent<SpriteRenderer>();
                sr.color = color;
                sr.sortingOrder = 6;
                BoxCollider2D col = gate.AddComponent<BoxCollider2D>();
                col.isTrigger = true;
                gate.AddComponent<T>();

                if (string.Equals(name, "CommerceHubGate", System.StringComparison.Ordinal))
                {
                    GameObject anchor = new GameObject("FestivalAnchor");
                    anchor.transform.SetParent(gate.transform, false);
                }
            }
            else if (gate.GetComponent<T>() == null)
            {
                gate.AddComponent<T>();
            }
        }
    }
}
