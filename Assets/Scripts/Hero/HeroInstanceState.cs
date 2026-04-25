using System;

namespace FantasyMerchant.Hero
{
    [Serializable]
    public class HeroInstanceState
    {
        public string heroId;
        public HeroGrade grade;
        public int level = 1;
        public bool assignedToCityDefense;

        public HeroInstanceState(string id, HeroGrade initialGrade)
        {
            heroId = id;
            grade = initialGrade;
        }
    }
}
