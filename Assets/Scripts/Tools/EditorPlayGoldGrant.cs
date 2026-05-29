#if UNITY_EDITOR
using FantasyMerchant.Economy;
using UnityEngine;

namespace FantasyMerchant.Tools
{
    /// <summary>Editor Play Mode test gold — Shift+G (recommended) or F9 via legacy input.</summary>
    public static class EditorPlayGoldGrant
    {
        public const int DefaultGrantAmount = 10_000;

        public static bool WasGrantHotkeyPressedThisFrame()
        {
            if (Input.GetKeyDown(KeyCode.G)
                && (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)))
            {
                return true;
            }

            return Input.GetKeyDown(KeyCode.F9);
        }

        public static bool TryGrant(int amount = DefaultGrantAmount)
        {
            LedgerSystem ledger = LedgerSystem.Instance ??
                Object.FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include);
            if (ledger == null)
            {
                Debug.LogWarning("[EditorPlayGoldGrant] No LedgerSystem — cannot grant gold.");
                return false;
            }

            int n = Mathf.Max(0, amount);
            if (n <= 0)
            {
                return false;
            }

            ledger.RecordIncome("EditorTestGold", n);
            Debug.Log($"[EditorPlayGoldGrant] Granted {n} gold (ledger balance={ledger.Gold}).");
            return true;
        }
    }
}
#endif
