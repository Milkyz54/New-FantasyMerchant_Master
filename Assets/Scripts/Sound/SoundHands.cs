using System.Collections.Generic;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FantasyMerchant.Sounds
{
    /// <summary>
    /// Buttons that are pressed and windows that open and close, all of them, whoever has made them (owner 2026-12-26: like the buttons of an old
    /// handheld). It looks where the mouse is and which windows are seen, so no window has to know of it.
    /// </summary>
    internal sealed class SoundHands
    {
        private const float Look = .05f, Seen = .05f, OneSheet = .2f;

        private readonly List<RaycastResult> under = new();
        private readonly HashSet<PixelUiDrag> open = new();
        private readonly List<PixelUiDrag> gone = new();
        private PointerEventData pointer;
        private float next;
        private bool fresh = true;

        /// <summary>When something was last pressed, on the mouse or the keys.</summary>
        public float Pressed { get; private set; } = -9f;

        /// <summary>After a change of scene the windows that are open already make no noise.</summary>
        public void Arrive() => fresh = true;

        public void Update()
        {
            if (Input.anyKeyDown) Pressed = Time.unscaledTime;
            if (Input.GetMouseButtonDown(0) && Under(Input.mousePosition) is { } id) SoundHost.Noise(id);
            if (Time.unscaledTime < next) return;
            next = Time.unscaledTime + Look;
            Windows();
        }

        /// <summary>The noise of what lies uppermost at this spot of the screen; null when nothing there can be pressed.</summary>
        internal string Under(Vector2 at)
        {
            EventSystem events = EventSystem.current;
            if (!events) return null;
            pointer ??= new PointerEventData(events);
            pointer.position = at;
            under.Clear();
            events.RaycastAll(pointer, under);
            if (under.Count == 0) return null;
            GameObject top = under[0].gameObject;
            if (SoundNames.Press(top.GetComponentInParent<Selectable>()) is { } id) return id;
            return ExecuteEvents.GetEventHandler<IPointerClickHandler>(top) ? "press" : null;
        }

        private void Windows()
        {
            bool opened = false;
            foreach (PixelUiDrag window in PixelUiDrag.Open)
            {
                if (!IsSeen(window) || !open.Add(window) || fresh) continue;
                string id = Opening(window);
                if (SoundHost.Since(id) > OneSheet) SoundHost.Noise(id);                // a window may be put together out of two
                opened = true;
            }
            gone.Clear();
            foreach (PixelUiDrag window in open) if (!IsSeen(window)) gone.Add(window);
            foreach (PixelUiDrag window in gone) open.Remove(window);
            if (gone.Count > 0 && !opened && !fresh) SoundHost.Noise("window_close"); // one that makes room for another goes silently
            fresh = false;
        }

        internal static bool IsSeen(PixelUiDrag window)
        {
            if (!window || !window.isActiveAndEnabled) return false;
            Canvas canvas = window.GetComponentInParent<Canvas>();
            if (!canvas || !canvas.enabled || !canvas.rootCanvas.enabled) return false;
            foreach (CanvasGroup veil in window.GetComponentsInParent<CanvasGroup>()) if (veil.alpha < Seen) return false;
            return true;
        }

        private static string Opening(PixelUiDrag window) => window.GetComponentInParent<DelinquencyLoanAlertPanel>() ? "paper" : "window_open";
    }
}
