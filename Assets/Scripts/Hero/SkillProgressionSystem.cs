using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Hero
{
    /// <summary>Per-hero farming/fishing skill EXP (active hero earns in HS8b). HS6b — storage + events for detail panel.</summary>
    public sealed class SkillProgressionSystem : MonoBehaviour
    {
        public static SkillProgressionSystem Instance { get; private set; }

        public event Action<string, SkillTrack, int> OnSkillLevelUp;
        public event Action<string, SkillTrack, int, int> OnSkillExpChanged;

        private readonly Dictionary<string, int> farmingTotalExp = new Dictionary<string, int>(StringComparer.Ordinal);
        private readonly Dictionary<string, int> fishingTotalExp = new Dictionary<string, int>(StringComparer.Ordinal);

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

        public static void ClearInstanceForTests()
        {
            Instance = null;
        }

        public void ResetRuntimeForTests()
        {
            farmingTotalExp.Clear();
            fishingTotalExp.Clear();
        }

        public void RegisterInstanceForEditModeTests()
        {
            Instance = this;
            ResetRuntimeForTests();
        }

        public int GetFarmingTotalExp(string heroId) => GetTrackTotalExp(heroId, SkillTrack.Farming);

        public int GetFishingTotalExp(string heroId) => GetTrackTotalExp(heroId, SkillTrack.Fishing);

        public int GetFarmingLevel(string heroId) =>
            SkillProgressionRules.GetLevel(SkillTrack.Farming, GetFarmingTotalExp(heroId));

        public int GetFishingLevel(string heroId) =>
            SkillProgressionRules.GetLevel(SkillTrack.Fishing, GetFishingTotalExp(heroId));

        public void SetFarmingTotalExp(string heroId, int totalExp) =>
            SetTrackTotalExp(heroId, SkillTrack.Farming, totalExp);

        public void SetFishingTotalExp(string heroId, int totalExp) =>
            SetTrackTotalExp(heroId, SkillTrack.Fishing, totalExp);

        public void AddFarmingExp(string heroId, int amount) => AddTrackExp(heroId, amount, SkillTrack.Farming);

        public void AddFishingExp(string heroId, int amount) => AddTrackExp(heroId, amount, SkillTrack.Fishing);

        public IReadOnlyList<SkillExpSaveRow> CaptureFarmingRows() => CaptureRows(farmingTotalExp);

        public IReadOnlyList<SkillExpSaveRow> CaptureFishingRows() => CaptureRows(fishingTotalExp);

        public void ApplyFarmingRows(IEnumerable<SkillExpSaveRow> rows) => ApplyRows(farmingTotalExp, rows);

        public void ApplyFishingRows(IEnumerable<SkillExpSaveRow> rows) => ApplyRows(fishingTotalExp, rows);

        private int GetTrackTotalExp(string heroId, SkillTrack track)
        {
            if (string.IsNullOrWhiteSpace(heroId))
            {
                return 0;
            }

            string id = heroId.Trim();
            Dictionary<string, int> map = track == SkillTrack.Fishing ? fishingTotalExp : farmingTotalExp;
            return map.TryGetValue(id, out int exp) ? exp : 0;
        }

        private void AddTrackExp(string heroId, int amount, SkillTrack track)
        {
            if (amount <= 0 || string.IsNullOrWhiteSpace(heroId))
            {
                return;
            }

            SetTrackTotalExp(heroId, track, GetTrackTotalExp(heroId, track) + amount);
        }

        private void SetTrackTotalExp(string heroId, SkillTrack track, int totalExp)
        {
            if (string.IsNullOrWhiteSpace(heroId))
            {
                return;
            }

            string id = heroId.Trim();
            Dictionary<string, int> map = track == SkillTrack.Fishing ? fishingTotalExp : farmingTotalExp;
            int clamped = Mathf.Max(0, totalExp);
            int oldLevel = SkillProgressionRules.GetLevel(track, map.TryGetValue(id, out int before) ? before : 0);
            map[id] = clamped;
            int newLevel = SkillProgressionRules.GetLevel(track, clamped);
            OnSkillExpChanged?.Invoke(id, track, clamped, newLevel);
            if (newLevel > oldLevel)
            {
                OnSkillLevelUp?.Invoke(id, track, newLevel);
            }
        }

        private static IReadOnlyList<SkillExpSaveRow> CaptureRows(Dictionary<string, int> map)
        {
            var rows = new List<SkillExpSaveRow>(map.Count);
            foreach (KeyValuePair<string, int> pair in map)
            {
                rows.Add(new SkillExpSaveRow { heroId = pair.Key, totalExp = pair.Value });
            }

            return rows;
        }

        private static void ApplyRows(Dictionary<string, int> map, IEnumerable<SkillExpSaveRow> rows)
        {
            map.Clear();
            if (rows == null)
            {
                return;
            }

            foreach (SkillExpSaveRow row in rows)
            {
                if (row == null || string.IsNullOrWhiteSpace(row.heroId))
                {
                    continue;
                }

                map[row.heroId.Trim()] = Mathf.Max(0, row.totalExp);
            }
        }

        [Serializable]
        public sealed class SkillExpSaveRow
        {
            public string heroId;
            public int totalExp;
        }
    }
}
