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
        [SerializeField] private HeroSpecialization specialization = HeroSpecialization.None;
        [SerializeField] private int basePower = 10;
        [SerializeField] private int baseDefense = 5;
        [SerializeField] private float maxStamina = 100f;
        [SerializeField] private float startingFatigue;

        public string HeroId => heroId;
        public HeroGrade Grade => grade;
        public HeroSpecialization Specialization => specialization;
        public int BasePower => basePower;
        public int BaseDefense => baseDefense;
        public float MaxStamina => maxStamina;
        public float StartingFatigue => Mathf.Max(0f, startingFatigue);
    }
}
