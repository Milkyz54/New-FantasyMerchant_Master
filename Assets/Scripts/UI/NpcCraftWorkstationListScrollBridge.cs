using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Food/Gear list scroll tuning for <see cref="NpcCraftWorkstationPanel"/> (§P3-A craft manual).</summary>
    public static class NpcCraftWorkstationListScrollBridge
    {
        public const float ScrollSensitivity = 400f;

        public static void Configure(ScrollRect scrollRect)
        {
            if (scrollRect == null)
            {
                return;
            }

            scrollRect.scrollSensitivity = ScrollSensitivity;
            scrollRect.inertia = true;
            scrollRect.decelerationRate = 0.25f;
            scrollRect.movementType = ScrollRect.MovementType.Clamped;
        }
    }
}
