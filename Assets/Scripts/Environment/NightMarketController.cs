using FantasyMerchant.Utilities;
using UnityEngine;

namespace FantasyMerchant.Environment
{
    /// <summary>Street lamps and night market roots toggled by <see cref="GameClock"/> hour.</summary>
    [RequireComponent(typeof(GameClock))]
    public class NightMarketController : MonoBehaviour
    {
        [SerializeField] private GameClock clock;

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
        [SerializeField] private GameObject streetLampRoot;
        [SerializeField] private GameObject nightMarketRoot;

        public bool AreStreetLampsOn { get; private set; }
        public bool IsNightMarketOpen { get; private set; }

        private void Awake()
        {
            SubscribeClock();
        }

        private void OnEnable()
        {
            SubscribeClock();
        }

        public void Initialize()
        {
            SubscribeClock();
        }

        /// <summary>Wire scene or runtime placeholder roots (call after roots exist).</summary>
        public void AssignRoots(GameObject lampsRoot, GameObject marketRoot)
        {
            streetLampRoot = lampsRoot;
            nightMarketRoot = marketRoot;
            SyncFromClock();
        }

        private void SubscribeClock()
        {
            var c = Clock;
            if (c == null)
            {
                return;
            }

            c.OnHourChanged -= ApplyHour;
            c.OnHourChanged += ApplyHour;
            ApplyHour(c.Hour);
        }

        private void OnDisable()
        {
            var c = Clock;
            if (c != null)
            {
                c.OnHourChanged -= ApplyHour;
            }
        }

        public static bool ShouldStreetLampsBeOn(int hour)
        {
            return hour >= 20 || hour < 7;
        }

        public static bool ShouldNightMarketBeOpen(int hour)
        {
            return hour >= 21 || hour < 5;
        }

        /// <summary>Re-apply lamp/market state from current clock hour (e.g. after <see cref="GameClock.SetTime"/>).</summary>
        public void SyncFromClock()
        {
            var c = Clock;
            if (c != null)
            {
                ApplyHour(c.Hour);
            }
        }

        private void ApplyHour(int hour)
        {
            AreStreetLampsOn = ShouldStreetLampsBeOn(hour);
            bool scheduleOpen = ShouldNightMarketBeOpen(hour);
            IsNightMarketOpen = scheduleOpen && UtilityNightMarketPowerRules.CanOpenNightMarket();

            if (streetLampRoot != null)
            {
                streetLampRoot.SetActive(AreStreetLampsOn);
            }

            if (nightMarketRoot != null)
            {
                nightMarketRoot.SetActive(IsNightMarketOpen);
            }
        }
    }
}
