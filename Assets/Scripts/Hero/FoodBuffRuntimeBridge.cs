using System;
using System.Collections.Generic;
using FantasyMerchant.Player;
using UnityEngine;

namespace FantasyMerchant.Hero
{
    public enum FoodBuffStatKind
    {
        ATK,
        DEF,
        Speed,
        Crit,
        /// <summary>More room for stamina, in percent: a massage.</summary>
        Stamina,
        /// <summary>Stamina that comes back every minute, in points: coffee.</summary>
        Refresh
    }

    [Serializable]
    public class FoodBuffEffectEntryJson
    {
        public string stat;
        public int percent;
        public int durationSeconds;
    }

    [Serializable]
    public class FoodBuffItemEffectJson
    {
        public string itemId;
        public FoodBuffEffectEntryJson[] buffs;
    }

    [Serializable]
    public class FoodBuffEffectDataRootJson
    {
        public int schemaVersion;
        public FoodBuffItemEffectJson[] entries;
    }

    public struct FoodBuffActiveEntry
    {
        public FoodBuffStatKind Stat;
        public int Percent;
        public float ExpiresAt;
        /// <summary>It was given in a house of the town, not eaten out of the bag.</summary>
        public bool OfAHouse;
    }

    /// <summary>§FC-D — timed food buffs (stack across stats · refresh same stat).</summary>
    public static class FoodBuffRuntimeBridge
    {
        private const string ResourcePath = "Data/FoodCraftBuffEffectData";

        private static readonly Dictionary<string, FoodBuffItemEffectJson> ByItemId =
            new Dictionary<string, FoodBuffItemEffectJson>(StringComparer.OrdinalIgnoreCase);

        private static readonly Dictionary<FoodBuffStatKind, FoodBuffActiveEntry> Active =
            new Dictionary<FoodBuffStatKind, FoodBuffActiveEntry>();

        private static bool dataLoaded;

        public static event Action OnBuffsChanged;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureTickHost()
        {
            if (UnityEngine.Object.FindFirstObjectByType<FoodBuffRuntimeTickHost>() != null)
            {
                return;
            }

            GameObject host = new GameObject("__FoodBuffRuntimeTickHost");
            UnityEngine.Object.DontDestroyOnLoad(host);
            host.AddComponent<FoodBuffRuntimeTickHost>();
        }

