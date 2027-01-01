using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace FantasyMerchant.UI
{
    /// <summary>Tells how far something is pulled or the wheel is turned over it. Buttons on it go on being pressed.</summary>
    [DisallowMultipleComponent]
    public sealed class TrophyDrag : MonoBehaviour, IInitializePotentialDragHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IScrollHandler
    {
        /// <summary>In screen pixels, up is more.</summary>
        public Action<float> Pulled;
        public Action<float> Turned;
        public Action<bool> Held;

        public void OnInitializePotentialDrag(PointerEventData data) => data.useDragThreshold = true;
        public void OnBeginDrag(PointerEventData data) => Held?.Invoke(true);
        public void OnDrag(PointerEventData data) => Pulled?.Invoke(data.delta.y);
        public void OnEndDrag(PointerEventData data) => Held?.Invoke(false);
        public void OnScroll(PointerEventData data) => Turned?.Invoke(data.scrollDelta.y);
    }
}
