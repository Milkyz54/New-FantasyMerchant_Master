#if UNITY_EDITOR
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Tools;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// Editor Play Mode: always-on gold/day strip (legacy <see cref="GameHUD"/> root stays disabled).
    /// Does not modify frozen economy systems.
    /// </summary>
    [DisallowMultipleComponent]
    internal sealed class RuntimeEconomyHudStrip : MonoBehaviour
    {
        private const string DungeonSceneName = "Dungeon";
        private TextMeshProUGUI label;
        private bool loggedHint;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (FindFirstObjectByType<RuntimeEconomyHudStrip>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(RuntimeEconomyHudStrip));
            DontDestroyOnLoad(host);
            host.AddComponent<RuntimeEconomyHudStrip>();
        }

        private void Awake()
        {
            BuildUi();
        }

        private void Update()
        {
            if (IsDungeonScene())
            {
                if (label != null)
                {
                    label.gameObject.SetActive(false);
                }

                return;
            }

            if (label != null)
            {
                label.gameObject.SetActive(true);
            }

            if (EditorPlayGoldGrant.WasGrantHotkeyPressedThisFrame())
            {
                EditorPlayGoldGrant.TryGrant();
            }

            if (EditorPlayLakeBaitGrant.WasGrantHotkeyPressedThisFrame())
            {
                EditorPlayLakeBaitGrant.TryGrant();
            }

            if (EditorPlayWeaponCraftGrant.WasGrantHotkeyPressedThisFrame())
            {
                EditorPlayWeaponCraftGrant.TryGrant();
            }

            if (EditorPlayFoodCraftGrant.WasGrantHotkeyPressedThisFrame())
            {
                EditorPlayFoodCraftGrant.TryGrant();
            }

            if (EditorPlayEquipmentWearGrant.WasGrantHotkeyPressedThisFrame())
            {
                EditorPlayEquipmentWearGrant.TryApplyWear();
            }

            if (EditorPlayZincraeMushroomGrant.WasGrantHotkeyPressedThisFrame())
            {
                EditorPlayZincraeMushroomGrant.TryGrant();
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

            Refresh();
        }

        private void Refresh()
        {
            if (label == null)
            {
                return;
            }

            LedgerSystem ledger = LedgerSystem.Instance ??
                FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include);
            int gold = ledger != null ? ledger.Gold : 0;

            int day = 1;
            DailyCycleSystem daily = DailyCycleSystem.Instance ??
                FindFirstObjectByType<DailyCycleSystem>(FindObjectsInactive.Include);
            if (daily != null)
            {
                day = daily.TotalDaysElapsed + 1;
            }
            else
            {
                TimeSystem time = FindFirstObjectByType<TimeSystem>(FindObjectsInactive.Include);
                if (time != null)
                {
                    day = time.CurrentDay;
                }
            }

            label.text = $"Gold: {gold:N0}  |  Day: {day}  |  Shift+P merchant EXP  Shift+9 reset shop Lv  Shift+L hero +1Lv  Shift+M mush  Shift+N night";
            if (!loggedHint && ledger != null && gold < 100)
            {
                loggedHint = true;
                Debug.Log("[RuntimeEconomyHudStrip] Shift+L hero +1Lv · Shift+N night · Shift+] +1h · Shift+7 BossHeart · Shift+U HR001 · Shift+0 swap CD · Shift+M mushrooms · J swap · CityIndoor for Zincrae.");
            }
        }

        private static bool IsDungeonScene()
        {
            Scene active = SceneManager.GetActiveScene();
            return active.IsValid()
                && string.Equals(active.name, DungeonSceneName, System.StringComparison.OrdinalIgnoreCase);
        }

        private void BuildUi()
        {
            GameObject canvasGo = new GameObject("EconomyHudCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            canvasGo.transform.SetParent(transform, false);
            Canvas canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 30500;

            GameObject textGo = new GameObject("GoldDayLabel", typeof(RectTransform), typeof(TextMeshProUGUI));
            textGo.transform.SetParent(canvasGo.transform, false);
            RectTransform rect = textGo.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(1f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(1f, 1f);
            rect.anchoredPosition = new Vector2(-12f, -8f);
            rect.sizeDelta = new Vector2(520f, 32f);

            label = textGo.GetComponent<TextMeshProUGUI>();
            label.fontSize = 22f;
            label.alignment = TextAlignmentOptions.TopRight;
            label.color = new Color(1f, 0.92f, 0.55f, 1f);
            label.raycastTarget = false;
            label.text = "Gold: —";
        }
    }
}
#endif
