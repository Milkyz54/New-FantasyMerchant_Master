#if UNITY_EDITOR
using FantasyMerchant.Fishing;
using FantasyMerchant.Inventory;
using UnityEngine;

namespace FantasyMerchant.Tools
{
    /// <summary>Editor Play Mode — Shift+B grants basic lake bait for §U4-R4 manual checks.</summary>
    public static class EditorPlayLakeBaitGrant
    {
        public const int DefaultGrantCount = 10;

        public static bool WasGrantHotkeyPressedThisFrame()
        {
            return Input.GetKeyDown(KeyCode.B)
                && (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift));
        }

        public static bool TryGrant(int count = DefaultGrantCount)
        {
            int n = Mathf.Max(1, count);
            if (!HeroInventoryNpcShopGrantBridge.TryGrantToActiveHero(FishingBaitUseBridge.BasicBaitId, n))
            {
                Debug.LogWarning("[EditorPlayLakeBaitGrant] Hero bag unavailable — cannot grant bait.");
                return false;
            }

            Debug.Log($"[EditorPlayLakeBaitGrant] Granted {n}x {FishingBaitUseBridge.BasicBaitId} to hero bag.");
            return true;
        }
    }
}
#endif
