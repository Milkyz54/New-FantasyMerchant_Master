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

        private void Update()
        {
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

            if (staminaBar != null && fatigue != null)
            {
                staminaBar.maxValue = 100f;
                staminaBar.value = fatigue.CurrentStamina;
            }

            if (hpBar != null && playerStats != null)
            {
                hpBar.maxValue = Mathf.Max(1f, playerStats.MaxHp);
                hpBar.value = hpBar.maxValue;
            }
        }
    }
}
