using FantasyMerchant.City;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    /// <summary>Tags commerce raid targets with stable building ids for durability UI.</summary>
    public static class CityIndoorRaidBuildingBootstrap
    {
        private const string MarketHallId = "CITY_MARKET_HALL";
        private static bool s_hooked;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            if (s_hooked)
            {
                return;
            }

            s_hooked = true;
            SceneManager.sceneLoaded += (_, __) => TryTag(SceneManager.GetActiveScene());
            TryTag(SceneManager.GetActiveScene());
        }

        private static void TryTag(Scene scene)
        {
            if (!scene.IsValid()
                || !string.Equals(scene.name, CityNavContext.CityIndoorSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            SceneDeferredInvoke.NextFrame(() => TagMarketHall(scene));
        }

        private static void TagMarketHall(Scene scene)
        {
            GameObject[] roots = scene.GetRootGameObjects();
            for (int r = 0; r < roots.Length; r++)
            {
                Transform[] all = roots[r].GetComponentsInChildren<Transform>(true);
                for (int i = 0; i < all.Length; i++)
                {
                    if (!string.Equals(all[i].name, "CityMarketHall", System.StringComparison.Ordinal))
                    {
                        continue;
                    }

                    RestoreWalkableCollider(all[i]);

                    CityBuilding cb = all[i].GetComponent<CityBuilding>();
                    if (cb != null)
                    {
                        cb.SetBuildingIdForRuntime(MarketHallId);
                    }

                    CityBuildingClickTarget click = all[i].GetComponent<CityBuildingClickTarget>();
                    if (click == null)
                    {
                        click = all[i].gameObject.AddComponent<CityBuildingClickTarget>();
                    }

                    click.Configure(MarketHallId);
                    RemoveLegacyBlockingColliders(all[i]);
                }
            }
        }

        private static void RestoreWalkableCollider(Transform hall)
        {
            BoxCollider2D col = hall.GetComponent<BoxCollider2D>();
            if (col != null)
            {
                col.isTrigger = true;
            }
        }

        private static void RemoveLegacyBlockingColliders(Transform hall)
        {
            Transform block = hall.Find("DurabilityClickCollider");
            if (block != null)
            {
                Object.Destroy(block.gameObject);
            }
        }
    }
}
