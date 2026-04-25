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
    }
}
