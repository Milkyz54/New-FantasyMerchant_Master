using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.Player;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    public class GameHUD : MonoBehaviour
    {
        [SerializeField] private bool disableLegacyHudRoot = true;
        [SerializeField] private Slider hpBar;
        [SerializeField] private Slider staminaBar;
        [SerializeField] private TextMeshProUGUI goldText;
        [SerializeField] private TextMeshProUGUI timeText;
        [SerializeField] private TextMeshProUGUI dayNightText;
        [SerializeField] private LedgerSystem ledger;
        [SerializeField] private FatigueSystem fatigue;
        [SerializeField] private TimeSystem time;
        [SerializeField] private PlayerStats playerStats;
        [SerializeField, Range(0, 23)] private int dayStartsAtHour = 6;
        [SerializeField, Range(0, 23)] private int nightStartsAtHour = 18;

        private void Awake()
        {
            if (disableLegacyHudRoot)
            {
                gameObject.SetActive(false);
                return;
            }

            // Always hide legacy HP bar UI at runtime.
            if (hpBar != null)
            {
                hpBar.gameObject.SetActive(false);
            }

            // Safety: hide any extra HP-like slider under this HUD root.
            Slider[] allSliders = GetComponentsInChildren<Slider>(true);
            for (int i = 0; i < allSliders.Length; i++)
            {
                Slider s = allSliders[i];
                if (s == null || s == staminaBar)
                {
                    continue;
                }

                string n = s.gameObject.name.ToLowerInvariant();
                if (n.Contains("hp") || n.Contains("health"))
                {
                    s.gameObject.SetActive(false);
                }
            }
        }

        private void Update()
        {
            ResolveReferencesIfNeeded();

            if (goldText != null && ledger != null)
            {
                goldText.text = ledger.Gold.ToString();
            }

            if (timeText != null && time != null)
            {
                timeText.text = $"Day {time.CurrentDay} {time.CurrentHour:00}:00";
            }

            if (dayNightText != null && time != null)
            {
                bool isDay = time.CurrentHour >= dayStartsAtHour && time.CurrentHour < nightStartsAtHour;
                dayNightText.text = isDay ? "Day" : "Night";
            }

            if (staminaBar != null && playerStats != null)
            {
                staminaBar.maxValue = Mathf.Max(1f, playerStats.MaxStamina);
                staminaBar.value = playerStats.CurrentStamina;
            }
        }

        private void ResolveReferencesIfNeeded()
        {
            if (ledger == null)
            {
                ledger = LedgerSystem.Instance;
                if (ledger == null)
                {
                    LedgerSystem[] found = UnityEngine.Object.FindObjectsByType<LedgerSystem>(FindObjectsSortMode.None);
                    if (found.Length > 0)
                    {
                        ledger = found[0];
                    }
                }
            }

            if (playerStats == null)
            {
                playerStats = PlayerStats.Instance;
                if (playerStats == null)
                {
                    PlayerStats[] found = UnityEngine.Object.FindObjectsByType<PlayerStats>(FindObjectsSortMode.None);
                    if (found.Length > 0)
                    {
                        playerStats = found[0];
                    }
                }
            }
        }
    }
}
