using UnityEngine;

namespace FantasyMerchant.UI
{
    public class RaidAlertUI : MonoBehaviour
    {
        public void ShowWarning(float seconds)
        {
            Debug.Log($"[RaidAlertUI] Boss raid incoming in {seconds:0}s");
        }

        public void ShowSoftIntroResolved()
        {
            Debug.Log("[RaidAlertUI] Raid warning ended without attack (soft intro mode)");
        }

        public void ShowVictory()
        {
            Debug.Log("[RaidAlertUI] Raid cleared");
        }
    }
}
