using System;
using UnityEngine;

namespace FantasyMerchant.Environment
{
    public enum DayNightMultiplierType
    {
        Farming,
        Dungeon,
        CityPassive,
        Pedestrian,
        Tourism,
        ForestSpawn,
        Fishing
    }

    /// <summary>World-level day/night multipliers driven by <see cref="GameClock"/>.</summary>
    [RequireComponent(typeof(GameClock))]
    public class DayNightSystem : MonoBehaviour
    {
        [SerializeField] private GameClock clock;

        private bool _wasNight;
        private int _lastObservedHour = -1;

        private GameClock Clock
        {
            get
            {
                if (clock == null)
                {
                    clock = GetComponent<GameClock>();
                }

                return clock;
            }
        }

        public bool IsNight
        {
            get
            {
                var c = Clock;
                return c != null && (c.Hour >= 20 || c.Hour < 5);
            }
        }

        public bool IsMidnight
        {
            get
            {
                var c = Clock;
                return c != null && c.Hour >= 0 && c.Hour < 5;
            }
        }

        public bool IsDawn
        {
            get
            {
                var c = Clock;
                return c != null && c.Hour >= 5 && c.Hour < 7;
            }
        }

        public bool IsPeak
        {
            get
            {
                var c = Clock;
                return c != null && c.Hour >= 12 && c.Hour < 14;
            }
        }

        public event Action<bool> OnDayNightChanged;

        private void Awake()
        {
            SubscribeClock();
        }

        private void OnEnable()
        {
            SubscribeClock();
        }

        private void OnDisable()
        {
            var c = Clock;
            if (c != null)
            {
                c.OnHourChanged -= HandleHourChanged;
            }
        }

        /// <summary>Wire clock events (call from bootstrap or tests when Awake may not run).</summary>
        public void Initialize()
        {
            SubscribeClock();
        }

        private void SubscribeClock()
        {
            var c = Clock;
            if (c == null)
            {
                return;
            }

            c.OnHourChanged -= HandleHourChanged;
            c.OnHourChanged += HandleHourChanged;
            _lastObservedHour = c.Hour;
            _wasNight = IsNight;
        }

        /// <summary>Sync hour tracking after <see cref="GameClock.SetTime"/> jumps.</summary>
        public void SyncLastObservedHourFromClock()
        {
            var c = Clock;
            if (c == null)
            {
                return;
            }

            _lastObservedHour = c.Hour;
            _wasNight = IsNight;
        }

        public float GetMultiplier(DayNightMultiplierType type)
        {
            return type switch
            {
                DayNightMultiplierType.Farming => IsNight ? 0.60f : 1.00f,
                DayNightMultiplierType.Dungeon => IsMidnight ? 1.40f : IsNight ? 1.20f : 1.00f,
                DayNightMultiplierType.CityPassive => IsNight ? 0.80f : 1.00f,
                DayNightMultiplierType.Pedestrian => IsNight ? 0.20f : IsPeak ? 1.50f : 1.00f,
                DayNightMultiplierType.Tourism => IsNight ? 0.00f : IsPeak ? 1.30f : 1.00f,
                DayNightMultiplierType.ForestSpawn => IsNight ? 1.30f : 1.00f,
                DayNightMultiplierType.Fishing => 1.00f,
                _ => 1.00f
            };
        }

        private void HandleHourChanged(int hour)
        {
            bool wasNight = _lastObservedHour >= 0
                && (_lastObservedHour >= 20 || _lastObservedHour < 5);
            bool isNight = hour >= 20 || hour < 5;
            _lastObservedHour = hour;
            if (wasNight == isNight)
            {
                return;
            }

            _wasNight = isNight;
            OnDayNightChanged?.Invoke(isNight);
        }
    }
}
