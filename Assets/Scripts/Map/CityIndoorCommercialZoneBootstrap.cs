using FantasyMerchant.City;
using FantasyMerchant.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    /// <summary>Commercial / City Market Hall open zone inside CityIndoor (placement, raid spawn, sabotage targets).</summary>
    public static class CityIndoorCommercialZoneBootstrap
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
            TryEnsureZone(SceneManager.GetActiveScene());
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            TryEnsureZone(scene);
        }

        private static void TryEnsureZone(Scene scene)
        {
            if (!scene.IsValid()
                || !string.Equals(scene.name, CityNavContext.CityIndoorSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            EnsureMapZoneManager(scene);
            Transform root = FindRoot(scene, "CityIndoorRoot");
            if (root == null)
            {
                GameObject rootGo = new GameObject("CityIndoorRoot");
                SceneManager.MoveGameObjectToScene(rootGo, scene);
                root = rootGo.transform;
            }

            EnsureCommercialGround(root);
            EnsureCityZoneTrigger(root);
            EnsureRaidSpawnPoint(root);
            EnsureMarketHallTarget(root);
        }

        private static void EnsureMapZoneManager(Scene scene)
        {
            if (MapZoneManager.Instance != null)
            {
                return;
            }

            GameObject[] roots = scene.GetRootGameObjects();
            for (int r = 0; r < roots.Length; r++)
            {
                MapZoneManager mgr = roots[r].GetComponentInChildren<MapZoneManager>(true);
                if (mgr != null)
                {
                    return;
                }
            }

            GameObject managerGo = new GameObject("MapZoneManager");
            SceneManager.MoveGameObjectToScene(managerGo, scene);
            managerGo.AddComponent<MapZoneManager>();
        }

        private static void EnsureCommercialGround(Transform root)
        {
            GameObject existing = FindNamedChild(root, "CommercialZone");
            if (existing != null)
            {
                Object.DestroyImmediate(existing);
            }

            GameObject pad = new GameObject("CommercialZone");
            pad.transform.SetParent(root, false);
            pad.transform.localPosition = new Vector3(0f, -1.5f, 0f);
            pad.transform.localScale = new Vector3(14f, 5f, 1f);

            SpriteRenderer padRenderer = pad.AddComponent<SpriteRenderer>();
            padRenderer.color = new Color(0.55f, 0.52f, 0.48f, 1f);
            padRenderer.sortingOrder = 1;
        }

        private static void EnsureCityZoneTrigger(Transform root)
        {
            GameObject existing = FindNamedChild(root, "CityZone");
            if (existing != null)
            {
                Object.DestroyImmediate(existing);
            }

            GameObject zone = new GameObject("CityZone");
            zone.transform.SetParent(root, false);
            zone.transform.localPosition = new Vector3(0f, -1.5f, 0f);
            zone.transform.localScale = new Vector3(14f, 5f, 1f);

            SpriteRenderer sr = zone.AddComponent<SpriteRenderer>();
            sr.color = new Color(1f, 0.92f, 0.2f, 0.35f);
            sr.sortingOrder = 2;

            BoxCollider2D col = zone.AddComponent<BoxCollider2D>();
            col.isTrigger = true;

            ZoneTrigger trigger = zone.AddComponent<ZoneTrigger>();
            trigger.Configure(ZoneType.City, MapZoneManager.Instance);
        }

        private static void EnsureRaidSpawnPoint(Transform root)
        {
            GameObject existing = FindNamedChild(root, "RaidSpawnPoint");
            if (existing != null)
            {
                Object.DestroyImmediate(existing);
            }

            GameObject spawn = new GameObject("RaidSpawnPoint");
            spawn.transform.SetParent(root, false);
            spawn.transform.localPosition = new Vector3(8f, -1.5f, 0f);
        }

        private static void EnsureMarketHallTarget(Transform root)
        {
            GameObject existing = FindNamedChild(root, "CityMarketHall");
            if (existing != null)
            {
                Object.DestroyImmediate(existing);
            }

            GameObject hall = new GameObject("CityMarketHall");
            hall.transform.SetParent(root, false);
            hall.transform.localPosition = new Vector3(0f, -1.5f, 0f);
            hall.transform.localScale = new Vector3(2f, 2f, 1f);

            SpriteRenderer sr = hall.AddComponent<SpriteRenderer>();
            Texture2D hallTex = Texture2D.whiteTexture;
            sr.sprite = Sprite.Create(
                hallTex,
                new Rect(0f, 0f, hallTex.width, hallTex.height),
                new Vector2(0.5f, 0.5f),
                64f);
            sr.color = new Color(0.75f, 0.7f, 0.85f, 1f);
            sr.sortingOrder = 4;

            BoxCollider2D col = hall.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(1.5f, 1.5f);

            hall.AddComponent<CityBuilding>();
        }

        private static Transform FindRoot(Scene scene, string name)
        {
            GameObject[] roots = scene.GetRootGameObjects();
            for (int i = 0; i < roots.Length; i++)
            {
                if (string.Equals(roots[i].name, name, System.StringComparison.Ordinal))
                {
                    return roots[i].transform;
                }
            }

            return null;
        }

        private static GameObject FindNamedChild(Transform parent, string name)
        {
            if (parent == null)
            {
                return null;
            }

            Transform[] all = parent.GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < all.Length; i++)
            {
                if (string.Equals(all[i].name, name, System.StringComparison.Ordinal))
                {
                    return all[i].gameObject;
                }
            }

            return null;
        }
    }
}
