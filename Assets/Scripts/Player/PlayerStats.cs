using UnityEngine;

namespace FantasyMerchant.Player
{
    public class PlayerStats : MonoBehaviour
    {
        [SerializeField] private int level = 1;
        [SerializeField] private float maxHp = 100f;
        [SerializeField] private float maxStamina = 100f;
        [SerializeField] private float attack = 10f;
        [SerializeField] private string playerHeroId = "HERO_FALLBACK";
        [SerializeField, Min(1f)] private float bossHeartAttackMultiplier = 1f;
        [SerializeField] private float currentHp = 100f;
        [SerializeField] private float currentStamina = 100f;

        public int Level => Mathf.Max(1, level);
        public float MaxHp => maxHp;
        public float MaxStamina => maxStamina;
        public float Attack => attack * bossHeartAttackMultiplier;
        public string PlayerHeroId => playerHeroId;
        public float CurrentHp => Mathf.Clamp(currentHp, 0f, maxHp);
        public float CurrentStamina => Mathf.Clamp(currentStamina, 0f, maxStamina);

        private void Awake()
        {
            currentHp = Mathf.Clamp(currentHp, 0f, maxHp);
            currentStamina = Mathf.Clamp(currentStamina, 0f, maxStamina);
        }

        public void SetPlayerHeroId(string heroId)
        {
            if (string.IsNullOrWhiteSpace(heroId))
            {
                return;
            }

            playerHeroId = heroId.Trim();
        }

        public FantasyMerchant.Hero.HeroGrade GradeFromLevel()
        {
            if (Level >= 40)
            {
                return FantasyMerchant.Hero.HeroGrade.S;
            }

            if (Level >= 25)
            {
                return FantasyMerchant.Hero.HeroGrade.A;
            }

            if (Level >= 10)
            {
                return FantasyMerchant.Hero.HeroGrade.B;
            }

            return FantasyMerchant.Hero.HeroGrade.C;
        }

        public void ApplyBossHeartPowerBoostPercent(int bonusPercent)
        {
            float clamped = Mathf.Max(0f, bonusPercent);
            bossHeartAttackMultiplier = Mathf.Max(1f, 1f + (clamped / 100f));
        }

        public void RestoreHpPercent(float percent)
        {
            float clamped = Mathf.Clamp01(percent);
            currentHp = Mathf.Clamp(currentHp + (maxHp * clamped), 0f, maxHp);
        }

        public void RestoreStaminaPercent(float percent)
        {
            float clamped = Mathf.Clamp01(percent);
            currentStamina = Mathf.Clamp(currentStamina + (maxStamina * clamped), 0f, maxStamina);
        }
    }
}
