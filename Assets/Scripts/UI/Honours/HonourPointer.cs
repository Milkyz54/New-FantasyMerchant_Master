using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace FantasyMerchant.UI
{
    /// <summary>Tells when the pointer comes to rest on a reward and when it leaves it.</summary>
    [DisallowMultipleComponent]
    public sealed class HonourPointer : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        private Action<bool> tell;

        public static void On(GameObject target, Action<bool> tell) => target.AddComponent<HonourPointer>().tell = tell;

        public void OnPointerEnter(PointerEventData _) => tell?.Invoke(true);
        public void OnPointerExit(PointerEventData _) => tell?.Invoke(false);
    }
}
