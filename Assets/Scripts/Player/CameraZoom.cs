using System.Collections.Generic;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FantasyMerchant.Player
{
    /// <summary>
    /// How near the player wants to look (owner 2026-12-24): the wheel, or Page Up and Page Down, bring the view closer or further away in
    /// steps; Home or a press on the wheel goes back to the usual distance in the middle. <see cref="CameraFollow2D"/> glides there.
    /// The choice is kept on this machine; it is not part of a game's save.
    /// </summary>
    public static class CameraZoom
    {
        public const string StoreKey = "FantasyMerchant_CameraZoom_v1";

        /// <summary>The height of the view against the usual one, nearest first.</summary>
        public static readonly float[] Steps = { .42f, .54f, .7f, .84f, 1f, 1.18f, 1.36f };
        public const int Usual = 4;

        private const float Rest = .09f;
        private static readonly List<RaycastResult> hits = new();
        private static int step = -1;
        private static float turned, readyAt;
        private static int listened = -1;

        public static int Step
        {
            get
            {
                if (step < 0) step = Mathf.Clamp(PlayerPrefs.GetInt(StoreKey, Usual), 0, Steps.Length - 1);
                return step;
            }
            set
            {
                int to = Mathf.Clamp(value, 0, Steps.Length - 1);
                if (to == Step) return;
                step = to;
                PlayerPrefs.SetInt(StoreKey, to);
            }
        }

        public static float Factor => Steps[Step];

        /// <summary>Steps to go for this much of the wheel: up is nearer. A slow trackpad adds up until it makes one.</summary>
        public static int Turn(float wheel, ref float soFar)
        {
            if (wheel == 0f) return 0;
            if (soFar * wheel < 0f) soFar = 0f;
            soFar += wheel;
            if (Mathf.Abs(soFar) < 1f) return 0;
            int to = soFar > 0f ? -1 : 1;
            soFar = 0f;
            return to;
        }

        internal static void Listen()
        {
            // Two scenes side by side have a camera each.
            if (listened == Time.frameCount) return;
            listened = Time.frameCount;
            if (Time.timeScale <= 0f || OnboardingWelcomeUiBlockRules.ShouldBlockWorldHotkeys || Writing()) return;
            float wheel = Input.mouseScrollDelta.y;
            if (FantasyMerchant.UI.ShortcutKeys.Down(KeyCode.PageUp)) Step--;
            else if (FantasyMerchant.UI.ShortcutKeys.Down(KeyCode.PageDown)) Step++;
            else if (FantasyMerchant.UI.ShortcutKeys.Down(KeyCode.Home) || Input.GetMouseButtonDown(2)) Step = Usual;
            else if (wheel != 0f && Time.unscaledTime >= readyAt && !OverList())
            {
                int by = Turn(wheel, ref turned);
                if (by == 0) return;
                Step += by;
                readyAt = Time.unscaledTime + Rest;
            }
        }

        // A list under the pointer keeps the wheel for itself.
        private static bool OverList()
        {
            EventSystem events = EventSystem.current;
            if (!events) return false;
            hits.Clear();
            events.RaycastAll(new PointerEventData(events) { position = Input.mousePosition }, hits);
            return hits.Count > 0 && ExecuteEvents.GetEventHandler<IScrollHandler>(hits[0].gameObject);
        }

        /// <summary>A name is being typed, so letters are letters.</summary>
        internal static bool Writing() =>
            EventSystem.current && EventSystem.current.currentSelectedGameObject is { } chosen && chosen && chosen.TryGetComponent<InputField>(out var field) && field.isFocused;

        public static void ForgetForTests()
        {
            step = -1;
            turned = readyAt = 0f;
        }
    }
}
