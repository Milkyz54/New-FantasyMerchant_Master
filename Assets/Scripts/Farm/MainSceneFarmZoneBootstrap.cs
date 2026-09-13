using FantasyMerchant.Map;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Farm
{
    /// <summary>
    /// Expands <c>FarmZone</c> to cover all of Main at runtime so MapZoneManager treats the whole map as farm
    /// (Stardew-style). Does not modify GameBootstrapper or scene assets.
    /// </summary>
    public static class MainSceneFarmZoneBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AfterSceneLoad()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
            TryApply(SceneManager.GetActiveScene());
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            TryApply(scene);
        }

        internal static void TryApply(Scene scene)
        {
            if (!scene.IsValid() || !MainFarmPlayAreaRules.IsMainFarmPlayArea(scene.name))
            {
                return;
            }

            GameObject zone = GameObject.Find(MainSceneFarmZoneLayoutRules.FarmZoneObjectName);
            if (zone == null)
            {
                zone = new GameObject(MainSceneFarmZoneLayoutRules.FarmZoneObjectName);
                SceneManager.MoveGameObjectToScene(zone, scene);
            }

            BoxCollider2D collider = zone.GetComponent<BoxCollider2D>();
            if (collider == null)
            {
                collider = zone.AddComponent<BoxCollider2D>();
            }

            MainSceneFarmZoneLayoutRules.ApplyFullMainPlayArea(collider);

            ZoneTrigger trigger = zone.GetComponent<ZoneTrigger>();
            if (trigger == null)
            {
                trigger = zone.AddComponent<ZoneTrigger>();
            }

            trigger.Configure(ZoneType.Farm, MapZoneManager.Instance);
        }
    }
}
