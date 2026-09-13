#if UNITY_EDITOR
using FantasyMerchant.Economy;
using UnityEngine;

namespace FantasyMerchant.Tools
{
    /// <summary>Editor Play Mode — Shift+P +80 merchant EXP (MP1 test · Theme Park gate).</summary>
    public static class EditorPlayMerchantExpGrant
    {
        public const int DefaultGrantExp = 80;

        public static bool WasGrantHotkeyPressedThisFrame()
        {
            return Input.GetKeyDown(KeyCode.P)
                && (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift));
        }

        public static bool TryGrantExp(int amount = DefaultGrantExp)
        {
            MerchantProgressionSystem system = MerchantProgressionSystem.Instance;
            if (system == null)
            {
                Debug.LogWarning("[EditorPlayMerchantExpGrant] MerchantProgressionSystem not ready yet.");
                return false;
            }

            int before = system.GetLevel();
            system.AddExp(Mathf.Max(1, amount));
            int after = system.GetLevel();
            Debug.Log($"[EditorPlayMerchantExpGrant] Merchant Lv.{before} → Lv.{after} (+{amount} EXP, Shift+P). Lv.10 needs 2800 total EXP.");
            return true;
        }
    }
}
#endif
