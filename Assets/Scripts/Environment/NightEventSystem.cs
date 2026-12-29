using System;
using UnityEngine;

namespace FantasyMerchant.Environment
{
    public enum NightEventType
    {
        None,
        MonsterRaid,
        NightFestival,
        FoggyNight,
        MeteorShower,
        BloodMoon
    }

    /// <summary>Random night events rolled at 20:00 (10% chance). Blood Moon buffs dungeon.</summary>
    [RequireComponent(typeof(GameClock))]
    public class NightEventSystem : MonoBehaviour
    {
        private const float NightRollChance = 0.10f;
        private const float BloodMoonDungeonStatMultiplier = 1.30f;
        private const float BloodMoonDropMultiplier = 1.50f;

        [SerializeField] private GameClock clock;
        [SerializeField] [Range(0f, 1f)] private float rollChance = NightRollChance;

        private System.Random _rng = new System.Random();

        public NightEventType CurrentEvent { get; private set; } = NightEventType.None;
        public bool IsBloodMoonActive => CurrentEvent == NightEventType.BloodMoon;

        public event Action<NightEventType> OnNightEventStarted;
        public event Action OnNightEventCleared;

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

        private void Awake()
        {
            SubscribeClock();
        }

        private void OnEnable()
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
        }

        private void OnDisable()
        {
            var c = Clock;
            if (c != null)
            {
                c.OnHourChanged -= HandleHourChanged;
            }
        }

        public float GetDungeonStatMultiplier()
        {
            return DungeonScale(IsBloodMoonActive,false);
        }

        public float GetDropMultiplier()
        {
            return DungeonScale(IsBloodMoonActive,true);
        }

        internal static float DungeonScale(bool blood,bool loot)
        {
            if(!blood && !FantasyMerchant.Story.FourthPage.PactToday())return 1f;
            return loot?BloodMoonDropMultiplier:BloodMoonDungeonStatMultiplier;
        }

        public void ForceEventForTests(NightEventType eventType)
        {
            CurrentEvent = eventType;
            OnNightEventStarted?.Invoke(CurrentEvent);
        }

        public void ClearEventForTests()
        {
            if (CurrentEvent == NightEventType.None)
            {
                return;
            }

            CurrentEvent = NightEventType.None;
            OnNightEventCleared?.Invoke();
        }

        public void SetRollChanceForTests(float chance)
        {
            rollChance = Mathf.Clamp01(chance);
        }

        public void SetRandomSeedForTests(int seed)
        {
            _rng = new System.Random(seed);
        }

        private void HandleHourChanged(int hour)
        {
            if (hour == 5)
            {
                ClearCurrentEvent();
                return;
            }

            if (hour != 20)
            {
                return;
            }

            TryRollNightEvent();
        }

        private void TryRollNightEvent()
        {
            if (CurrentEvent != NightEventType.None)
            {
                return;
            }

            if (_rng.NextDouble() >= rollChance)
            {
                return;
            }

            NightEventType picked = PickRandomEvent();
            CurrentEvent = picked;
            OnNightEventStarted?.Invoke(CurrentEvent);
        }

        private NightEventType PickRandomEvent()
        {
            Array values = Enum.GetValues(typeof(NightEventType));
            int index = _rng.Next(1, values.Length);
            return (NightEventType)values.GetValue(index);
        }

        private void ClearCurrentEvent()
        {
            if (CurrentEvent == NightEventType.None)
            {
                return;
            }

            CurrentEvent = NightEventType.None;
            OnNightEventCleared?.Invoke();
        }
    }
}