        public static void EnsureDataLoaded()
        {
            if (dataLoaded)
            {
                return;
            }

            dataLoaded = true;
            ByItemId.Clear();
            TextAsset ta = Resources.Load<TextAsset>(ResourcePath);
            if (ta == null || string.IsNullOrWhiteSpace(ta.text))
            {
                return;
            }

            try
            {
                FoodBuffEffectDataRootJson root = JsonUtility.FromJson<FoodBuffEffectDataRootJson>(ta.text);
                if (root?.entries == null)
                {
                    return;
                }

                for (int i = 0; i < root.entries.Length; i++)
                {
                    FoodBuffItemEffectJson row = root.entries[i];
                    if (row != null && !string.IsNullOrWhiteSpace(row.itemId))
                    {
                        ByItemId[row.itemId.Trim()] = row;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[FoodBuffRuntimeBridge] Parse error: " + ex.Message);
            }
        }

        public static void ClearForTests()
        {
            Active.Clear();
            drops = 0;
            ByItemId.Clear();
            dataLoaded = false;
        }

        public static bool HasBuffData(string itemId)
        {
            EnsureDataLoaded();
            return !string.IsNullOrWhiteSpace(itemId) && ByItemId.ContainsKey(itemId.Trim());
        }

        public static bool TryFormatEffectSummaryEnglish(string itemId, out string summary)
        {
            EnsureDataLoaded();
            summary = null;
            if (string.IsNullOrWhiteSpace(itemId) ||
                !ByItemId.TryGetValue(itemId.Trim(), out FoodBuffItemEffectJson row) ||
                row.buffs == null || row.buffs.Length == 0)
            {
                return false;
            }

            var parts = new List<string>();
            for (int i = 0; i < row.buffs.Length; i++)
            {
                FoodBuffEffectEntryJson buff = row.buffs[i];
                if (buff == null || !TryParseStat(buff.stat, out FoodBuffStatKind kind))
                {
                    continue;
                }

                int minutes = Mathf.Max(1, Mathf.CeilToInt(buff.durationSeconds / 60f));
                parts.Add($"Buff {kind} +{Mathf.Max(0, buff.percent)}% · {minutes} min");
            }

            if (parts.Count == 0)
            {
                return false;
            }

            summary = string.Join("\n", parts);
            return true;
        }

        public static void ApplyFoodBuffs(string itemId)
        {
            EnsureDataLoaded();
            if (string.IsNullOrWhiteSpace(itemId) || !ByItemId.TryGetValue(itemId.Trim(), out FoodBuffItemEffectJson row) ||
                row.buffs == null)
            {
                return;
            }

            for (int i = 0; i < row.buffs.Length; i++)
            {
                FoodBuffEffectEntryJson buff = row.buffs[i];
                if (buff == null || !TryParseStat(buff.stat, out FoodBuffStatKind kind))
                {
                    continue;
                }

                Put(kind, Mathf.Max(0, buff.percent), Mathf.Max(1, buff.durationSeconds), false);
            }

            OnBuffsChanged?.Invoke();
        }

        /// <summary>What a house of the town gives for a while (BuildingServices).</summary>
        public static void Give(FoodBuffStatKind kind, int percent, float seconds)
        {
            Put(kind, Mathf.Max(0, percent), Mathf.Max(1f, seconds), true);
            OnBuffsChanged?.Invoke();
        }

        // The stronger one of two counts, and a short meal does not cut off a long one.
        private static void Put(FoodBuffStatKind kind, int percent, float seconds, bool ofAHouse)
        {
            Tick();
            Active.TryGetValue(kind, out FoodBuffActiveEntry entry);
            entry.Stat = kind;
            entry.Percent = Mathf.Max(entry.Percent, percent);
            entry.ExpiresAt = Mathf.Max(entry.ExpiresAt, Time.time + seconds);
            entry.OfAHouse |= ofAHouse;
            Active[kind] = entry;
            if (kind == FoodBuffStatKind.Refresh)
            {
                lastRefresh = Time.time;
                drops = 0;
            }
        }

        /// <summary>How strong an effect is now; 0 if there is none.</summary>
        public static int PercentOf(FoodBuffStatKind kind) => GetPercent(kind);

        internal static double RefreshFraction => Active.ContainsKey(FoodBuffStatKind.Refresh) ? drops : 0;

        internal static void RestoreEffects(Core.HeroCondition.Effect[] saved, double fraction)
        {
            bool hadEffects = Active.Count > 0;
            Active.Clear();
            lastRefresh = Time.time;
            drops = 0;
            if (saved != null)
            {
                foreach (var effect in saved)
                {
                    if (effect == null || !Enum.IsDefined(typeof(FoodBuffStatKind), effect.stat) ||
                        effect.percent <= 0 || !(effect.secondsLeft > 0f) || float.IsInfinity(effect.secondsLeft)) continue;
                    Put(effect.stat, effect.percent, effect.secondsLeft, effect.ofAHouse);
                }
                if (Active.ContainsKey(FoodBuffStatKind.Refresh) && fraction >= 0 && fraction < 1) drops = fraction;
            }
            if (hadEffects || Active.Count > 0) OnBuffsChanged?.Invoke();
        }

        private static double drops;
        private static float lastRefresh;

        /// <summary>Stamina that comes bit by bit, in whole points.</summary>
        internal static void Drip(float seconds)
        {
            if (!Active.TryGetValue(FoodBuffStatKind.Refresh, out var coffee) || seconds <= 0) return;
            drops += coffee.Percent * (double)seconds / 60.0;
            int whole = (int)Math.Floor(drops + 1e-7);
            if (whole <= 0)
            {
                return;
            }

            drops -= whole;
            PlayerStats hero = PlayerStats.Instance;
            if (hero && hero.CurrentHp > 0)
            {
                hero.RestoreStamina(whole);
            }
        }

        public static void Tick()
        {
            if (Active.Count == 0)
            {
                return;
            }

            float now = Time.time;
            // Count the last fraction of a frame before expiry, even if a UI query ticks first.
            if (Active.TryGetValue(FoodBuffStatKind.Refresh, out var coffee))
            {
                float until = Mathf.Min(now, coffee.ExpiresAt);
                float elapsed = until - lastRefresh;
                lastRefresh = until;
                Drip(elapsed);
            }
            bool changed = false;
            FoodBuffStatKind[] keys = new FoodBuffStatKind[Active.Count];
            Active.Keys.CopyTo(keys, 0);
            for (int i = 0; i < keys.Length; i++)
            {
                if (Active.TryGetValue(keys[i], out FoodBuffActiveEntry entry) && now >= entry.ExpiresAt)
                {
                    Active.Remove(keys[i]);
                    changed = true;
                }
            }

            if (changed)
            {
                OnBuffsChanged?.Invoke();
            }
        }

        public static float GetAttackMultiplier()
        {
            return 1f + GetPercent(FoodBuffStatKind.ATK) / 100f;
        }

        public static float GetSpeedMultiplier()
        {
            return 1f + GetPercent(FoodBuffStatKind.Speed) / 100f;
        }

        public static int GetCritPercentBonus()
        {
            return GetPercent(FoodBuffStatKind.Crit);
        }

        public static int ApplyDefReduction(int damage)
        {
            int def = GetPercent(FoodBuffStatKind.DEF);
            if (def <= 0 || damage <= 0)
            {
                return damage;
            }

            int reduced = Mathf.RoundToInt(damage * (1f - def / 100f));
            return Mathf.Max(0, reduced);
        }

        public static IReadOnlyList<FoodBuffActiveEntry> GetActiveSnapshot()
        {
            Tick();
            var list = new List<FoodBuffActiveEntry>(Active.Count);
            foreach (KeyValuePair<FoodBuffStatKind, FoodBuffActiveEntry> pair in Active)
            {
                list.Add(pair.Value);
            }

            return list;
        }

        public static string BuildStatusLineEnglish()
        {
            Tick();
            if (Active.Count == 0)
            {
                return "Food buffs: none";
            }

            var parts = new List<string>();
            bool houses = false;
            foreach (KeyValuePair<FoodBuffStatKind, FoodBuffActiveEntry> pair in Active)
            {
                int sec = Mathf.Max(0, Mathf.CeilToInt(pair.Value.ExpiresAt - Time.time));
                parts.Add(pair.Key == FoodBuffStatKind.Refresh ? $"+{pair.Value.Percent} stamina a minute ({sec}s)" : $"{pair.Key} +{pair.Value.Percent}% ({sec}s)");
                houses |= pair.Value.OfAHouse;
            }

            return (houses ? "Food and services:\n" : "Food buffs:\n") + string.Join("\n", parts);
        }

        private static int GetPercent(FoodBuffStatKind kind)
        {
            Tick();
            return Active.TryGetValue(kind, out FoodBuffActiveEntry entry) ? entry.Percent : 0;
        }

        private static bool TryParseStat(string raw, out FoodBuffStatKind kind)
        {
            kind = FoodBuffStatKind.ATK;
            if (string.IsNullOrWhiteSpace(raw))
            {
                return false;
            }

            string s = raw.Trim();
            if (string.Equals(s, "ATK", StringComparison.OrdinalIgnoreCase))
            {
                kind = FoodBuffStatKind.ATK;
                return true;
            }

            if (string.Equals(s, "DEF", StringComparison.OrdinalIgnoreCase))
            {
                kind = FoodBuffStatKind.DEF;
                return true;
            }

            if (string.Equals(s, "Speed", StringComparison.OrdinalIgnoreCase))
            {
                kind = FoodBuffStatKind.Speed;
                return true;
            }

            if (string.Equals(s, "Crit", StringComparison.OrdinalIgnoreCase))
            {
                kind = FoodBuffStatKind.Crit;
                return true;
            }

            return false;
        }
    }

    internal sealed class FoodBuffRuntimeTickHost : MonoBehaviour
    {
        private void Update()
        {
            FoodBuffRuntimeBridge.Tick();
        }
    }
}
