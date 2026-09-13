using FantasyMerchant.City;
using FantasyMerchant.Combat.BossRaid;
using FantasyMerchant.Map;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.UI
{
    /// <summary>Bottom-left raid durability popup during commerce-zone boss sieges.</summary>
    public sealed class CityRaidDurabilityHudBridge : MonoBehaviour
    {
        private readonly List<(string buildingId, string label, int current, int max)> scratchRows =
            new List<(string, string, int, int)>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (Object.FindFirstObjectByType<CityRaidDurabilityHudBridge>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(CityRaidDurabilityHudBridge));
            Object.DontDestroyOnLoad(host);
            host.AddComponent<CityRaidDurabilityHudBridge>();
        }

        private void Update()
        {
            Scene active = SceneManager.GetActiveScene();
            BossRaidManager mgr = Object.FindFirstObjectByType<BossRaidManager>(FindObjectsInactive.Include);
            RaidBossEnemy boss = Object.FindFirstObjectByType<RaidBossEnemy>(FindObjectsInactive.Include);
            BossRaidManager.RaidState state = mgr != null ? mgr.State : BossRaidManager.RaidState.Idle;
            bool shouldShow = CityRaidDurabilityHudRules.ShouldShow(
                active.IsValid() ? active.name : string.Empty,
                state,
                boss != null);

            CityRaidDurabilityHudFactory.SetVisible(shouldShow);
            if (!shouldShow)
            {
                return;
            }

            CollectRows(scratchRows);
            CityRaidDurabilityHudFactory.Refresh(scratchRows);
        }

        private static void CollectRows(List<(string buildingId, string label, int current, int max)> rows)
        {
            rows.Clear();
            CityBuildingSystem citySystem = ResolveCityBuildingSystem();
            if (citySystem == null)
            {
                return;
            }

            var seen = new HashSet<string>();
            TryAddRow(rows, seen, citySystem, CityRaidDurabilityHudRules.DefaultCommerceTargetId);

            Scene cityIndoor = SceneManager.GetSceneByName(CityNavContext.CityIndoorSceneName);
            if (!cityIndoor.IsValid() || !cityIndoor.isLoaded)
            {
                return;
            }

            CityBuilding[] buildings = Object.FindObjectsByType<CityBuilding>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);
            for (int i = 0; i < buildings.Length; i++)
            {
                CityBuilding building = buildings[i];
                if (building == null || building.gameObject.scene != cityIndoor)
                {
                    continue;
                }

                string id = building.BuildingId;
                if (string.IsNullOrWhiteSpace(id))
                {
                    continue;
                }

                TryAddRow(rows, seen, citySystem, id);
            }
        }

        private static void TryAddRow(
            List<(string buildingId, string label, int current, int max)> rows,
            HashSet<string> seen,
            CityBuildingSystem citySystem,
            string buildingId)
        {
            if (citySystem == null || string.IsNullOrWhiteSpace(buildingId) || !seen.Add(buildingId))
            {
                return;
            }

            int cur = citySystem.GetRaidDurability(buildingId, out int max);
            string label = BuildingDataCatalog.GetBuildingDisplayName(buildingId);
            if (string.IsNullOrWhiteSpace(label))
            {
                label = buildingId;
            }

            rows.Add((buildingId, label, cur, max));
        }

        private static CityBuildingSystem ResolveCityBuildingSystem()
        {
            return CityRaidSystemsAuthority.ResolveCityBuildingSystem();
        }
    }
}
