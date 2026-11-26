using System;
using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.Hero
{
    public class HeroRosterSystem : MonoBehaviour
    {
        [SerializeField] private List<HeroData> starterHeroes = new List<HeroData>();
        [SerializeField, Min(1)] private int switchCooldownDays = 1;
        [SerializeField] private HeroSpecializationBalanceTable specializationBalance;
        [SerializeField] private CityFinanceSystem cityFinance;
        [SerializeField] private LedgerSystem ledgerSystem;
        [SerializeField] private FatigueSystem fatigueSystem;
        [SerializeField] private DailyCycleSystem dailyCycle;
        [SerializeField, Min(0f)] private float fatigueCostPerSwap = 10f;
        [SerializeField, Min(0f)] private float fatigueCostCityAssign = 5f;
        private readonly List<HeroInstanceState> heroes = new List<HeroInstanceState>();
        private string activeDungeonHeroId;
        private int nextAllowedSwitchDay;

        public event Action<string> OnDungeonHeroChanged;
        public IReadOnlyList<HeroInstanceState> Heroes => heroes;
        public string ActiveDungeonHeroId => activeDungeonHeroId;

        public void Initialize()
        {
            specializationBalance?.Initialize();
            heroes.Clear();
            nextAllowedSwitchDay = 0;
            for (int i = 0; i < starterHeroes.Count; i++)
            {
                HeroData data = starterHeroes[i];
                if (data == null || string.IsNullOrWhiteSpace(data.HeroId))
                {
                    continue;
                }

                var state = new HeroInstanceState(data.HeroId, data.Grade)
                {
                    specialization = data.Specialization
                };
                heroes.Add(state);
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

            if (GetCurrentDay() < nextAllowedSwitchDay)
            {
                return false;
            }

            if (IsHeroLaborStrikeActive())
            {
                return false;
            }

            if (fatigueSystem != null && !fatigueSystem.TrySpendStamina(fatigueCostPerSwap))
            {
                return false;
            }

            activeDungeonHeroId = hero.heroId;
            nextAllowedSwitchDay = GetCurrentDay() + Mathf.Max(1, switchCooldownDays);
            OnDungeonHeroChanged?.Invoke(activeDungeonHeroId);
            return true;
        }

        public float GetRemainingSwitchCooldownSeconds()
        {
            int remainingDays = GetRemainingSwitchCooldownDays();
            return remainingDays <= 0 ? 0f : remainingDays * 86400f;
        }

        public int GetRemainingSwitchCooldownDays()
        {
            return Mathf.Max(0, nextAllowedSwitchDay - GetCurrentDay());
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

            if (assigned && fatigueSystem != null && !fatigueSystem.TrySpendStamina(fatigueCostCityAssign))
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
            return RerollHeroGrade(heroId, seed, 1);
        }

        /// <summary>V9 §26 H5 — reroll with the Boss Heart tier's weights (Fixed_Hero_Grade_Rolls.csv); seed is supplied by the caller.</summary>
        public bool RerollHeroGrade(string heroId, int seed, int heartTier)
        {
            HeroInstanceState hero = FindHero(heroId);
            if (hero == null)
            {
                return false;
            }

            int finalSeed = unchecked(seed + (hero.level * 7919));
            var random = new System.Random(finalSeed);
            hero.grade = HeroGradeRollTable.Pick(heartTier, random);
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
            bool delinquentBlocked = cityFinance != null && cityFinance.IsActionBlocked;
            bool balanceBlocked = ledgerSystem != null && ledgerSystem.IsBalanceNegativeOrBlocked;
            return delinquentBlocked || balanceBlocked;
        }

        private int GetCurrentDay()
        {
            return dailyCycle != null ? dailyCycle.TotalDaysElapsed : 0;
        }

        /// <summary>Save/load only: day index used for hero switch cooldown (not gameplay).</summary>
        public int GetNextAllowedSwitchDayForSave()
        {
            return nextAllowedSwitchDay;
        }

        public HeroRosterSnapshot[] BuildHeroRosterSnapshotsForSave()
        {
            var list = new List<HeroRosterSnapshot>(heroes.Count);
            for (int i = 0; i < heroes.Count; i++)
            {
                HeroInstanceState h = heroes[i];
                if (h == null || string.IsNullOrWhiteSpace(h.heroId))
                {
                    continue;
                }

                list.Add(new HeroRosterSnapshot
                {
                    heroId = h.heroId.Trim(),
                    heroGrade = (int)h.grade,
                    level = Mathf.Max(1, h.level),
                    assignedToCityDefense = h.assignedToCityDefense,
                    specialization = (int)h.specialization
                });
            }

            return list.ToArray();
        }

        /// <summary>Save/load only: replaces roster and active hero without fatigue/cooldown/strike checks.</summary>
        public void RestoreFromSave(HeroRosterSnapshot[] snapshots, string activeHeroId, int nextSwitchDay)
        {
            heroes.Clear();
            if (snapshots != null)
            {
                for (int i = 0; i < snapshots.Length; i++)
                {
                    HeroRosterSnapshot s = snapshots[i];
                    if (s == null || string.IsNullOrWhiteSpace(s.heroId))
                    {
                        continue;
                    }

                    var grade = (HeroGrade)Mathf.Clamp(s.heroGrade, (int)HeroGrade.C, (int)HeroGrade.S);
                    var spec = (HeroSpecialization)Mathf.Clamp(
                        s.specialization,
                        (int)HeroSpecialization.None,
                        (int)HeroSpecialization.Trader);
                    var state = new HeroInstanceState(s.heroId.Trim(), grade)
                    {
                        level = Mathf.Max(1, s.level),
                        assignedToCityDefense = s.assignedToCityDefense,
                        specialization = spec
                    };
                    heroes.Add(state);
                }
            }

            if (heroes.Count == 0)
            {
                heroes.Add(new HeroInstanceState("HERO_FALLBACK", HeroGrade.C));
            }

            string active = string.IsNullOrWhiteSpace(activeHeroId) ? null : activeHeroId.Trim();
            if (active == null || FindHero(active) == null)
            {
                active = heroes[0].heroId;
            }

            activeDungeonHeroId = active;
            nextAllowedSwitchDay = Mathf.Max(0, nextSwitchDay);
            OnDungeonHeroChanged?.Invoke(activeDungeonHeroId);
        }
    }
}
