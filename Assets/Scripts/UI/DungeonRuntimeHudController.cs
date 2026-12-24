using FantasyMerchant.Player;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Keeps the HP and stamina bars at what the hero has, last in the frame so that a blow shows at once.</summary>
    [DefaultExecutionOrder(1100)]
    public class DungeonRuntimeHudController : MonoBehaviour
    {
        private Image hpFill;
        private Image staminaFill;
        private TMP_Text hpText;
        private TMP_Text staminaText;

        public void Bind(Image hpFillImage, Image staminaFillImage, TMP_Text hpWords = null, TMP_Text staminaWords = null)
        {
            hpFill = hpFillImage;
            staminaFill = staminaFillImage;
            hpText = hpWords;
            staminaText = staminaWords;
            RuntimeHudFillVisual.ConfigureFillImage(hpFill);
            RuntimeHudFillVisual.ConfigureFillImage(staminaFill);
            UpdateBars();
        }

        private void LateUpdate()
        {
            UpdateBars();
        }

        private void UpdateBars()
        {
            // Between two scenes there is no hero, and a new scene's hero is full of life until the values are carried over: the bars wait.
            PlayerStats stats = PlayerVitalsScenePersistBridge.IsCarryingOver ? null : ResolvePlayerStats();
            if (stats == null)
            {
                return;
            }

            Show(hpFill, hpText, stats.CurrentHp, stats.MaxHp);
            Show(staminaFill, staminaText, stats.CurrentStamina, stats.MaxStamina);
        }

        private static void Show(Image fill, TMP_Text words, float current, float max)
        {
            if (fill != null)
            {
                fill.fillAmount = max > 0f ? Mathf.Clamp01(current / max) : 0f;
            }

            if (words != null)
            {
                words.text = PlayerVitalsNumericHudRules.Format(current, max);
            }
        }

        private static PlayerStats ResolvePlayerStats()
        {
            if (PlayerStats.Instance != null)
            {
                return PlayerStats.Instance;
            }

            GameObject tagged = GameObject.FindWithTag("Player");
            if (tagged != null && tagged.TryGetComponent(out PlayerStats taggedStats))
            {
                return taggedStats;
            }

            return Object.FindFirstObjectByType<PlayerStats>();
        }
    }
}
