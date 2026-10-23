using System;
using FantasyMerchant.NPC;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    /// <summary>Spawns shop doors on CityIndoor that warp into ShopInterior_* scenes.</summary>
    public static class CityIndoorShopDoorBootstrap
    {
        private static bool s_sceneHooked;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void InstallSceneHook()
        {
            if (s_sceneHooked)
            {
                return;
            }

            s_sceneHooked = true;
            SceneManager.sceneLoaded += OnSceneLoaded;
            TryEnsureDoors(SceneManager.GetActiveScene());
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            TryEnsureDoors(scene);
            if (string.Equals(scene.name, CityNavContext.CityIndoorSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                SceneDeferredInvoke.NextFrame(() =>
                {
                    Scene active = SceneManager.GetActiveScene();
                    if (active.IsValid()
                        && string.Equals(active.name, CityNavContext.CityIndoorSceneName, System.StringComparison.OrdinalIgnoreCase))
                    {
                        TryEnsureDoors(active);
                    }
                });
            }
        }

        private static void TryEnsureDoors(Scene scene)
        {
            if (!ShopInteriorRegistry.UseInteriorShops)
            {
                return;
            }

            if (!scene.IsValid()
                || !string.Equals(scene.name, CityNavContext.CityIndoorSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            HideLegacyStreetShops(scene);
            CityIndoorShopLegacySuppressBridge.Suppress(scene);

            System.Collections.Generic.IReadOnlyList<ShopInteriorDef> interiors = ShopInteriorRegistry.Interiors;
            for (int i = 0; i < interiors.Count; i++)
            {
                EnsureDoor(scene, interiors[i]);
            }

            CityIndoorShopDoorLayoutBridge.ApplyLayout(scene);
            SceneDeferredInvoke.NextFrame(() =>
            {
                CityIndoorShopLegacySuppressBridge.Suppress(scene);
                CityIndoorShopDoorLayoutBridge.ApplyLayout(scene);
            });
        }

        private static void HideLegacyStreetShops(Scene scene)
        {
            string[] hide =
            {
                "ShopArea_Seed",
                "ShopArea_Livestock",
                "ShopArea_Material",
                "ShopArea_Building",
                "ShopArea_Amusement",
                "WeddingShopNpc_World",
                "ConstructionShopNpc_World"
            };

            for (int i = 0; i < hide.Length; i++)
            {
                SetInactiveInScene(scene, hide[i]);
            }

            string[] relationshipRow =
            {
                "puri_npc", "niko_npc", "marisa_npc", "marin_npc", "namisa_npc",
                "ayumi_npc", "astra_npc", "rawin_npc", "set_npc", "mawinie_npc"
            };

            for (int n = 0; n < relationshipRow.Length; n++)
            {
                SetInactiveInScene(scene, relationshipRow[n]);
            }

            // Any legacy street stall still active would beat ShopInteriorDoor (priority 55 vs 12) and open
            // the wrong in-place panel next to the door. Deactivate every NpcShopMerchantNpc under ShopArea_*.
            DisableLegacyStreetShopNpcMerchants(scene);
        }

        private static void DisableLegacyStreetShopNpcMerchants(Scene scene)
        {
            if (!scene.IsValid())
            {
                return;
            }

            GameObject[] roots = scene.GetRootGameObjects();
            for (int r = 0; r < roots.Length; r++)
            {
                NpcShopMerchantNpc[] npcs = roots[r].GetComponentsInChildren<NpcShopMerchantNpc>(true);
                for (int i = 0; i < npcs.Length; i++)
                {
                    NpcShopMerchantNpc npc = npcs[i];
                    if (npc == null)
                    {
                        continue;
                    }

                    Transform t = npc.transform;
                    while (t != null)
                    {
                        if (t.name.StartsWith("ShopArea_", StringComparison.OrdinalIgnoreCase))
                        {
                            t.gameObject.SetActive(false);
                            break;
                        }

                        t = t.parent;
                    }
                }
            }
        }

        private static void EnsureDoor(Scene scene, ShopInteriorDef def)
        {
            if (HasNamedObjectInScene(scene, def.DoorName))
            {
                return;
            }

            GameObject door = new GameObject(def.DoorName);
            SceneManager.MoveGameObjectToScene(door, scene);
            door.transform.position = def.DoorPositionOnCityIndoor;
            door.transform.localScale = new Vector3(2.2f, 1.8f, 1f);

            SpriteRenderer sr = door.AddComponent<SpriteRenderer>();
            Texture2D tex = Texture2D.whiteTexture;

            // Pixels-per-unit is the texture width so the doorway fills its own 2.2 x 1.8 scale. The old
            // fixed 64 drew this 4x4 texture at 0.14 x 0.11 world — a speck the player could not see,
            // wrapped in a 2 x 1.6 interact trigger they could not find.
            sr.sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), tex.width);
            sr.color = new Color(0.35f, 0.55f, 0.85f, 0.9f);
            sr.sortingOrder = 5;

            BoxCollider2D col = door.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(2f, 1.6f);

            ShopInteriorDoor portal = door.AddComponent<ShopInteriorDoor>();
            portal.Configure(def.SceneName, def.PlayerSpawn);
        }

        private static void SetInactiveInScene(Scene scene, string objectName)
        {
            GameObject[] roots = scene.GetRootGameObjects();
            for (int r = 0; r < roots.Length; r++)
            {
                SetInactiveRecursive(roots[r], objectName);
            }
        }

        private static void SetInactiveRecursive(GameObject go, string objectName)
        {
            if (go == null)
            {
                return;
            }

            if (string.Equals(go.name, objectName, System.StringComparison.Ordinal))
            {
                go.SetActive(false);
            }

            Transform t = go.transform;
            for (int i = 0; i < t.childCount; i++)
            {
                SetInactiveRecursive(t.GetChild(i).gameObject, objectName);
            }
        }

        private static bool HasNamedObjectInScene(Scene scene, string objectName)
        {
            GameObject[] roots = scene.GetRootGameObjects();
            for (int r = 0; r < roots.Length; r++)
            {
                if (HasNamedRecursive(roots[r], objectName))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool HasNamedRecursive(GameObject go, string objectName)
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
                if (HasNamedRecursive(t.GetChild(i).gameObject, objectName))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
