using System;

namespace FantasyMerchant.Hero
{
    public enum HeroSpecialization
    {
        None,
        Berserker,
        Guardian,
        Trader
    }

    [Serializable]
    public class HeroInstanceState
    {
        public string heroId;
        public HeroGrade grade;
        public int level = 1;
        public bool assignedToCityDefense;
        public HeroSpecialization specialization = HeroSpecialization.None;

        public HeroInstanceState(string id, HeroGrade initialGrade)
        {
            heroId = id;
            grade = initialGrade;
        }

        public float GetCombatMultiplier()
        {
            return specialization switch
            {
                HeroSpecialization.Berserker => 1.35f,
                HeroSpecialization.Guardian => 0.90f,
                HeroSpecialization.Trader => 0.75f,
                _ => 1f
            };
        }

        public float GetResourceCostMultiplier()
        {
            return specialization switch
            {
                HeroSpecialization.Berserker => 1.25f,
                _ => 1f
            };
        }

        public float GetMarketProfitMultiplier()
        {
            return specialization switch
            {
                HeroSpecialization.Trader => 1.20f,
                HeroSpecialization.Guardian => 0.90f,
                _ => 1f
            };
        }
    }
}
