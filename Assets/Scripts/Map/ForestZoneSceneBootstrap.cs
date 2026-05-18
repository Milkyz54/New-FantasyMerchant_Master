using FantasyMerchant.Core;
using FantasyMerchant.NPC;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    /// <summary>Ensures ForestZone layout exists when the scene has only a minimal shell (Player + camera).</summary>
    public static class ForestZoneSceneBootstrap
    {
        private static bool s_applied;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AfterSceneLoad()
        {
            Scene active = SceneManager.GetActiveScene();
            if (!string.Equals(active.name, ForestNavContext.ForestSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                s_applied = false;
                return;
            }

            if (s_applied)
            {
                return;
            }

            s_applied = true;
            DisableBarnShellObjects();
            EnsureLayout();
        }

        private static void DisableBarnShellObjects()
        {
            SetInactive("BarnExitDoor");
            SetInactive("BarnInteriorController");
            GameObject barnRoot = GameObject.Find("BarnRoot");
            if (barnRoot != null)
            {
                barnRoot.name = "ForestRoot";
            }
        }

        private static void SetInactive(string objectName)
        {
            GameObject go = GameObject.Find(objectName);
            if (go != null)
            {
                go.SetActive(false);
            }
        }

        internal static void EnsureLayout()
        {
            GameObject root = GameObject.Find("ForestRoot") ?? new GameObject("ForestRoot");
            EnsureGround(root.transform, "ForestTrail", Vector3.zero, new Vector3(28f, 6f, 1f),
                new Color(0.2f, 0.55f, 0.25f, 1f));
            EnsurePortal<ForestExitPortal>("ForestExitPortal", new Vector3(-12f, 0f, 0f),
                new Vector3(2f, 2f, 1f), new Color(0.4f, 0.7f, 0.4f, 1f), root.transform);

            GameObject water = EnsureObject("WaterZone", new Vector3(0f, 0f, 0f), new Color(0f, 0.75f, 0.9f, 1f), 1,
                new Vector3(4f, 2f, 1f));
            water.transform.SetParent(root.transform, false);
            EnsureKappaPlaceholder(water.transform.position + new Vector3(1.1f, 0f, 0f));

            GameObject gate = EnsureObject("DungeonGate", new Vector3(12f, 0f, 0f), Color.red, 2, new Vector3(2f, 2f, 1f));
            gate.transform.SetParent(root.transform, false);
            EnsureTriggerCollider(gate);
            if (gate.GetComponent<DungeonGate>() == null)
            {
                gate.AddComponent<DungeonGate>();
            }

            ZoneTrigger zoneTrigger = gate.GetComponent<ZoneTrigger>();
            if (zoneTrigger == null)
            {
                zoneTrigger = gate.AddComponent<ZoneTrigger>();
            }

            zoneTrigger.Configure(ZoneType.DungeonEntrance, MapZoneManager.Instance);
        }

        private static void EnsurePortal<T>(string name, Vector3 position, Vector3 scale, Color color, Transform parent)
            where T : Component
        {
            GameObject go = EnsureObject(name, position, color, 5, scale);
            go.transform.SetParent(parent, false);
            EnsureTriggerCollider(go);
            if (go.GetComponent<T>() == null)
            {
                go.AddComponent<T>();
            }
        }

        private static void EnsureGround(Transform parent, string name, Vector3 localPos, Vector3 scale, Color color)
        {
            Transform existing = parent.Find(name);
            GameObject floor = existing != null ? existing.gameObject : new GameObject(name);
            floor.transform.SetParent(parent, false);
            floor.transform.localPosition = localPos;
            floor.transform.localScale = scale;
            SpriteRenderer sr = floor.GetComponent<SpriteRenderer>() ?? floor.AddComponent<SpriteRenderer>();
            sr.color = color;
            sr.sortingOrder = 0;
        }

        private static void EnsureKappaPlaceholder(Vector3 position)
        {
            GameObject go = GameObject.Find("KappaNpcPlaceholder") ?? new GameObject("KappaNpcPlaceholder");
            go.transform.position = position;
            EnsureTriggerCollider(go);
            if (go.GetComponent<KappaNpc>() == null)
            {
                go.AddComponent<KappaNpc>();
            }

            go.SetActive(false);
        }

        private static GameObject EnsureObject(string name, Vector3 position, Color color, int sortingOrder, Vector3 scale)
        {
            GameObject go = GameObject.Find(name) ?? new GameObject(name);
            go.transform.position = position;
            go.transform.localScale = scale;
            SpriteRenderer renderer = go.GetComponent<SpriteRenderer>() ?? go.AddComponent<SpriteRenderer>();
            renderer.color = color;
            renderer.sortingOrder = sortingOrder;
            return go;
        }

        private static void EnsureTriggerCollider(GameObject go)
        {
            BoxCollider2D col = go.GetComponent<BoxCollider2D>() ?? go.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
        }

        private static void EnsureInteractionManager()
        {
            if (InteractionManager.Instance != null)
            {
                return;
            }

            new GameObject("InteractionManager").AddComponent<InteractionManager>();
        }

        private static void EnsureMapZoneManager()
        {
            if (MapZoneManager.Instance != null)
            {
                return;
            }

            new GameObject("MapZoneManager").AddComponent<MapZoneManager>();
        }
    }
}
