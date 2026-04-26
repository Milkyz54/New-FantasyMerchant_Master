using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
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
        [SerializeField] private LedgerSystem ledger;
        [SerializeField] private FatigueSystem fatigue;
        [SerializeField] private TimeSystem time;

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

            if (staminaBar != null && fatigue != null)
            {
                staminaBar.value = fatigue.CurrentStamina;
            }

            if (hpBar != null)
            {
                // Keep UI stable when HP wiring is not yet available in prototype scenes.
                hpBar.value = Mathf.Clamp01(hpBar.value);
            }
        }
    }
}
