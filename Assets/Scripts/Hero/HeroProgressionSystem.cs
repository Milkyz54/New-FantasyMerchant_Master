using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Hero
{
    /// <summary>Per-hero total EXP and level (Lv.1–20). HS2 — separate from frozen roster.</summary>
    public sealed class HeroProgressionSystem : MonoBehaviour
    {
        public static HeroProgressionSystem Instance { get; private set; }

        public event Action<string, int, int> OnExpChanged;
        public event Action<string, int> OnHeroLevelUp;

        private readonly Dictionary<string, int> heroTotalExp = new Dictionary<string, int>(StringComparer.Ordinal);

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

        public void ResetRuntimeForTests()
        {
            heroTotalExp.Clear();
        }

        public static void ClearInstanceForTests()
        {
            Instance = null;
        }

        public void SetTotalExp(string heroId, int totalExp)
        {
            if (string.IsNullOrWhiteSpace(heroId))
            {
                return;
            }

            string id = heroId.Trim();
            int clamped = Mathf.Max(0, totalExp);
            int oldLevel = GetLevel(id);
            heroTotalExp[id] = clamped;
            int newLevel = GetLevel(id);
            OnExpChanged?.Invoke(id, clamped, newLevel);
            if (newLevel > oldLevel)
            {
                OnHeroLevelUp?.Invoke(id, newLevel);
            }
        }

        public int GetTotalExp(string heroId)
        {
            if (string.IsNullOrWhiteSpace(heroId))
            {
                return 0;
            }

            return heroTotalExp.TryGetValue(heroId.Trim(), out int exp) ? exp : 0;
        }

        public int GetLevel(string heroId)
        {
            return HeroProgressionRules.GetLevelFromTotalExp(GetTotalExp(heroId));
        }

        public int GetExpToNextLevel(string heroId)
        {
            return HeroProgressionRules.GetExpToNextLevel(GetTotalExp(heroId));
        }

        public int GetMaxStamina(string heroId)
        {
            return HeroProgressionRules.GetMaxStaminaForTotalExp(GetTotalExp(heroId));
        }

        public void AddExp(string heroId, int amount)
        {
            if (amount <= 0 || string.IsNullOrWhiteSpace(heroId))
            {
                return;
            }

            string id = heroId.Trim();
            int before = GetTotalExp(id);
            SetTotalExp(id, before + amount);
        }

        public IReadOnlyList<HeroExpSaveRow> CaptureExpRows()
        {
            var rows = new List<HeroExpSaveRow>(heroTotalExp.Count);
            foreach (KeyValuePair<string, int> pair in heroTotalExp)
            {
                rows.Add(new HeroExpSaveRow { heroId = pair.Key, totalExp = pair.Value });
            }

            return rows;
        }

        public void ApplyExpRows(IEnumerable<HeroExpSaveRow> rows)
        {
            heroTotalExp.Clear();
            if (rows == null)
            {
                return;
            }

            foreach (HeroExpSaveRow row in rows)
            {
                if (string.IsNullOrWhiteSpace(row.heroId))
                {
                    continue;
                }

                heroTotalExp[row.heroId.Trim()] = Mathf.Max(0, row.totalExp);
            }
        }

        [Serializable]
        public struct HeroExpSaveRow
        {
            public string heroId;
            public int totalExp;
        }
    }
}
