using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>§P5-C — records AM007 hourly night income + toast when hour is 18:00–23:00.</summary>
    [DisallowMultipleComponent]
    public sealed class Am007NightPassiveIncomeHourTickBridge : MonoBehaviour
    {
        private const string HostObjectName = "__Am007NightPassiveIncomeHourTickBridge";
        private const int DefaultIncomePerHour = 120;

        private GameClock gameClock;
        private TimeSystem timeSystem;
        private ILedgerSystem ledger;
        private bool subscribedClock;
        private bool subscribedLegacy;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (GameObject.Find(HostObjectName) != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            DontDestroyOnLoad(host);
            host.AddComponent<Am007NightPassiveIncomeHourTickBridge>();
        }

        private void Update()
        {
            TrySubscribe();
        }

        private void OnDestroy()
        {
            Unsubscribe();
        }

        private void TrySubscribe()
        {
            GameClock clock = FindFirstObjectByType<GameClock>(FindObjectsInactive.Include);
            if (clock != gameClock)
            {
                UnsubscribeClock();
                gameClock = clock;
                if (gameClock != null)
                {
                    gameClock.OnHourChanged += HandleHourChanged;
                    subscribedClock = true;
                }
            }

            TimeSystem legacy = FindFirstObjectByType<TimeSystem>(FindObjectsInactive.Include);
            if (legacy != timeSystem)
            {
                UnsubscribeLegacy();
                timeSystem = legacy;
                if (timeSystem != null)
                {
                    timeSystem.OnHourChanged += HandleHourChanged;
                    subscribedLegacy = true;
                }
            }
        }

        private void Unsubscribe()
        {
            UnsubscribeClock();
            UnsubscribeLegacy();
        }

        private void UnsubscribeClock()
        {
            if (!subscribedClock || gameClock == null)
            {
                return;
            }

            gameClock.OnHourChanged -= HandleHourChanged;
            subscribedClock = false;
            gameClock = null;
        }

        private void UnsubscribeLegacy()
        {
            if (!subscribedLegacy || timeSystem == null)
            {
                return;
            }

            timeSystem.OnHourChanged -= HandleHourChanged;
            subscribedLegacy = false;
            timeSystem = null;
        }

        private void HandleHourChanged(int hour)
        {
            int day = ResolveDay();
            if (!Am007NightIncomeHourTickDedupRules.ShouldProcessHour(hour, day))
            {
                return;
            }

            TryPayNightHour(hour);
        }

        private static int ResolveDay()
        {
            GameClock clock = Object.FindFirstObjectByType<GameClock>(FindObjectsInactive.Include);
            if (clock != null)
            {
                return Mathf.Max(1, clock.Day);
            }

            TimeSystem legacy = Object.FindFirstObjectByType<TimeSystem>(FindObjectsInactive.Include);
            return legacy != null ? Mathf.Max(1, legacy.CurrentDay) : 1;
        }

        private void TryPayNightHour(int hour)
        {
            // V9 J1: hourly AM007 payout is OFF — AM007 earns 81/day once in DailySettlementCoordinator.
            if (!Am007DailyIncomeRules.HourlyPayoutEnabled)
            {
                return;
            }

            if (!Am007NightIncomeWindowRules.IsNightTheatreHour(hour))
            {
                return;
            }

            int copies = Am007NightIncomeActiveRules.CountPlacedAm007();
            if (copies <= 0)
            {
                return;
            }

            int incomePerHour = ResolveIncomePerHour();
            int payout = Am007NightPassiveIncomeRules.ComputeNightHourlyPayout(incomePerHour, copies);
            if (payout <= 0)
            {
                return;
            }

            ledger = ledger ?? LedgerSystem.Instance;
            if (ledger != null)
            {
                ledger.RecordIncome("Am007NightTheatre", payout);
            }

            if (hour == Am007NightIncomeWindowRules.NightStartHour)
            {
                Am007NightIncomeToastBridge.TryShow(
                    Am007NightIncomeGoldToastRules.FormatNightWindowToast(payout));
            }
        }

        private static int ResolveIncomePerHour()
        {
            if (BuildingDataCatalog.TryGetBuilding(Am007NightIncomeWindowRules.BuildingId, out BuildingEntryJson entry)
                && entry != null
                && entry.incomePerHour > 0)
            {
                return entry.incomePerHour;
            }

            return DefaultIncomePerHour;
        }
    }
}
