using TMPro;
using UnityEngine;

namespace FantasyMerchant.UI
{
    public class UIBossPreviewPanel : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI title;
        [SerializeField] private TextMeshProUGUI dropRateText;

        public void ShowBossInfo(string bossId, float dropRate)
        {
            if (title != null)
            {
                title.text = bossId;
            }

            if (dropRateText != null)
            {
                dropRateText.text = $"Drop Rate: {dropRate:P0}";
            }

            gameObject.SetActive(true);
        }
    }
}
