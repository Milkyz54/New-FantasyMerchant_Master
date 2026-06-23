#if UNITY_EDITOR
using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.Tools
{
    /// <summary>Editor Play — Shift+8 force Night Festival toast (§P5-E manual; natural roll is ~10% at 20:00).</summary>
    public static class EditorPlayNightEventTestGrant
    {
        public static bool WasForceNightFestivalHotkeyPressedThisFrame()
        {
            return EditorPlayShiftHotkeyRules.WasShiftComboPressedThisFrame(KeyCode.Alpha8);
        }

        public static bool TryForceNightFestival()
        {
            NightEventSystem events = Object.FindFirstObjectByType<NightEventSystem>(FindObjectsInactive.Include);
            if (events == null)
            {
                Debug.LogWarning("[EditorPlayNightEventTestGrant] No NightEventSystem in scene.");
                return false;
            }

            events.ForceEventForTests(NightEventType.NightFestival);
            Debug.Log("[EditorPlayNightEventTestGrant] Forced NightFestival — expect Festival toast (Shift+8).");
            return true;
        }
    }
}
#endif
