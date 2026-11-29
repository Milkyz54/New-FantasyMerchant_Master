using FantasyMerchant.Economy;
using UnityEngine;

namespace FantasyMerchant.NPC
{
    /// <summary>
    /// Records the spouse's daily gift so the day's conclusion can name it.
    ///
    /// The gift is why "Items collected" read 1 on days the player picked nothing up:
    /// <c>MarriageSystem</c> adds it to the legacy <c>InventorySystem</c>, and
    /// <c>SleepPanel</c> folds that inventory's daily delta into the figure. The number was right —
    /// one item really did arrive — but nothing said where it came from, so it looked stuck.
    ///
    /// MarriageSystem is a stabilised file and is not touched: it already exposes
    /// <c>OnDailyGiftFromSpouse</c>, which nothing had subscribed to.
    ///
    /// Day-scoped by day number rather than by a reset call, because the daily summary is built twice
    /// for the same day and a reset in between would lose the figure.
    /// </summary>
    public static class DailySpouseGiftTracker
    {
        private static string s_runningGiftId;
        private static int s_runningCount;

        private static int s_capturedDayNumber = -1;
        private static string s_capturedGiftId;
        private static int s_capturedCount;

        public static string CapturedGiftId => s_capturedGiftId;
        public static int CapturedCount => s_capturedCount;

        public static void Record(string giftId)
        {
            if (string.IsNullOrWhiteSpace(giftId))
            {
                return;
            }

            s_runningGiftId = giftId.Trim();
            s_runningCount += 1;
        }

        /// <summary>
        /// Closes the day and returns its gift. Asking again for the same day returns the same answer,
        /// so the second build of a daily summary cannot report nothing.
        /// </summary>
        public static bool TryCaptureForDay(int dayNumber, out string giftId, out int count)
        {
            if (s_capturedDayNumber != dayNumber)
            {
                s_capturedDayNumber = dayNumber;
                s_capturedGiftId = s_runningGiftId;
                s_capturedCount = s_runningCount;
                s_runningGiftId = null;
                s_runningCount = 0;
            }

            giftId = s_capturedGiftId;
            count = s_capturedCount;
            return count > 0 && !string.IsNullOrWhiteSpace(giftId);
        }

        public static void ResetAll()
        {
            s_runningGiftId = null;
            s_runningCount = 0;
            s_capturedDayNumber = -1;
            s_capturedGiftId = null;
            s_capturedCount = 0;
        }

        /// <summary>Binds to the marriage system, which is spawned at runtime and replaced across loads.</summary>
        [DisallowMultipleComponent]
        public sealed class Host : MonoBehaviour
        {
            private static Host s_instance;
            private MarriageSystem bound;

            [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
            private static void ResetForPlayMode()
            {
                ResetAll();
            }

            [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
            private static void Install()
            {
                if (s_instance != null)
                {
                    return;
                }

                var go = new GameObject(nameof(DailySpouseGiftTracker) + "Host");
                DontDestroyOnLoad(go);
                s_instance = go.AddComponent<Host>();
            }

            private void OnDestroy()
            {
                Unbind();
                if (s_instance == this)
                {
                    s_instance = null;
                }
            }

            private void Update()
            {
                MarriageSystem system = MarriageSystem.Instance;
                if (system == bound)
                {
                    return;
                }

                Unbind();
                bound = system;
                if (bound != null)
                {
                    bound.OnDailyGiftFromSpouse += Record;
                }
            }

            private void Unbind()
            {
                if (bound != null)
                {
                    bound.OnDailyGiftFromSpouse -= Record;
                    bound = null;
                }
            }
        }
    }
}
