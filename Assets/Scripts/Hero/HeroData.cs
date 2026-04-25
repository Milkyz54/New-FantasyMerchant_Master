using UnityEngine;

namespace FantasyMerchant.Hero
{
    public enum HeroGrade
    {
        C,
        B,
        A,
        S
    }

    [CreateAssetMenu(menuName = "FantasyMerchant/Hero/HeroData")]
    public class HeroData : ScriptableObject
    {
        [SerializeField] private string heroId;
        [SerializeField] private HeroGrade grade = HeroGrade.C;
        [SerializeField] private int basePower = 10;

        public string HeroId => heroId;
        public HeroGrade Grade => grade;
        public int BasePower => basePower;
    }
}
