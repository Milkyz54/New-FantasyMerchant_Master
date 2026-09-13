#if UNITY_EDITOR
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using UnityEngine;

namespace FantasyMerchant.Tools
{
    /// <summary>Editor Play Mode — Shift+U unlock HR001 · Shift+0 clear swap cooldown (§HS11 manual).</summary>
    public static class EditorPlayHeroTestGrant
    {
        public const string DefaultUnlockHeroId = "HR001";
        public const string BossHeartItemId = "BossHeart";

        public static bool WasUnlockHotkeyPressedThisFrame()
        {
            return Input.GetKeyDown(KeyCode.U)
                && (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift));
        }

        public static bool WasClearCooldownHotkeyPressedThisFrame()
        {
            return Input.GetKeyDown(KeyCode.Alpha0)
                && (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift));
        }

        public static bool WasBossHeartHotkeyPressedThisFrame()
        {
            bool shift = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            return shift && (Input.GetKeyDown(KeyCode.H) || Input.GetKeyDown(KeyCode.Alpha7));
        }

        public static bool TryUnlockTestHero(string heroId = DefaultUnlockHeroId)
        {
            HeroUnlockStateSystem unlock = HeroUnlockStateSystem.Instance;
            if (unlock == null)
            {
                GameObject host = new GameObject("EditorHeroUnlockHost");
                unlock = host.AddComponent<HeroUnlockStateSystem>();
                unlock.ResetRuntimeForTests();
            }

            string id = string.IsNullOrWhiteSpace(heroId) ? DefaultUnlockHeroId : heroId.Trim();
            if (unlock.IsUnlocked(id))
            {
                Debug.Log($"[EditorPlayHeroTestGrant] {id} already unlocked. Press J to swap.");
                return true;
            }

            if (!unlock.UnlockHero(id))
            {
                Debug.LogWarning("[EditorPlayHeroTestGrant] Unlock failed for " + id);
                return false;
            }

            HeroProgressionSaveBridge.CaptureAndSave();
            Debug.Log($"[EditorPlayHeroTestGrant] Unlocked {id}. Press J (or H) to open swap panel and test cooldown.");
            return true;
        }

        public static bool TryClearSwapCooldown()
        {
            HeroSwapCooldownBridge.ClearCooldown();
            Debug.Log("[EditorPlayHeroTestGrant] Hero swap cooldown cleared. Press J to swap.");
            return true;
        }

        public static bool TryGrantBossHeart(int count = 1)
        {
            InventorySystem inv = InventorySystem.Instance;
            if (inv == null)
            {
                Debug.LogWarning("[EditorPlayHeroTestGrant] Merchant inventory unavailable.");
                return false;
            }

            int n = Mathf.Max(1, count);
            inv.AddItem(BossHeartItemId, n);
            Debug.Log($"[EditorPlayHeroTestGrant] Granted {n}x BossHeart to merchant inventory (check I → Merchant). Shift+7 or Shift+H.");
            return true;
        }
    }
}
#endif
