using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Relationship list scroll tuning — proper viewport + faster mouse wheel.</summary>
    public static class RelationshipPanelScrollBridge
    {
        public const float ScrollSensitivity = 400f;

        public static void Configure(ScrollRect scrollRect)
        {
            if (scrollRect == null)
            {
                return;
            }

            scrollRect.vertical = true;
            scrollRect.horizontal = false;
            scrollRect.scrollSensitivity = ScrollSensitivity;
            scrollRect.inertia = true;
            scrollRect.decelerationRate = 0.25f;
            scrollRect.movementType = ScrollRect.MovementType.Clamped;
        }

        /// <summary>Unity requires viewport as a child of the ScrollRect root (not the root itself).</summary>
        public static RectTransform CreateViewport(Transform scrollRoot)
        {
            if (scrollRoot == null)
            {
                return null;
            }

            GameObject viewportGo = new GameObject("Viewport");
            viewportGo.transform.SetParent(scrollRoot, false);
            RectTransform viewportRt = viewportGo.AddComponent<RectTransform>();
            viewportRt.anchorMin = Vector2.zero;
            viewportRt.anchorMax = Vector2.one;
            viewportRt.offsetMin = Vector2.zero;
            viewportRt.offsetMax = Vector2.zero;
            viewportGo.AddComponent<RectMask2D>();
            return viewportRt;
        }
    }
}
