using FantasyMerchant.Player;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    public class DungeonRuntimeHudController : MonoBehaviour
    {
        private Image hpFill;
        private Image staminaFill;

        public void Bind(Image hpFillImage, Image staminaFillImage)
        {
            hpFill = hpFillImage;
            staminaFill = staminaFillImage;
            RuntimeHudFillVisual.ConfigureFillImage(hpFill);
            RuntimeHudFillVisual.ConfigureFillImage(staminaFill);
            UpdateBars();
        }

        private void Update()
        {
            UpdateBars();
        }

        private void UpdateBars()
        {
            PlayerStats stats = ResolvePlayerStats();
            if (stats == null)
            {
                return;
            }

            if (hpFill != null)
            {
                float hpRatio = stats.MaxHp > 0f ? Mathf.Clamp01(stats.CurrentHp / stats.MaxHp) : 0f;
                hpFill.fillAmount = hpRatio;
            }

            if (staminaFill != null)
            {
                float stRatio = stats.MaxStamina > 0f ? Mathf.Clamp01(stats.CurrentStamina / stats.MaxStamina) : 0f;
                staminaFill.fillAmount = stRatio;
            }
        }

        private static PlayerStats ResolvePlayerStats()
        {
            GameObject tagged = GameObject.FindWithTag("Player");
            if (tagged != null)
            {
                PlayerStats taggedStats = tagged.GetComponent<PlayerStats>();
                if (taggedStats != null)
                {
                    return taggedStats;
                }
            }

            if (PlayerStats.Instance != null)
            {
                return PlayerStats.Instance;
            }

            return Object.FindFirstObjectByType<PlayerStats>();
        }
    }
}
