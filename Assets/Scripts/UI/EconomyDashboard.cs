using FantasyMerchant.Economy;
using TMPro;
using UnityEngine;

namespace FantasyMerchant.UI
{
    public class EconomyDashboard : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI pnlText;
        [SerializeField] private LedgerSystem ledger;

        private int dayStartGold;

        public void BeginDaySnapshot()
        {
            if (ledger != null)
            {
                dayStartGold = ledger.Gold;
            }
        }

        public void EndDaySnapshot()
        {
            if (ledger == null || pnlText == null)
            {
                return;
            }

            int pnl = ledger.Gold - dayStartGold;
            pnlText.text = $"Daily P&L: {pnl}";
        }
    }
}
