using UnityEngine;

namespace FantasyMerchant.Combat.BossRaid
{
    [CreateAssetMenu(menuName = "FantasyMerchant/BossRaid/RaidWaveData")]
    public class RaidWaveData : ScriptableObject
    {
        [SerializeField] private string bossId;
        [SerializeField] private int raidHour = 10;
        [SerializeField] private float warningSeconds = 60f;
        [SerializeField] private int goldReward = 100;
        [SerializeField] private RaidBossEnemy bossPrefab;

        public string BossId => bossId;
        public int RaidHour => raidHour;
        public float WarningSeconds => warningSeconds;
        public int GoldReward => goldReward;
        public RaidBossEnemy BossPrefab => bossPrefab;
    }
}
