using UnityEngine;

namespace FantasyMerchant.Combat.BossHeart
{
    [CreateAssetMenu(menuName = "FantasyMerchant/BossHeart/BossHeartData")]
    public class BossHeartData : ScriptableObject
    {
        [SerializeField] private string heartId;
        [SerializeField] private float baseDropRate = 0.05f;
        [SerializeField] private int goldReward;

        public string HeartId => heartId;
        public float BaseDropRate => Mathf.Clamp01(baseDropRate);
        public int GoldReward => Mathf.Max(0, goldReward);
    }
}
