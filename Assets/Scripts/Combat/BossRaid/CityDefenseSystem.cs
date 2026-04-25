using UnityEngine;

namespace FantasyMerchant.Combat.BossRaid
{
    public class CityDefenseSystem : MonoBehaviour
    {
        public void DamageBuilding(GameObject building)
        {
            Debug.Log($"[CityDefense] Damaged building: {building.name}");
        }

        public void RepairBuilding(GameObject building)
        {
            Debug.Log($"[CityDefense] Repaired building: {building.name}");
        }
    }
}
