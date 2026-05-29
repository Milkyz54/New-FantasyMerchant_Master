#if UNITY_EDITOR
using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.Tools
{
    /// <summary>Editor Play Mode — Shift+] +1 hour · Shift+N jump to Night Market hour (§HS11 manual).</summary>
    public static class EditorPlayClockTestGrant
    {
        public const int NightMarketTestHour = 22;
        public const int HoursPerAdvancePress = 1;

        public static bool WasAdvanceHourHotkeyPressedThisFrame()
        {
            return (Input.GetKeyDown(KeyCode.RightBracket) || Input.GetKeyDown(KeyCode.Equals))
                && (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift));
        }

        public static bool WasJumpNightMarketHotkeyPressedThisFrame()
        {
            return Input.GetKeyDown(KeyCode.N)
                && (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift));
        }

        public static bool TryAdvanceHours(int hours = HoursPerAdvancePress)
        {
            GameClock clock = Object.FindFirstObjectByType<GameClock>(FindObjectsInactive.Include);
            if (clock == null)
            {
                Debug.LogWarning("[EditorPlayClockTestGrant] No GameClock in scene.");
                return false;
            }

            int steps = Mathf.Max(1, hours);
            clock.AdvanceMinutes(steps * 60);
            EditorPlayClockNightMarketSyncBridge.SyncAfterClockEdit();
            GameClockSaveBridge.CaptureAndSave();
            Debug.Log($"[EditorPlayClockTestGrant] Advanced {steps} hour(s) → {clock.TimeString} (Day {clock.Day}).");
            return true;
        }

        public static bool TryJumpToNightMarketHour()
        {
            GameClock clock = Object.FindFirstObjectByType<GameClock>(FindObjectsInactive.Include);
            if (clock == null)
            {
                Debug.LogWarning("[EditorPlayClockTestGrant] No GameClock in scene.");
                return false;
            }

            int fromHour = clock.Hour;
            if (fromHour == NightMarketTestHour)
            {
                EditorPlayClockNightMarketSyncBridge.SyncAfterClockEdit();
                Debug.Log($"[EditorPlayClockTestGrant] Already {NightMarketTestHour}:00 — synced Night Market.");
                return true;
            }

            int hoursForward = (NightMarketTestHour - fromHour + 24) % 24;
            if (hoursForward == 0)
            {
                hoursForward = 24;
            }

            clock.AdvanceMinutes(hoursForward * 60);
            EditorPlayClockNightMarketSyncBridge.SyncAfterClockEdit();
            GameClockSaveBridge.CaptureAndSave();
            Debug.Log(
                $"[EditorPlayClockTestGrant] Jumped to ~{NightMarketTestHour}:00 for Night Market (now {clock.TimeString}, Day {clock.Day}). " +
                "Need Power Station (UT001) if market still closed.");
            return true;
        }
    }
}
#endif
