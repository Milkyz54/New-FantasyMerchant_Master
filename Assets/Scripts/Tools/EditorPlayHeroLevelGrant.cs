#if UNITY_EDITOR
using FantasyMerchant.Hero;
using UnityEngine;

namespace FantasyMerchant.Tools
{
    /// <summary>Editor Play Mode — Shift+L +1 active hero level (§HS12 Theme Park test).</summary>
    public static class EditorPlayHeroLevelGrant
    {
        public static bool WasLevelUpHotkeyPressedThisFrame()
        {
            return Input.GetKeyDown(KeyCode.L)
                && (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift));
        }

        public static bool TryLevelUpActiveHero()
        {
            HeroUnlockStateSystem unlock = HeroUnlockStateSystem.Instance;
            if (unlock == null)
            {
                Debug.LogWarning("[EditorPlayHeroLevelGrant] No HeroUnlockStateSystem — press Shift+U to unlock HR001 first.");
                return false;
            }

            string heroId = unlock.ActiveHeroId;
            if (string.IsNullOrWhiteSpace(heroId))
            {
                Debug.LogWarning("[EditorPlayHeroLevelGrant] No active hero — unlock (Shift+U) and swap (J) first.");
                return false;
            }

            HeroProgressionSystem progression = HeroProgressionSystem.Instance;
            if (progression == null)
            {
                GameObject host = new GameObject("EditorHeroProgressionHost");
                progression = host.AddComponent<HeroProgressionSystem>();
                progression.ResetRuntimeForTests();
            }

            HeroProgressionRootJson data = HeroProgressionDataCatalog.HeroProgression;
            if (data?.levelThresholds == null || data.levelThresholds.Length == 0)
            {
                Debug.LogWarning("[EditorPlayHeroLevelGrant] HeroProgressionData missing.");
                return false;
            }

            string id = heroId.Trim();
            int before = progression.GetLevel(id);
            int maxLevel = Mathf.Max(1, data.maxLevel);
            if (before >= maxLevel)
            {
                Debug.Log($"[EditorPlayHeroLevelGrant] {id} already at max level {maxLevel}.");
                return true;
            }

            int thresholdIndex = Mathf.Clamp(before, 0, data.levelThresholds.Length - 1);
            int targetExp = data.levelThresholds[thresholdIndex];
            progression.SetTotalExp(id, targetExp);
            HeroProgressionSaveBridge.CaptureAndSave();

            int after = progression.GetLevel(id);
            Debug.Log($"[EditorPlayHeroLevelGrant] {id} Lv.{before} → Lv.{after} (Shift+L). Theme Park needs Hero Lv.15.");
            return after > before;
        }
    }
}
#endif
