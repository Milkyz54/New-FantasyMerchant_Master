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
                RectTransform hpRect = hpFill.rectTransform;
                if (hpRect != null)
                {
                    hpRect.anchorMin = new Vector2(0f, 0f);
                    hpRect.anchorMax = new Vector2(hpRatio, 1f);
                    hpRect.offsetMin = Vector2.zero;
                    hpRect.offsetMax = Vector2.zero;
                }
            }

            if (staminaFill != null)
            {
                float stRatio = stats.MaxStamina > 0f ? Mathf.Clamp01(stats.CurrentStamina / stats.MaxStamina) : 0f;
                staminaFill.fillAmount = stRatio;
                RectTransform stRect = staminaFill.rectTransform;
                if (stRect != null)
                {
                    stRect.anchorMin = new Vector2(0f, 0f);
                    stRect.anchorMax = new Vector2(stRatio, 1f);
                    stRect.offsetMin = Vector2.zero;
                    stRect.offsetMax = Vector2.zero;
                }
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
