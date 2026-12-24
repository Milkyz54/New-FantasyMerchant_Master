using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.NPC;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    /// <summary>Ensures CityIndoor shop areas and exit exist when the scene shell loads.</summary>
    public static class CityIndoorSceneBootstrap
    {
        private static bool s_applied;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AfterSceneLoad()
        {
            Scene active = SceneManager.GetActiveScene();
            if (!string.Equals(active.name, CityNavContext.CityIndoorSceneName, System.StringComparison.OrdinalIgnoreCase))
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
            GameObject exit = GameObject.Find("BarnExitDoor");
            if (exit != null)
            {
                exit.SetActive(false);
            }

            GameObject barnRoot = GameObject.Find("BarnRoot");
            if (barnRoot != null)
            {
                barnRoot.name = "CityIndoorRoot";
            }
        }

        internal static void EnsureLayout()
        {
            EnsureInteractionManager();
            GameObject root = GameObject.Find("CityIndoorRoot") ?? new GameObject("CityIndoorRoot");
            EnsureGround(root.transform, "CityFloor", Vector3.zero, new Vector3(24f, 14f, 1f),
                new Color(0.45f, 0.42f, 0.38f, 1f));

            if (!ShopInteriorRegistry.UseInteriorShops)
            {
                EnsureShop("ShopArea_Seed", new Vector3(-6f, 2f, 0f), NpcMerchantShopKind.SeedShop, root.transform);
                EnsureShop("ShopArea_Livestock", new Vector3(-2f, 2f, 0f), NpcMerchantShopKind.LivestockShop, root.transform);
                EnsureShop("ShopArea_Material", new Vector3(2f, 2f, 0f), NpcMerchantShopKind.MaterialShop, root.transform);
                EnsureShop("ShopArea_Building", new Vector3(6f, 2f, 0f), NpcMerchantShopKind.BuildingShop, root.transform);

                GameObject amusement = EnsureObject("ShopArea_Amusement", new Vector3(0f, -3f, 0f),
                    new Color(0.9f, 0.5f, 0.2f, 1f), 4, new Vector3(3f, 2f, 1f));
                amusement.transform.SetParent(root.transform, false);
            }

            GameObject exit = EnsureObject("CityExitDoor", CityIndoorCommercialZoneLayoutRules.CityExitDoorLocal,
                new Color(0.55f, 0.35f, 0.2f, 1f), 5, new Vector3(3f, 1.5f, 1f));
            exit.transform.SetParent(root.transform, false);
            EnsureTriggerCollider(exit);
            if (exit.GetComponent<CityExitPortal>() == null)
            {
                exit.AddComponent<CityExitPortal>();
            }
        }

        private static void EnsureShop(string name, Vector3 localPos, NpcMerchantShopKind kind, Transform parent)
        {
            GameObject area = EnsureObject(name, parent.position + localPos, new Color(0.35f, 0.55f, 0.85f, 1f), 4,
                new Vector3(2.5f, 2f, 1f));
            area.transform.SetParent(parent, false);
            area.transform.localPosition = localPos;
            EnsureTriggerCollider(area);
            NpcShopMerchantNpc merchant = area.GetComponent<NpcShopMerchantNpc>();
            if (merchant == null)
            {
                merchant = area.AddComponent<NpcShopMerchantNpc>();
            }

            merchant.Configure(kind);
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
    }
}
