using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// A window that is larger than the screen hides its own title and buttons. As long as such a window is open, its canvas is shown smaller, just
    /// so much that the whole window is seen. Windows that fit keep their size.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PixelUiFit : MonoBehaviour
    {
        private const float Fills = .96f, Most = 6f;                                            // the frame is drawn a little outside the window

        private readonly HashSet<PixelUiDrag> windows = new();
        private CanvasScaler scaler;
        private Vector2 usual, given, screenWas;

        public static void Watch(PixelUiDrag window)
        {
            Canvas root = window.GetComponentInParent<Canvas>(true).rootCanvas;
            if (!root.TryGetComponent(out CanvasScaler scaler) || scaler.uiScaleMode != CanvasScaler.ScaleMode.ScaleWithScreenSize) return;
            if (!root.TryGetComponent(out PixelUiFit fit)) (fit = root.gameObject.AddComponent<PixelUiFit>()).scaler = scaler;
            fit.windows.Add(window);
            fit.LateUpdate();
        }

        private void LateUpdate()
        {
            if (scaler.referenceResolution != given) usual = scaler.referenceResolution;        // somebody else has settled it
            var canvas = (RectTransform)transform;
            Vector2 room = canvas.rect.size * (usual.x / scaler.referenceResolution.x * Fills);
            float over = 1f;
            foreach (PixelUiDrag window in windows)
                if (window && window.isActiveAndEnabled) over = Mathf.Max(over, window.Size.x / room.x, window.Size.y / room.y);
            given = over > 1.001f ? usual * Mathf.Min(over, Most) : usual;
            if ((given - scaler.referenceResolution).sqrMagnitude > 1f)
            {
                scaler.referenceResolution = given;
                scaler.enabled = false;                                                         // switching it on again works the new size out at once
                scaler.enabled = true;
            }
            else given = scaler.referenceResolution;
            if (canvas.rect.size == screenWas) return;
            screenWas = canvas.rect.size;
            foreach (PixelUiDrag window in windows) if (window && window.isActiveAndEnabled) window.PutBack();
        }
    }
}
