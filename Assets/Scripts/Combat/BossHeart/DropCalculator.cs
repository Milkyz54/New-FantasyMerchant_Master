using UnityEngine;

namespace FantasyMerchant.Combat.BossHeart
{
    public class DropCalculator : MonoBehaviour
    {
        public bool RollDrop(float probability)
        {
            return Random.value <= Mathf.Clamp01(probability);
        }
    }
}
