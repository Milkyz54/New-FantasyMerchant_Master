#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Tools
{
    /// <summary>
    /// Always-on Editor Play grant hotkeys — independent of <see cref="UI.RuntimeEconomyHudStrip"/> visibility.
    /// Onboarding entry flow disables the economy strip GameObject; grants must still poll here.
    /// </summary>
    internal sealed class EditorPlayShiftGrantHotkeyBridge : MonoBehaviour
    {
        private const string HostObjectName = "__EditorPlayShiftGrantHotkeyBridge";
        private const string DungeonSceneName = "Dungeon";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (FindFirstObjectByType<EditorPlayShiftGrantHotkeyBridge>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            DontDestroyOnLoad(host);
            host.AddComponent<EditorPlayShiftGrantHotkeyBridge>();
        }

        private void Update()
        {
            if (IsDungeonScene())
            {
                return;
            }

            if (EditorPlayLakeBaitGrant.WasGrantHotkeyPressedThisFrame())
            {
                EditorPlayLakeBaitGrant.TryGrant();
            }

            if (EditorPlayWeaponCraftGrant.WasGrantHotkeyPressedThisFrame())
            {
                EditorPlayGrantMovementSuppressBridge.MarkSuppressThisFrame();
                EditorPlayWeaponCraftGrant.TryGrant();
            }

            if (EditorPlayFoodCraftGrant.WasGrantHotkeyPressedThisFrame())
            {
                EditorPlayFoodCraftGrant.TryGrant();
            }

            if (EditorPlayCraftTestKitGrant.WasGrantHotkeyPressedThisFrame())
            {
                EditorPlayCraftTestKitGrant.TryGrant();
            }

            if (EditorPlayEquipmentWearGrant.WasGrantHotkeyPressedThisFrame())
            {
                EditorPlayEquipmentWearGrant.TryApplyWear();
            }

            if (EditorPlayZincraeMushroomGrant.WasGrantHotkeyPressedThisFrame())
            {
                EditorPlayZincraeMushroomGrant.TryGrant();
            }

            if (EditorPlayRareWateringCanGrant.WasGrantHotkeyPressedThisFrame())
            {
                EditorPlayRareWateringCanGrant.TryGrant();
            }

            if (EditorPlayHeroTestGrant.WasUnlockHotkeyPressedThisFrame())
            {
                EditorPlayHeroTestGrant.TryUnlockTestHero();
            }

            if (EditorPlayHeroTestGrant.WasClearCooldownHotkeyPressedThisFrame())
            {
                EditorPlayHeroTestGrant.TryClearSwapCooldown();
            }

            if (EditorPlayHeroTestGrant.WasBossHeartHotkeyPressedThisFrame())
            {
                EditorPlayHeroTestGrant.TryGrantBossHeart();
            }

            if (EditorPlayHeroLevelGrant.WasLevelUpHotkeyPressedThisFrame())
            {
                EditorPlayHeroLevelGrant.TryLevelUpActiveHero();
            }

            if (EditorPlayMerchantExpGrant.WasGrantHotkeyPressedThisFrame())
            {
                EditorPlayMerchantExpGrant.TryGrantExp();
            }

            if (EditorPlayMerchantExpReset.WasResetHotkeyPressedThisFrame())
            {
                EditorPlayMerchantExpReset.TryResetMerchantExp();
            }

            if (EditorPlayClockTestGrant.WasAdvanceHourHotkeyPressedThisFrame())
            {
                EditorPlayClockTestGrant.TryAdvanceHours();
            }

            if (EditorPlayClockTestGrant.WasJumpNightMarketHotkeyPressedThisFrame())
            {
                EditorPlayClockTestGrant.TryJumpToNightMarketHour();
            }

            if (EditorPlayNightEventTestGrant.WasForceNightFestivalHotkeyPressedThisFrame())
            {
                EditorPlayNightEventTestGrant.TryForceNightFestival();
            }
        }

        private void LateUpdate()
        {
            EditorPlayShiftHotkeyRules.CommitComboHeldStates();
        }

        private static bool IsDungeonScene()
        {
            Scene active = SceneManager.GetActiveScene();
            return active.IsValid()
                && string.Equals(active.name, DungeonSceneName, System.StringComparison.OrdinalIgnoreCase);
        }
    }
}
#endif
