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

        public int Level => Mathf.Max(1, level);
        public float MaxHp => maxHp;
        public float MaxStamina => maxStamina;
        public float Attack => attack;
        public string PlayerHeroId => playerHeroId;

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
    }
}
