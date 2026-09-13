using System;
using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace FantasyMerchant.Hero
{
    /// <summary>Inventory row hook: double-click or Use button for recovery food (HS4).</summary>
    public static class HeroFoodInventoryUseBridge
    {
        public static bool IsRecoveryFoodItemId(string itemId)
        {
            ItemDatabase.EnsureLoaded();
            return HeroFoodRecoveryRules.IsRecoveryFoodItemId(itemId);
        }

        public static void AttachDoubleClickUse(GameObject rowRoot, string itemId, Action onConsumed)
        {
            if (rowRoot == null || string.IsNullOrWhiteSpace(itemId) || !IsRecoveryFoodItemId(itemId))
            {
                return;
            }

            EventTrigger trigger = rowRoot.GetComponent<EventTrigger>();
            if (trigger == null)
            {
                trigger = rowRoot.AddComponent<EventTrigger>();
            }

            EventTrigger.Entry entry = new EventTrigger.Entry { eventID = EventTriggerType.PointerClick };
            string captured = itemId.Trim();
            entry.callback.AddListener(_ =>
            {
                if (Time.unscaledTime - _lastClickTime < 0.35f && _lastClickItemId == captured)
                {
                    TryUseAndNotify(captured, onConsumed);
                    _lastClickTime = -999f;
                    _lastClickItemId = null;
                    return;
                }

                _lastClickTime = Time.unscaledTime;
                _lastClickItemId = captured;
            });
            trigger.triggers.Add(entry);
        }

        public static bool TryUseFromInventoryButton(string itemId, Action onConsumed)
        {
            return TryUseAndNotify(itemId, onConsumed);
        }

        private static float _lastClickTime = -999f;
        private static string _lastClickItemId;

        private static bool TryUseAndNotify(string itemId, Action onConsumed)
        {
            HeroFoodRecoveryBridge.ConsumeResult result = HeroFoodRecoveryBridge.TryConsumeFromInventory(itemId);
            if (result != HeroFoodRecoveryBridge.ConsumeResult.Consumed)
            {
                if (result == HeroFoodRecoveryBridge.ConsumeResult.NoRecoveryEffect)
                {
                    UIManager.Instance?.ShowPrompt("This food has no recovery effect.");
                }

                return false;
            }

            onConsumed?.Invoke();
            UIManager.Instance?.ShowPrompt("Food consumed.");
            return true;
        }
    }
}
