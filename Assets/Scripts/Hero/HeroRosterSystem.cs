using System;
using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.Economy;
using UnityEngine;

namespace FantasyMerchant.Hero
{
    public class HeroRosterSystem : MonoBehaviour
    {
        [SerializeField] private List<HeroData> starterHeroes = new List<HeroData>();
        [SerializeField] private float switchCooldownSeconds = 600f;
        [SerializeField] private HeroSpecializationBalanceTable specializationBalance;
        [SerializeField] private CityFinanceSystem cityFinance;
        private readonly List<HeroInstanceState> heroes = new List<HeroInstanceState>();
        private string activeDungeonHeroId;
        private float nextAllowedSwitchTime;

        public event Action<string> OnDungeonHeroChanged;
        public IReadOnlyList<HeroInstanceState> Heroes => heroes;
        public string ActiveDungeonHeroId => activeDungeonHeroId;

        public void Initialize()
        {
            if (specializationBalance == null)
            {
                specializationBalance = FindAnyObjectByType<HeroSpecializationBalanceTable>();
            }
            if (cityFinance == null)
            {
                cityFinance = FindAnyObjectByType<CityFinanceSystem>();
            }

            specializationBalance?.Initialize();
            heroes.Clear();
            nextAllowedSwitchTime = 0f;
            for (int i = 0; i < starterHeroes.Count; i++)
            {
                HeroData data = starterHeroes[i];
                if (data == null || string.IsNullOrWhiteSpace(data.HeroId))
                {
                    continue;
                }

                heroes.Add(new HeroInstanceState(data.HeroId, data.Grade));
            }

            if (heroes.Count > 0)
            {
                activeDungeonHeroId = heroes[0].heroId;
            }
            else
            {
                // Runtime-safe fallback for scenes that forgot to assign starter heroes.
                heroes.Add(new HeroInstanceState("HERO_FALLBACK", HeroGrade.C));
                activeDungeonHeroId = "HERO_FALLBACK";
            }
        }

        public bool ContainsHero(string heroId)
        {
            return FindHero(heroId) != null;
        }

        public bool SetActiveDungeonHero(string heroId)
        {
            HeroInstanceState hero = FindHero(heroId);
            if (hero == null)
            {
                return false;
            }

            if (activeDungeonHeroId == hero.heroId)
            {
                return true;
            }

            if (Time.unscaledTime < nextAllowedSwitchTime)
            {
                return false;
            }

            if (IsHeroLaborStrikeActive())
            {
                return false;
            }

            activeDungeonHeroId = hero.heroId;
            nextAllowedSwitchTime = Time.unscaledTime + Mathf.Max(0f, switchCooldownSeconds);
            OnDungeonHeroChanged?.Invoke(activeDungeonHeroId);
            return true;
        }

        public float GetRemainingSwitchCooldownSeconds()
        {
            return Mathf.Max(0f, nextAllowedSwitchTime - Time.unscaledTime);
        }

        public bool AssignHeroToCityDefense(string heroId, bool assigned)
        {
            HeroInstanceState hero = FindHero(heroId);
            if (hero == null)
            {
                return false;
            }

            if (assigned && IsHeroLaborStrikeActive())
            {
                return false;
            }

            hero.assignedToCityDefense = assigned;
            return true;
        }

        public IReadOnlyList<HeroInstanceState> GetCityDefenseHeroes()
        {
            return heroes.Where(h => h.assignedToCityDefense).ToList();
        }

        public bool UpgradeHeroGrade(string heroId, HeroGrade targetGrade)
        {
            HeroInstanceState hero = FindHero(heroId);
            if (hero == null)
            {
                return false;
            }

            if (hero.grade >= targetGrade)
            {
                return true;
            }

            hero.grade = targetGrade;
            return true;
        }

        public bool RerollHeroGrade(string heroId, int seed)
        {
            HeroInstanceState hero = FindHero(heroId);
            if (hero == null)
            {
                return false;
            }

            int finalSeed = unchecked(seed + (hero.level * 7919));
            var random = new System.Random(finalSeed);
            int roll = random.Next(0, 100);
            hero.grade = roll switch
            {
                < 45 => HeroGrade.C,
                < 75 => HeroGrade.B,
                < 95 => HeroGrade.A,
                _ => HeroGrade.S
            };
            return true;
        }

        public bool SetHeroSpecialization(string heroId, HeroSpecialization specialization)
        {
            HeroInstanceState hero = FindHero(heroId);
            if (hero == null)
            {
                return false;
            }

            hero.specialization = specialization;
            return true;
        }

        public float GetActiveHeroCombatMultiplier()
        {
            HeroInstanceState hero = FindHero(activeDungeonHeroId);
            if (hero == null || specializationBalance == null)
            {
                return 1f;
            }

            return specializationBalance.GetCombatMultiplier(hero.specialization);
        }

        public float GetActiveHeroResourceCostMultiplier()
        {
            HeroInstanceState hero = FindHero(activeDungeonHeroId);
            if (hero == null || specializationBalance == null)
            {
                return 1f;
            }

            return specializationBalance.GetResourceCostMultiplier(hero.specialization);
        }

        public float GetActiveHeroMarketProfitMultiplier()
        {
            HeroInstanceState hero = FindHero(activeDungeonHeroId);
            if (hero == null || specializationBalance == null)
            {
                return 1f;
            }

            return specializationBalance.GetMarketProfitMultiplier(hero.specialization);
        }

        public bool TryGetHeroGrade(string heroId, out HeroGrade grade)
        {
            HeroInstanceState hero = FindHero(heroId);
            if (hero == null)
            {
                grade = HeroGrade.C;
                return false;
            }

            grade = hero.grade;
            return true;
        }

        public float GetCombatMultiplierForSpecialization(HeroSpecialization specialization)
        {
            return specializationBalance != null ? specializationBalance.GetCombatMultiplier(specialization) : 1f;
        }

        public float GetResourceCostMultiplierForSpecialization(HeroSpecialization specialization)
        {
            return specializationBalance != null ? specializationBalance.GetResourceCostMultiplier(specialization) : 1f;
        }

        public float GetMarketProfitMultiplierForSpecialization(HeroSpecialization specialization)
        {
            return specializationBalance != null ? specializationBalance.GetMarketProfitMultiplier(specialization) : 1f;
        }

        private HeroInstanceState FindHero(string heroId)
        {
            if (string.IsNullOrWhiteSpace(heroId))
            {
                return null;
            }

            return heroes.Find(h => h.heroId == heroId);
        }

        private bool IsHeroLaborStrikeActive()
        {
            return cityFinance != null && cityFinance.DelinquentDays > 5;
        }
    }
}
