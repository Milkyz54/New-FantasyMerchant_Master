using UnityEngine;

namespace FantasyMerchant.Combat.BossRaid
{
    public class CityDefenseSystem : MonoBehaviour
    {
        [SerializeField] private FantasyMerchant.City.CityBuildingSystem cityBuildingSystem;
        [SerializeField] private int baseDurabilityDamage = 10;

        private void Awake()
        {
            if (cityBuildingSystem == null)
            {
                cityBuildingSystem = FindAnyObjectByType<FantasyMerchant.City.CityBuildingSystem>();
            }
        }

        public void DamageBuilding(GameObject building)
        {
            if (building == null)
            {
                return;
            }

            float defenseMultiplier = cityBuildingSystem != null ? cityBuildingSystem.GetDefenseMultiplier() : 1f;
            int finalDamage = Mathf.Max(1, Mathf.RoundToInt(baseDurabilityDamage / Mathf.Max(0.1f, defenseMultiplier)));
            cityBuildingSystem?.MarkBuildingDamaged(building.name);
            Debug.Log($"[CityDefense] Damaged building: {building.name} for {finalDamage}");
        }

        public void RepairBuilding(GameObject building)
        {
            if (building == null)
            {
                return;
            }

            cityBuildingSystem?.RepairDamagedBuilding(building.name);
            Debug.Log($"[CityDefense] Repaired building: {building.name}");
        }
    }
}
