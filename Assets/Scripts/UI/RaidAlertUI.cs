using UnityEngine;

namespace FantasyMerchant.UI
{
    public class RaidAlertUI : MonoBehaviour
    {
        public void ShowWarning(float seconds)
        {
            Debug.Log($"[RaidAlertUI] Boss raid incoming in {seconds:0}s");
        }

        public void ShowVictory()
        {
            Debug.Log("[RaidAlertUI] Raid cleared");
        }
    }
}
