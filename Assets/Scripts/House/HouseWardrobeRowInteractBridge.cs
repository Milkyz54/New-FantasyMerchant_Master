using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace FantasyMerchant.House
{
    /// <summary>Right-click rows on <see cref="HouseWardrobePanel"/> (deposit / withdraw).</summary>
    public static class HouseWardrobeRowInteractBridge
    {
        public static void Bind(
            GameObject rowRoot,
            string itemId,
            int upgradeTier,
            bool isHeroDepositRow,
            bool allowInteract,
            System.Action<bool, string> onResult)
        {
            if (rowRoot == null || string.IsNullOrWhiteSpace(itemId) || !allowInteract)
            {
                return;
            }

            EventTrigger trigger = rowRoot.GetComponent<EventTrigger>();
            if (trigger == null)
            {
                trigger = rowRoot.AddComponent<EventTrigger>();
            }

            trigger.triggers.Clear();
            string capturedId = itemId.Trim();
            int capturedTier = upgradeTier;

            EventTrigger.Entry rightDown = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
            rightDown.callback.AddListener(data => OnRight(data, capturedId, capturedTier, isHeroDepositRow, onResult));
            trigger.triggers.Add(rightDown);

            EventTrigger.Entry rightClick = new EventTrigger.Entry { eventID = EventTriggerType.PointerClick };
            rightClick.callback.AddListener(data => OnRight(data, capturedId, capturedTier, isHeroDepositRow, onResult));
            trigger.triggers.Add(rightClick);
        }

        private static void OnRight(
            BaseEventData data,
            string itemId,
            int upgradeTier,
            bool isHeroDepositRow,
            System.Action<bool, string> onResult)
        {
            if (data is not PointerEventData ped || ped.button != PointerEventData.InputButton.Right)
            {
                return;
            }

            bool ok = isHeroDepositRow
                ? HouseWardrobeTransferBridge.TryDepositFromHeroBag(itemId, upgradeTier, out string msg)
                : HouseWardrobeTransferBridge.TryWithdrawToHeroBag(itemId, upgradeTier, out msg);
            onResult?.Invoke(ok, msg);
            if (ok)
            {
                EquipmentEquipUiRefreshBridge.RefreshOpenPanels();
            }
        }
    }
}
