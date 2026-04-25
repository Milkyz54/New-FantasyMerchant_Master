using System;
using UnityEngine;

namespace FantasyMerchant.Combat.BossRaid
{
    public class RaidBossEnemy : MonoBehaviour
    {
        public event Action OnDefeated;
        public event Action<GameObject> OnCityReached;

        public void Defeat()
        {
            OnDefeated?.Invoke();
        }

        public void ReachBuilding(GameObject building)
        {
            OnCityReached?.Invoke(building);
        }
    }
}
