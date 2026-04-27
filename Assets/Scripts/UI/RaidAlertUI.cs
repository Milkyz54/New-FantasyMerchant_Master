using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using FantasyMerchant.Core;

namespace FantasyMerchant.UI
{
    public class RaidAlertUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI countdownText;
        [SerializeField] private TextMeshProUGUI victoryText;
        [SerializeField] private Image flashOverlay;
        [SerializeField, Min(0f)] private float flashDuration = 0.2f;

        private Coroutine warningRoutine;

        private void OnEnable()
        {
            GamePhaseManager.OnPhaseChanged += HandlePhaseChanged;
            HandlePhaseChanged(GamePhaseManager.Current);
        }

        private void OnDisable()
        {
            GamePhaseManager.OnPhaseChanged -= HandlePhaseChanged;
        }

        public void ShowWarning(float seconds)
        {
            if (warningRoutine != null)
            {
                StopCoroutine(warningRoutine);
            }

            warningRoutine = StartCoroutine(ShowWarningRoutine(seconds));
            Debug.Log($"[RaidAlertUI] Boss raid incoming in {seconds:0}s");
        }

        public void ShowSoftIntroResolved()
        {
            Debug.Log("[RaidAlertUI] Raid warning ended without attack (soft intro mode)");
        }

        public void ShowVictory()
        {
            if (victoryText != null)
            {
                victoryText.text = "Victory!";
                victoryText.gameObject.SetActive(true);
            }

            Debug.Log("[RaidAlertUI] Raid cleared");
        }

        public void ShowRaidStartFlash()
        {
            if (flashOverlay != null)
            {
                StartCoroutine(FlashOnce());
            }
        }

        private IEnumerator ShowWarningRoutine(float seconds)
        {
            float remaining = Mathf.Max(0f, seconds);
            while (remaining > 0f)
            {
                if (countdownText != null)
                {
                    countdownText.text = $"Raid incoming in {Mathf.CeilToInt(remaining)}s";
                }

                yield return FlashOnce();
                yield return new WaitForSecondsRealtime(1f);
                remaining -= 1f;
            }

            if (countdownText != null)
            {
                countdownText.text = "Raid active!";
            }
        }

        private IEnumerator FlashOnce()
        {
            if (flashOverlay == null)
            {
                yield break;
            }

            flashOverlay.gameObject.SetActive(true);
            Color original = flashOverlay.color;
            flashOverlay.color = new Color(original.r, original.g, original.b, 0.55f);
            yield return new WaitForSecondsRealtime(flashDuration);
            flashOverlay.color = new Color(original.r, original.g, original.b, 0f);
        }

        private void HandlePhaseChanged(GamePhase phase)
        {
            gameObject.SetActive(phase >= GamePhase.Phase3);
        }
    }
}
