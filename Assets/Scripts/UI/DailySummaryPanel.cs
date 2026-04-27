using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    public class DailySummaryPanel : MonoBehaviour
    {
        [SerializeField] private TMP_Text summaryText;
        [SerializeField] private Button closeButton;
        [SerializeField] private string summaryMessage = "Daily Summary Ready";

        private void Awake()
        {
            if (summaryText != null)
            {
                summaryText.text = summaryMessage;
            }

            if (closeButton != null)
            {
                closeButton.onClick.RemoveListener(Hide);
                closeButton.onClick.AddListener(Hide);
            }

            gameObject.SetActive(false);
        }

        public void Show(string message)
        {
            if (summaryText != null)
            {
                summaryText.text = string.IsNullOrWhiteSpace(message) ? summaryMessage : message;
            }

            gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
