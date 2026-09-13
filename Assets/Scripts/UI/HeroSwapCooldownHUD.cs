using FantasyMerchant.Hero;
using TMPro;
using UnityEngine;

namespace FantasyMerchant.UI
{
    public class HeroSwapCooldownHUD : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI cooldownText;
        [SerializeField] private GameObject root;

        private float remainingSeconds;
        private bool isActive;

        private void Awake()
        {
            if (root == null)
            {
                root = gameObject;
            }

            if (cooldownText == null)
            {
                cooldownText = GetComponentInChildren<TextMeshProUGUI>(true);
            }

            SetVisible(false);
        }

        private void OnEnable()
        {
            HeroManagementPanel.OnSwapCooldownStarted += HandleCooldownStarted;
            HeroManagementPanel.OnSwapCooldownEnded += HandleCooldownEnded;
            HeroSwapSystem.OnSwapCooldownStarted += HandleCooldownStarted;
            HeroSwapSystem.OnSwapCooldownEnded += HandleCooldownEnded;
        }

        private void OnDisable()
        {
            HeroManagementPanel.OnSwapCooldownStarted -= HandleCooldownStarted;
            HeroManagementPanel.OnSwapCooldownEnded -= HandleCooldownEnded;
            HeroSwapSystem.OnSwapCooldownStarted -= HandleCooldownStarted;
            HeroSwapSystem.OnSwapCooldownEnded -= HandleCooldownEnded;
        }

        private void Update()
        {
            if (!isActive)
            {
                return;
            }

            remainingSeconds = Mathf.Max(0f, remainingSeconds - Time.unscaledDeltaTime);
            UpdateText();
        }

        private void HandleCooldownStarted(float totalSeconds)
        {
            remainingSeconds = Mathf.Max(0f, totalSeconds);
            isActive = remainingSeconds > 0f;
            UpdateText();
            SetVisible(isActive);
        }

        private void HandleCooldownEnded()
        {
            isActive = false;
            SetVisible(false);
        }

        private void UpdateText()
        {
            if (cooldownText == null)
            {
                return;
            }

            int total = Mathf.CeilToInt(Mathf.Max(0f, remainingSeconds));
            int minutes = total / 60;
            int seconds = total % 60;
            cooldownText.text = "[~] " + minutes.ToString("00") + ":" + seconds.ToString("00");
        }

        private void SetVisible(bool visible)
        {
            if (root != null)
            {
                root.SetActive(visible);
            }
        }
    }
}
