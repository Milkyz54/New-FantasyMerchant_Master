using FantasyMerchant.Economy;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Right-click equip · left-click item detail on equipment panel rows (§HS9).</summary>
    public static class EquipmentPanelRowInteractBridge
    {
        public static void BindRow(
            GameObject rowRoot,
            string itemId,
            int quantity,
            int upgradeTier,
            System.Action refreshPanel,
            System.Action<string> setStatus)
        {
            if (rowRoot == null || string.IsNullOrWhiteSpace(itemId))
            {
                return;
            }

            Image rowBg = rowRoot.GetComponent<Image>();
            if (rowBg != null)
            {
                rowBg.raycastTarget = true;
            }

            EventTrigger trigger = rowRoot.GetComponent<EventTrigger>();
            if (trigger == null)
            {
                trigger = rowRoot.AddComponent<EventTrigger>();
            }

            trigger.triggers.Clear();
            string capturedId = itemId.Trim();
            int capturedQty = Mathf.Max(1, quantity);
            int capturedTier = upgradeTier;

            EventTrigger.Entry rightDown = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
            rightDown.callback.AddListener(data => OnRightDown(data, capturedId, capturedTier, refreshPanel, setStatus));
            trigger.triggers.Add(rightDown);

            EventTrigger.Entry rightClick = new EventTrigger.Entry { eventID = EventTriggerType.PointerClick };
            rightClick.callback.AddListener(data => OnRightDown(data, capturedId, capturedTier, refreshPanel, setStatus));
            trigger.triggers.Add(rightClick);

            EventTrigger.Entry leftClick = new EventTrigger.Entry { eventID = EventTriggerType.PointerClick };
            leftClick.callback.AddListener(data => OnLeftClick(data, capturedId, capturedQty, capturedTier));
            trigger.triggers.Add(leftClick);
        }

        private static void OnRightDown(
            BaseEventData data,
            string itemId,
            int upgradeTier,
            System.Action refreshPanel,
            System.Action<string> setStatus)
        {
            if (data is not PointerEventData ped || ped.button != PointerEventData.InputButton.Right)
            {
                return;
            }

            if (HeroFiveSlotEquipBridge.TryEquipFromHeroBag(itemId, upgradeTier, out string message))
            {
                setStatus?.Invoke(message);
            }
            else if (!string.IsNullOrWhiteSpace(message))
            {
                setStatus?.Invoke(message);
            }

            refreshPanel?.Invoke();
            EquipmentEquipUiRefreshBridge.RefreshOpenPanels();
        }

        private static void OnLeftClick(BaseEventData data, string itemId, int quantity, int upgradeTier)
        {
            if (data is PointerEventData ped && ped.button != PointerEventData.InputButton.Left)
            {
                return;
            }

            ItemDetailPanelOpenBridge.Show(itemId, quantity, upgradeTier);
        }
    }
}
