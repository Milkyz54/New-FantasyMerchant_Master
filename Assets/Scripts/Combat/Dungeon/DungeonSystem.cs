using FantasyMerchant.Economy;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Combat.Dungeon
{
    public class DungeonSystem : MonoBehaviour
    {
        [SerializeField] private int currentFloor = 1;
        [SerializeField] private MonsterSpawner spawner;
        [SerializeField] private LedgerSystem ledger;
        [SerializeField] private int clearRewardGold = 100;
        [SerializeField] private string returnSceneName = "Main";

        public int CurrentFloor => currentFloor;

        public void Initialize()
        {
            if (spawner != null)
            {
                spawner.OnMonsterDefeated -= HandleMonsterDefeated;
                spawner.OnMonsterDefeated += HandleMonsterDefeated;
                spawner.SpawnAll();
            }
        }

        public void SetFloor(int floor)
        {
            currentFloor = Mathf.Max(1, floor);
        }

        private void HandleMonsterDefeated(SimpleEnemy _)
        {
            if (spawner != null && spawner.ActiveMonsterCount > 0)
            {
                return;
            }

            ledger?.RecordIncome("DungeonClear", clearRewardGold);
            SceneManager.LoadScene(returnSceneName);
        }
    }
}
