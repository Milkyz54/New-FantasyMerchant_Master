using FantasyMerchant.Hero;
using UnityEngine;

namespace FantasyMerchant.Combat.BossHeart
{
    public class BossHeartDropCalculator : MonoBehaviour
    {
        [SerializeField] private float pityPerFail = 0.02f;
        [SerializeField] private float radarBonus = 0.05f;
        [SerializeField] private float maxDropRate = 0.95f;

        public float ComputeFinalRate(float baseRate, int pityStacks, DropContext context)
        {
            float rate = Mathf.Clamp01(baseRate);
            rate += pityStacks * pityPerFail;

            if (context != null)
            {
                rate += GradeBonus(context.EffectiveGrade);
                if (context.HasRadarItem)
                {
                    rate += radarBonus;
                }
            }

            return Mathf.Clamp(rate, 0f, maxDropRate);
        }

        public bool Roll(float finalRate)
        {
            return Random.value <= Mathf.Clamp01(finalRate);
        }

        private static float GradeBonus(HeroGrade grade)
        {
            return grade switch
            {
                HeroGrade.S => 0.10f,
                HeroGrade.A => 0.06f,
                HeroGrade.B => 0.03f,
                _ => 0f
            };
        }
    }
}
