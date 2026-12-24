using FantasyMerchant.City;
using FantasyMerchant.Combat.BossRaid;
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

            Transform commercialZone = CityIndoorCommercialZoneVisualBootstrap.EnsureZoneRoot(root);
            PlaceExit(root);
            EnsureCityZoneTrigger(root, commercialZone);
            EnsureRaidSpawnPoint(root);
            EnsureMarketHallTarget(root);
            BossRaidCommerceSpawnRetryBridge.OnCityIndoorReady();
            CityIndoorMainHubSpawnFinalizeBridge.ApplyAfterCommercialZoneIfPending();
        }

        // The scene keeps the way out where it once was, in the middle of the first small hall.
        private static void PlaceExit(Transform root)
        {
            GameObject exit = FindNamedChild(root, "CityExitDoor");
            if (exit != null)
            {
                exit.transform.localPosition = CityIndoorCommercialZoneLayoutRules.CityExitDoorLocal;
            }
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

        private static void EnsureCityZoneTrigger(Transform root, Transform commercialZone)
        {
            GameObject existing = FindNamedChild(root, "CityZone");
            if (existing != null)
            {
                Object.DestroyImmediate(existing);
            }

            GameObject zone = new GameObject("CityZone");
            zone.transform.SetParent(root, false);
            Vector3 center = commercialZone != null
                ? commercialZone.position
                : CityIndoorCommercialZoneLayoutRules.ZoneCenter;
            zone.transform.position = center;
            zone.transform.localScale = CityIndoorCommercialZoneLayoutRules.ZoneScale;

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
            spawn.transform.position = CityIndoorCommercialZoneLayoutRules.RaidSpawnWorld;
        }

        /// <summary>Width and depth of the market hall's walls, from its foot upwards.</summary>
        public static readonly Vector2 MarketHallWalls = new(7.3f, 2.7f);

        private static void EnsureMarketHallTarget(Transform root)
        {
            GameObject existing = FindNamedChild(root, "CityMarketHall");
            if (existing != null)
            {
                Object.DestroyImmediate(existing);
            }

            GameObject hall = new GameObject("CityMarketHall");
            hall.transform.SetParent(root, false);
            hall.transform.position = CityIndoorCommercialZoneLayoutRules.MarketHallWorld;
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

            // The hall's own sprite is a speck; the walls are as wide as the hall that is drawn.
            var walls = new GameObject("MovementBlockCollider");
            walls.transform.SetParent(hall.transform, false);
            FantasyMerchant.World.WorldArt.Block(walls, MarketHallWalls, new Vector2(0f, MarketHallWalls.y * .5f - .1f));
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
