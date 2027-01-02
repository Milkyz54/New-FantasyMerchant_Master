using System;
using FantasyMerchant.Hero;
using FantasyMerchant.Player;
using UnityEngine;

namespace FantasyMerchant.Core
{
    [Serializable]
    public sealed class HeroCondition
    {
        public bool kept, hpFull, staminaFull;
        public float hp, stamina;
        public Effect[] effects;
        public double refreshFraction;

        [Serializable]
        public sealed class Effect
        {
            public FoodBuffStatKind stat;
            public int percent;
            public float secondsLeft;
            public bool ofAHouse;
        }
    }

    /// <summary>Save current values only. The active hero, rings, city and timed buffs own the limits.</summary>
    public static class HeroConditionSaveBridge
    {
        private static HeroCondition pending;
        internal static bool Pending => pending != null;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset() => pending = null;

        internal static HeroCondition Capture()
        {
            if (pending != null) return pending;
            var stats = PlayerStats.Instance;
            if (!stats) return null;
            var buffs = FoodBuffRuntimeBridge.GetActiveSnapshot();
            float hp = stats.CurrentHp, stamina = stats.CurrentStamina;
            if (UI.DailySummaryPanelVisibilityBridge.IsOpen)
            {
                var bed = UnityEngine.Object.FindFirstObjectByType<UI.SleepPanel>(FindObjectsInactive.Include);
                var restore = SleepSequence.IsRunning ? Vector2.one : bed ? bed.PendingRestoration : Vector2.zero;
                hp = Mathf.Min(stats.MaxHp, hp + stats.MaxHp * restore.x);
                stamina = Mathf.Min(stats.MaxStamina, stamina + stats.MaxStamina * restore.y);
            }
            var data = new HeroCondition
            {
                kept = true,
                hpFull = hp >= stats.MaxHp,
                staminaFull = stamina >= stats.MaxStamina,
                hp = Mathf.Max(1, hp),
                stamina = stamina > 0 ? stamina : 1f,
                effects = new HeroCondition.Effect[buffs.Count],
                refreshFraction = FoodBuffRuntimeBridge.RefreshFraction
            };
            for (int i = 0; i < buffs.Count; i++)
            {
                var buff = buffs[i];
                data.effects[i] = new HeroCondition.Effect
                {
                    stat = buff.Stat, percent = buff.Percent, secondsLeft = buff.ExpiresAt - Time.time, ofAHouse = buff.OfAHouse
                };
            }
            return data;
        }

        internal static void Load(HeroCondition data)
        {
            pending = null;
            FoodBuffRuntimeBridge.RestoreEffects(null, 0);
            if (data == null || !data.kept || !Application.isPlaying)
            {
                Apply(data, PlayerStats.Instance);
                return;
            }
            // Bootstrap and Play Old can load the same slot twice. Start the clock only when play resumes.
            pending = data;
        }

        internal static void Resume()
        {
            if (pending == null || !PlayerStats.Instance || PlayerVitalsScenePersistBridge.IsCarryingOver) return;
            var data = pending;
            pending = null;
            var rings = UnityEngine.Object.FindFirstObjectByType<HeroStatsAndRingsBridge>();
            if (rings) rings.Apply(PlayerStats.Instance);
            Apply(data, PlayerStats.Instance);
        }

        private static void Apply(HeroCondition data, PlayerStats stats)
        {
            bool kept = data != null && data.kept;
            if (kept) FoodBuffRuntimeBridge.RestoreEffects(data.effects, data.refreshFraction);
            if (!stats) return;
            stats.StretchStamina();
            float hp = !kept || data.hpFull ? stats.MaxHp : data.hp > 0f ? data.hp : 1f;
            float stamina = !kept || data.staminaFull ? stats.MaxStamina : data.stamina > 0f ? data.stamina : 1f;
            stats.ApplyRuntimeVitals(hp, stamina, stats.MaxHp, stats.PlainMaxStamina);
        }
    }
}
