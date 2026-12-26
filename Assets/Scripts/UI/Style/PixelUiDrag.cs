using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// Lets a window be put aside: hold the mouse button on its title, its frame or any free place and pull. Buttons stay buttons and lists stay
    /// lists. The window lies where it was put until the game is closed, and its title can never be pushed off the screen.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PixelUiDrag : MonoBehaviour, IInitializePotentialDragHandler, IDragHandler
    {
        private const float StaysWide = 170f, StaysHigh = 84f, Alike = 1.25f;                   // what can still be seen of it, in canvas units

        private static readonly Dictionary<string, Vector2> places = new();
        private static readonly HashSet<PixelUiDrag> open = new();
        private static readonly Vector3[] corners = new Vector3[4];

        private RectTransform sheet;
        private Vector2 grip;

        /// <summary>Every window that is switched on, for whoever wants to know when one comes or goes. Whether it is seen as well: <see cref="IsUp"/>.</summary>
        public static IReadOnlyCollection<PixelUiDrag> Open => open;

        /// <summary>Its sheet is up. What is moved may stay when a window closes: the Esc menu only puts away the sheet and the buttons on it.</summary>
        public bool IsUp => isActiveAndEnabled && sheet && sheet.gameObject.activeInHierarchy;

        /// <summary>Where the window lies, for one that trembles or hops about its place.</summary>
        public Vector2 Place { get; private set; }

        /// <summary>How large the window is, in the units of its canvas. Nothing, if it is not seen, or takes a share of the screen and so always fits.</summary>
        public Vector2 Size => sheet.gameObject.activeInHierarchy && Whole.anchorMin == Whole.anchorMax ? sheet.rect.size : Vector2.zero;

        private RectTransform Whole => (RectTransform)transform;

        /// <param name="window">The sheet that is seen; it is measured, and it catches the mouse.</param>
        /// <param name="whole">What is moved. Left out: the sheet with everything that lies in the same place, such as buttons beside it.</param>
        /// <param name="fits">Its own code draws it so large that it fits the screen.</param>
        public static PixelUiDrag Hang(Graphic window, RectTransform whole = null, bool fits = false)
        {
            window.raycastTarget = true;
            if (!whole) whole = Held(window.rectTransform);
            if (whole.TryGetComponent(out PixelUiDrag drag)) return drag;
            drag = whole.gameObject.AddComponent<PixelUiDrag>();
            drag.sheet = window.rectTransform;
            drag.Place = whole.anchoredPosition;
            if (!fits) PixelUiFit.Watch(drag);
            drag.PutBack();
            return drag;
        }

        private static RectTransform Held(RectTransform sheet)
        {
            Vector2 size = sheet.rect.size * Alike;
            RectTransform held = sheet;
            while (held.parent is RectTransform over && !over.TryGetComponent(out Canvas _) && over.rect.width <= size.x && over.rect.height <= size.y) held = over;
            return held;
        }

        private void OnEnable()
        {
            open.Add(this);
            PutBack();
        }

        private void OnDisable() => open.Remove(this);

        /// <summary>Lays the window where the player put it, or as near to it as the screen allows now.</summary>
        public void PutBack()
        {
            if (sheet && places.TryGetValue(Key(), out Vector2 place)) Put(place);
        }

        private string Key()
        {
            string key = name;
            for (Transform over = transform.parent; over; over = over.parent) key = over.name + "/" + key;
            return key;
        }

        public void OnInitializePotentialDrag(PointerEventData e)
        {
            GameObject pressed = ExecuteEvents.GetEventHandler<IPointerClickHandler>(e.pointerPressRaycast.gameObject);
            bool something = pressed && pressed != gameObject && pressed.transform.IsChildOf(transform);
            if (something || e.button != PointerEventData.InputButton.Left)
            {
                e.pointerDrag = null;                                                           // a button that is pressed with a shaking hand is still pressed
                return;
            }
            e.useDragThreshold = false;
            grip = Whole.anchoredPosition - Local(e, e.pressPosition);
        }

        public void OnDrag(PointerEventData e)
        {
            Put(grip + Local(e, e.position));
            places[Key()] = Place;
        }

        private Vector2 Local(PointerEventData e, Vector2 at)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)transform.parent, at, e.pressEventCamera, out Vector2 local);
            return local;
        }

        private void Put(Vector2 place)
        {
            Whole.anchoredPosition = place;
            var screen = (RectTransform)GetComponentInParent<Canvas>(true).rootCanvas.transform;
            Rect all = screen.rect;
            sheet.GetWorldCorners(corners);
            Vector2 low = screen.InverseTransformPoint(corners[0]), high = screen.InverseTransformPoint(corners[2]);
            float wide = Mathf.Min(StaysWide, high.x - low.x), taller = Mathf.Max(0f, high.y - low.y - all.height);
            Whole.anchoredPosition = Place = place + new Vector2(
                Mathf.Max(0f, all.xMin + wide - high.x) + Mathf.Min(0f, all.xMax - wide - low.x),
                Mathf.Max(0f, all.yMin + StaysHigh - high.y) + Mathf.Min(0f, all.yMax + taller - high.y));
        }
    }
}
