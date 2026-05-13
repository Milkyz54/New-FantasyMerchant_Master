using FantasyMerchant.City;
using UnityEngine;

namespace FantasyMerchant.Combat.BossRaid
{
    public class CityDefenseSystem : MonoBehaviour
    {
        [SerializeField] private CityBuildingSystem cityBuildingSystem;
        [SerializeField] private int baseDurabilityDamage = 10;

        public void DamageBuilding(GameObject building)
        {
            DamageBuilding(building, out _);
        }

        private void EnsureCityBuildingSystem()
        {
            if (cityBuildingSystem == null)
            {
                cityBuildingSystem = FindFirstObjectByType<CityBuildingSystem>();
            }
        }

        public void DamageBuilding(GameObject building, out bool cityStructureDestroyed)
        {
            cityStructureDestroyed = false;
            EnsureCityBuildingSystem();
            if (building == null || cityBuildingSystem == null)
            {
                return;
            }

            CityBuilding cityBuilding = building.GetComponent<CityBuilding>();
            string buildingId = cityBuilding != null ? cityBuilding.BuildingId : building.name;
            if (string.IsNullOrWhiteSpace(buildingId))
            {
                buildingId = building.name;
            }

            float defenseMultiplier = cityBuildingSystem.GetDefenseMultiplier();
            int finalDamage = Mathf.Max(1, Mathf.RoundToInt(baseDurabilityDamage / Mathf.Max(0.1f, defenseMultiplier)));
            cityBuildingSystem.ApplyRaidDamage(buildingId, finalDamage, out cityStructureDestroyed);
            int cur = cityBuildingSystem.GetRaidDurability(buildingId, out int max);
            Debug.Log($"[CityDefense] {buildingId} took {finalDamage} siege damage. Durability {cur}/{max}. Ruined={cityStructureDestroyed}");
        }

        public void RepairBuilding(GameObject building)
        {
            if (building == null)
            {
                return;
            }

            CityBuilding cityBuilding = building.GetComponent<CityBuilding>();
            string buildingId = cityBuilding != null ? cityBuilding.BuildingId : building.name;
            cityBuildingSystem?.RepairDamagedBuilding(buildingId);
            Debug.Log($"[CityDefense] Repaired building: {buildingId}");
        }
    }
}
