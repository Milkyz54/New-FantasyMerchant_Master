using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Craft action buttons stay clickable so fail toasts can fire (§P3-A).</summary>
    public static class CraftStationCraftButtonInteractRules
    {
        public static void Apply(Button button, bool canCraft)
        {
            if (button == null)
            {
                return;
            }

            button.interactable = true;
            if (button.targetGraphic is UnityEngine.UI.Image img)
            {
                img.color = canCraft
                    ? NpcCraftWorkstationLayoutRules.ActionButton
                    : NpcCraftWorkstationLayoutRules.ActionDisabled;
            }
        }
    }
}
