using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Hero
{
    /// <summary>Active hero + unlock state + gacha (HS2). Does not replace frozen <see cref="HeroRosterSystem"/>.</summary>
    public sealed class HeroUnlockStateSystem : MonoBehaviour
    {
        public static HeroUnlockStateSystem Instance { get; private set; }

        public event Action<string> OnHeroUnlocked;
        public event Action<string> OnActiveHeroChanged;

        private readonly HashSet<string> unlockedHeroIds = new HashSet<string>(StringComparer.Ordinal);
        private string activeHeroId = HeroProgressionRules.MerchantHeroId;

        private void Awake()
        {
            RegisterInstance();
        }

        private void OnEnable()
        {
            RegisterInstance();
        }

        private void RegisterInstance()
        {
            if (Instance != null && Instance != this)
            {
                return;
            }

            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public string ActiveHeroId => activeHeroId;

        public IReadOnlyCollection<string> UnlockedHeroIds => unlockedHeroIds;

        public void ResetRuntimeForTests()
        {
            RegisterInstance();
            unlockedHeroIds.Clear();
            ApplyDefaultNewGameState();
        }

        public static void ClearInstanceForTests()
        {
            Instance = null;
        }

        public void ApplyDefaultNewGameState()
        {
            RegisterInstance();
            unlockedHeroIds.Clear();
            UnlockHeroInternal(HeroProgressionRules.MerchantHeroId, notify: false);
            activeHeroId = HeroProgressionRules.MerchantHeroId;
        }

        public bool IsUnlocked(string heroId)
        {
            return !string.IsNullOrWhiteSpace(heroId) && unlockedHeroIds.Contains(heroId.Trim());
        }

        public bool SetActiveHero(string heroId)
        {
            if (string.IsNullOrWhiteSpace(heroId) || !IsUnlocked(heroId))
            {
                return false;
            }

            string id = heroId.Trim();
            var roster = HeroProgressionDataCatalog.HeroRoster?.heroes;
            if (roster == null || !Array.Exists(roster, h => h != null && h.id == id)) return false;
            if (activeHeroId == id)
            {
                return true;
            }

            activeHeroId = id;
            OnActiveHeroChanged?.Invoke(activeHeroId);
            return true;
        }

        public bool UnlockHero(string heroId)
        {
            if (string.IsNullOrWhiteSpace(heroId))
            {
                return false;
            }

            string id = heroId.Trim();
            var roster = HeroProgressionDataCatalog.HeroRoster?.heroes;
            if (roster == null || !Array.Exists(roster, h => h != null && h.id == id)) return false;
            if (unlockedHeroIds.Contains(id))
            {
                return false;
            }

            UnlockHeroInternal(id, notify: true);
            return true;
        }

        /// <summary>BossHeart gacha — returns locked hero id or null.</summary>
        public string RollBossHeartGacha(System.Random rng = null)
        {
            HeroRosterRootJson roster = HeroProgressionDataCatalog.HeroRoster;
            if (roster?.heroes == null)
            {
                return null;
            }

            rng ??= new System.Random();
            return HeroGachaRules.RollLockedHeroId(rng, roster.heroes, unlockedHeroIds,
                FantasyMerchant.City.ResearchBuildingRules.RareHeroWeightNow());
        }

        public void ApplyUnlockedHeroIds(IEnumerable<string> heroIds, string activeId)
        {
            unlockedHeroIds.Clear();
            if (heroIds != null)
            {
                foreach (string id in heroIds)
                {
                    if (!string.IsNullOrWhiteSpace(id))
                    {
                        unlockedHeroIds.Add(id.Trim());
                    }
                }
            }

            // A missing active id must not discard the rest of the saved roster.
            unlockedHeroIds.Add(HeroProgressionRules.MerchantHeroId);
            activeHeroId = HeroProgressionRules.MerchantHeroId;
            if (!string.IsNullOrWhiteSpace(activeId) && unlockedHeroIds.Contains(activeId.Trim()))
            {
                var roster = HeroProgressionDataCatalog.HeroRoster?.heroes;
                if (roster != null && Array.Exists(roster, h => h != null && h.id == activeId.Trim()))
                    activeHeroId = activeId.Trim();
            }
        }

        public string[] CaptureUnlockedHeroIds()
        {
            var list = new string[unlockedHeroIds.Count];
            unlockedHeroIds.CopyTo(list);
            return list;
        }

        private void UnlockHeroInternal(string heroId, bool notify)
        {
            unlockedHeroIds.Add(heroId);
            if (notify)
            {
                OnHeroUnlocked?.Invoke(heroId);
            }
        }
    }
}
