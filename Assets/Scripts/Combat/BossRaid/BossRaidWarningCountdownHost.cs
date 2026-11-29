using System.Collections;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Combat.BossRaid
{
    /// <summary>
    /// Shows the "boss raid incoming in N s" countdown in whatever scene the player is standing in.
    ///
    /// <c>RaidAlertUI</c> only exists in Main.unity and cannot be carried into CityIndoor without
    /// dragging the whole main Canvas with it, so the countdown goes through
    /// <c>UIManager.ShowGlobalStatus</c> instead. The host is DontDestroyOnLoad because the warning
    /// starts before the player travels to the Commerce Zone and has to survive that load.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class BossRaidWarningCountdownHost : MonoBehaviour
    {
        private static BossRaidWarningCountdownHost s_instance;
        private Coroutine routine;

        public static bool IsCountingDown => s_instance != null && s_instance.routine != null;

        /// <summary>Starts the countdown for a warning of <paramref name="warningSeconds"/>.</summary>
        public static void Schedule(string bossId, float warningSeconds)
        {
            if (!Application.isPlaying)
            {
                return;
            }

            BossRaidWarningCountdownHost host = EnsureHost();
            if (host == null)
            {
                return;
            }

            host.Restart(bossId, warningSeconds);
        }

        public static void Cancel()
        {
            if (s_instance == null)
            {
                return;
            }

            s_instance.StopRoutine();
        }

        private static BossRaidWarningCountdownHost EnsureHost()
        {
            if (s_instance != null)
            {
                return s_instance;
            }

            var go = new GameObject(nameof(BossRaidWarningCountdownHost));
            DontDestroyOnLoad(go);
            s_instance = go.AddComponent<BossRaidWarningCountdownHost>();
            return s_instance;
        }

        private void Awake()
        {
            if (s_instance != null && s_instance != this)
            {
                Destroy(gameObject);
                return;
            }

            s_instance = this;
        }

        private void OnDestroy()
        {
            if (s_instance == this)
            {
                s_instance = null;
            }
        }

        private void Restart(string bossId, float warningSeconds)
        {
            StopRoutine();
            routine = StartCoroutine(CountdownRoutine(bossId, warningSeconds));
        }

        private void StopRoutine()
        {
            if (routine != null)
            {
                StopCoroutine(routine);
                routine = null;
            }
        }

        private IEnumerator CountdownRoutine(string bossId, float warningSeconds)
        {
            float delay = BossRaidWarningCountdownRules.ResolveDelayBeforeCountdown(warningSeconds);
            if (delay > 0f)
            {
                yield return new WaitForSeconds(delay);
            }

            int seconds = BossRaidWarningCountdownRules.ResolveCountdownStartSeconds(warningSeconds);
            for (int remaining = seconds; remaining > 0; remaining--)
            {
                UIManager.Instance?.ShowGlobalStatus(
                    BossRaidWarningCountdownRules.FormatCountdownMessage(bossId, remaining));
                yield return new WaitForSeconds(1f);
            }

            UIManager.Instance?.ShowGlobalStatus(
                BossRaidWarningCountdownRules.FormatArrivalMessage(bossId));
            routine = null;
        }
    }
}
