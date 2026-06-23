#if UNITY_EDITOR
using FantasyMerchant.Economy;
using FantasyMerchant.Inventory;
using UnityEngine;

namespace FantasyMerchant.Tools
{
    /// <summary>Editor Play Mode — Shift+K grants RareWateringCan for §B-1a manual checks.</summary>
    public static class EditorPlayRareWateringCanGrant
    {
        public const int DefaultGrantCount = 1;

        public static bool WasGrantHotkeyPressedThisFrame()
        {
            return Input.GetKeyDown(KeyCode.K)
                && (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift));
        }

        public static bool TryGrant(int count = DefaultGrantCount)
        {
            int n = Mathf.Max(1, count);
            string itemId = FarmToolItemDbRules.WateringCanRareId;
            if (!HeroInventoryNpcShopGrantBridge.TryGrantToActiveHero(itemId, n))
            {
                Debug.LogWarning("[EditorPlayRareWateringCanGrant] Hero bag unavailable — cannot grant RareWateringCan.");
                return false;
            }

            Debug.Log(
                $"[EditorPlayRareWateringCanGrant] Granted {n}x {itemId} to hero bag (I). Shift+K · §B-1a manual.");
            return true;
        }
    }
}
#endif
