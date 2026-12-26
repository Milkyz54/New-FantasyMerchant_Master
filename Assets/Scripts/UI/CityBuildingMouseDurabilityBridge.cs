using FantasyMerchant.City;
using FantasyMerchant.Map;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.UI
{
    /// <summary>Click city buildings in CityIndoor to show raid durability.</summary>
    public sealed class CityBuildingMouseDurabilityBridge : MonoBehaviour
    {
        private const string MarketHallId = "CITY_MARKET_HALL";
        private const float PickRadius = 2.5f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (Object.FindFirstObjectByType<CityBuildingMouseDurabilityBridge>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(CityBuildingMouseDurabilityBridge));
            Object.DontDestroyOnLoad(host);
            host.AddComponent<CityBuildingMouseDurabilityBridge>();
        }

        private void Update()
        {
            if (!Input.GetMouseButtonDown(0))
            {
                return;
            }

            Scene active = SceneManager.GetActiveScene();
            if (!active.IsValid()
                || !string.Equals(active.name, CityNavContext.CityIndoorSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            Camera cam = Camera.main;
            if (cam == null)
            {
                return;
            }

            Vector2 world = cam.ScreenToWorldPoint(Input.mousePosition);
            if (!TryResolveBuildingAt(world, out string buildingId, out string label))
            {
                return;
            }

            CityBuildingSystem citySystem = ResolveCityBuildingSystem();
            if (citySystem == null)
            {
                UIManager.Instance?.ShowGlobalStatus("City building system not ready.");
                return;
            }

            UIManager.Instance?.ShowGlobalStatus(Clicked(citySystem, buildingId, CityRaidDurabilityHudRules.Plain(label), Time.unscaledTime));
        }

        private const float ConfirmSeconds = 6f;
        private static string askedFor;
        private static float askedAt = -ConfirmSeconds;

        /// <summary>One click tells how the building is and what a repair costs; a second click soon after pays for it.</summary>
        public static string Clicked(CityBuildingSystem citySystem, string buildingId, string label, float now)
        {
            int cur = citySystem.GetRaidDurability(buildingId, out int max);
            bool confirmed = askedFor == buildingId && now - askedAt <= ConfirmSeconds;
            askedFor = null;
            if (!citySystem.TryGetTownRepairCost(buildingId, out int cost))
            {
                return $"{label} durability: {cur}/{max}";
            }

            if (Object.FindFirstObjectByType<Combat.BossRaid.RaidBossEnemy>() != null)
            {
                return $"{label} durability: {cur}/{max}. Drive the boss off before you repair it.";
            }

            if (!confirmed)
            {
                askedFor = buildingId;
                askedAt = now;
                return $"{label} is damaged ({cur}/{max}). Click again to repair it for {cost}G.";
            }

            return citySystem.TryRepairInTown(buildingId)
                ? $"{label} repaired for {cost}G."
                : $"Not enough gold: the repair costs {cost}G.";
        }

        private static bool TryResolveBuildingAt(Vector2 world, out string buildingId, out string label)
        {
            buildingId = string.Empty;
            label = string.Empty;

            Collider2D[] hits = Physics2D.OverlapPointAll(world);
            for (int i = 0; i < hits.Length; i++)
            {
                if (TryFromCollider(hits[i], out buildingId, out label))
                {
                    return true;
                }
            }

            Collider2D[] near = Physics2D.OverlapCircleAll(world, PickRadius);
            for (int i = 0; i < near.Length; i++)
            {
                if (TryFromCollider(near[i], out buildingId, out label))
                {
                    return true;
                }
            }

            GameObject hall = GameObject.Find("CityMarketHall");
            if (hall != null && IsNearTransform(hall.transform, world, PickRadius))
            {
                CityBuildingClickTarget marker = hall.GetComponent<CityBuildingClickTarget>();
                CityBuilding building = hall.GetComponent<CityBuilding>();
                buildingId = marker != null ? marker.BuildingId : MarketHallId;
                if (building != null && !string.IsNullOrWhiteSpace(building.BuildingId))
                {
                    buildingId = building.BuildingId;
                }

                label = BuildingDataCatalog.GetBuildingDisplayName(buildingId);
                if (string.IsNullOrWhiteSpace(label))
                {
                    label = hall.name;
                }

                return true;
            }

            return false;
        }

        private static bool TryFromCollider(Collider2D hit, out string buildingId, out string label)
        {
            buildingId = string.Empty;
            label = string.Empty;
            if (hit == null)
            {
                return false;
            }

            CityBuilding building = hit.GetComponent<CityBuilding>() ?? hit.GetComponentInParent<CityBuilding>();
            CityBuildingClickTarget clickTarget = hit.GetComponent<CityBuildingClickTarget>()
                ?? hit.GetComponentInParent<CityBuildingClickTarget>();
            if (building == null && clickTarget == null)
            {
                return false;
            }

            buildingId = clickTarget != null ? clickTarget.BuildingId : building.BuildingId;
            label = BuildingDataCatalog.GetBuildingDisplayName(buildingId);
            if (string.IsNullOrWhiteSpace(label))
            {
                label = building != null ? building.gameObject.name : clickTarget.gameObject.name;
            }

            return true;
        }

        private static bool IsNearTransform(Transform t, Vector2 world, float radius)
        {
            if (t == null)
            {
                return false;
            }

            SpriteRenderer sr = t.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                return sr.bounds.Contains(world) || Vector2.Distance(sr.bounds.ClosestPoint(world), world) <= radius;
            }

            return Vector2.Distance(t.position, world) <= radius;
        }

        private static CityBuildingSystem ResolveCityBuildingSystem()
        {
            CityBuildingSystem[] systems = Object.FindObjectsByType<CityBuildingSystem>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);
            return systems.Length > 0 ? systems[0] : null;
        }
    }
}
