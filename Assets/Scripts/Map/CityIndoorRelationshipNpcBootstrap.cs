using FantasyMerchant.NPC;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    /// <summary>
    /// Spawns relationship NPCs (gift + talk targets) inside CityIndoor when that scene loads.
    /// Data lives in NPCData.json — this only creates scene presence (sprite, trigger, GiftInteraction).
    /// </summary>
    public static class CityIndoorRelationshipNpcBootstrap
    {
        private static bool s_sceneHooked;

        private readonly struct NpcSpawnDef
        {
            public readonly string Id;
            public readonly Color Color;
            public readonly Vector3 Position;

            public NpcSpawnDef(string id, Color color, Vector3 position)
            {
                Id = id;
                Color = color;
                Position = position;
            }
        }

        private static readonly NpcSpawnDef[] RelationshipNpcs =
        {
            new NpcSpawnDef("puri", new Color(1f, 0.26f, 0.71f, 1f), new Vector3(-12f, 0f, 0f)),
            new NpcSpawnDef("niko", new Color(0.45f, 0.62f, 0.88f, 1f), new Vector3(-9f, 0f, 0f)),
            new NpcSpawnDef("marisa", new Color(0.62f, 0.38f, 0.82f, 1f), new Vector3(-6f, 0f, 0f)),
            new NpcSpawnDef("marin", new Color(0.95f, 0.55f, 0.22f, 1f), new Vector3(-3f, 0f, 0f)),
            new NpcSpawnDef("namisa", new Color(0.98f, 0.72f, 0.58f, 1f), new Vector3(0f, 0f, 0f)),
            new NpcSpawnDef("ayumi", new Color(1f, 0.78f, 0.86f, 1f), new Vector3(3f, 0f, 0f)),
            new NpcSpawnDef("astra", new Color(0.88f, 0.62f, 0.18f, 1f), new Vector3(6f, 0f, 0f)),
            new NpcSpawnDef("rawin", new Color(1f, 0.82f, 0.35f, 1f), new Vector3(9f, 0f, 0f)),
            new NpcSpawnDef("set", new Color(0.35f, 0.78f, 0.92f, 1f), new Vector3(12f, 0f, 0f)),
            new NpcSpawnDef("mawinie", new Color(0.28f, 0.72f, 0.58f, 1f), new Vector3(15f, 0f, 0f)),
        };

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void InstallSceneHook()
        {
            if (s_sceneHooked)
            {
                return;
            }

            s_sceneHooked = true;
            SceneManager.sceneLoaded += OnSceneLoaded;
            TryEnsureNpcs(SceneManager.GetActiveScene());
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            TryEnsureNpcs(scene);
            if (string.Equals(scene.name, CityNavContext.CityIndoorSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                SceneDeferredInvoke.NextFrame(() =>
                {
                    Scene active = SceneManager.GetActiveScene();
                    if (active.IsValid()
                        && string.Equals(active.name, CityNavContext.CityIndoorSceneName, System.StringComparison.OrdinalIgnoreCase))
                    {
                        TryEnsureNpcs(active);
                    }
                });
            }
        }

        private static void TryEnsureNpcs(Scene scene)
        {
            if (ShopInteriorRegistry.UseInteriorShops)
            {
                return;
            }

            if (!scene.IsValid()
                || !string.Equals(scene.name, CityNavContext.CityIndoorSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            for (int i = 0; i < RelationshipNpcs.Length; i++)
            {
                EnsureRelationshipNpc(scene, RelationshipNpcs[i]);
            }
        }

        private static void EnsureRelationshipNpc(Scene scene, NpcSpawnDef def)
        {
            string objectName = def.Id + "_npc";
            if (HasNamedObjectInScene(scene, objectName))
            {
                return;
            }

            GameObject go = new GameObject(objectName);
            SceneManager.MoveGameObjectToScene(go, scene);
            go.transform.position = def.Position;
            go.transform.localScale = new Vector3(2.5f, 2.5f, 1f);

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            Texture2D tex = Texture2D.whiteTexture;
            sr.sprite = Sprite.Create(
                tex,
                new Rect(0f, 0f, tex.width, tex.height),
                new Vector2(0.5f, 0.5f),
                64f);
            sr.color = def.Color;
            sr.sortingOrder = 6;

            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(2f, 2f);

            GiftInteraction gift = go.AddComponent<GiftInteraction>();
            gift.Configure(def.Id);
        }

        private static bool HasNamedObjectInScene(Scene scene, string objectName)
        {
            if (!scene.IsValid())
            {
                return false;
            }

            GameObject[] roots = scene.GetRootGameObjects();
            for (int r = 0; r < roots.Length; r++)
            {
                if (HasNamedChildRecursive(roots[r], objectName))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool HasNamedChildRecursive(GameObject go, string objectName)
        {
            if (go == null)
            {
                return false;
            }

            if (string.Equals(go.name, objectName, System.StringComparison.Ordinal))
            {
                return true;
            }

            Transform t = go.transform;
            for (int i = 0; i < t.childCount; i++)
            {
                if (HasNamedChildRecursive(t.GetChild(i).gameObject, objectName))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
