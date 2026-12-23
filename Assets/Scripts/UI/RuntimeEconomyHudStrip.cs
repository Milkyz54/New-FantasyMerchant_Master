using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// The purse and the day in the upper right corner (legacy <see cref="GameHUD"/> root stays disabled). It used to be compiled for the
    /// editor only, which left players without any sight of their gold outside the shops.
    /// Does not modify frozen economy systems.
    /// </summary>
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(-500)]
    internal sealed class RuntimeEconomyHudStrip : MonoBehaviour
    {
        private const string DungeonSceneName = "Dungeon";
        private Text label;
        private Text dayLabel;
        private GameObject board;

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
                if (board != null)
                {
                    board.SetActive(false);
                }

                return;
            }

            if (board != null)
            {
                board.SetActive(true);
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

            // The Shift+ grant hotkeys this strip used to advertise went away with their host
            // (EditorPlayShiftGrantHotkeyBridge). Listing dead keys on screen is worse than
            // listing none, so the strip now shows economy state only.
            label.text = gold.ToString("N0");
            dayLabel.text = "Day " + day;
        }

        private static bool IsDungeonScene()
        {
            Scene active = SceneManager.GetActiveScene();
            return active.IsValid()
                && string.Equals(active.name, DungeonSceneName, System.StringComparison.OrdinalIgnoreCase);
        }

        private void BuildUi()
        {
            Canvas canvas = PixelUi.Overlay(transform, "EconomyHudCanvas", 30500);
            Image wood = PixelUi.Frame(canvas.transform, "GoldDayBoard", PixelUi.Skin.Plaque);
            wood.raycastTarget = false;
            board = wood.gameObject;
            RectTransform at = wood.rectTransform;
            at.anchorMin = at.anchorMax = at.pivot = Vector2.one;
            at.anchoredPosition = new Vector2(-16f, -14f);
            at.sizeDelta = new Vector2(348f, 56f);
            PixelUi.At(PixelUi.Icon(at, "Coin", PixelUi.Picture("coin")), 18f, 14f, 28f, 28f);
            label = PixelUi.Label(at, "GoldDayLabel", "0", PixelUi.HeadText, PixelUi.Cream);
            PixelUi.Stretch(label.rectTransform, 56f, 0f, 120f, 2f);
            PixelUiInk.Shade(label);
            dayLabel = PixelUi.Label(at, "Day", "Day 1", PixelUi.SmallText, PixelUi.CreamSoft, TextAnchor.MiddleRight);
            PixelUi.Stretch(dayLabel.rectTransform, 200f, 0f, 22f, 2f);
            PixelUiInk.Shade(dayLabel);
        }
    }
}
