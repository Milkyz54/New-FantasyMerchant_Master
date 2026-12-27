using FantasyMerchant.Economy;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>Press G at the orange Ape facade on CityIndoor to borrow without entering the tiny interior.</summary>
    public sealed class LoanSharkFacadeBorrowBridge : MonoBehaviour
    {
        private const string DefaultPlanId = "STARTER_LOAN";

        [SerializeField] private float borrowRange = 5f;
        [SerializeField] private string npcName = "Ape Loan Broker";

        private void Update()
        {
            if (!FantasyMerchant.UI.ShortcutKeys.Down(KeyCode.G))
            {
                return;
            }

            Transform player = ResolvePlayerTransform();
            if (player == null)
            {
                return;
            }

            if (Vector3.Distance(transform.position, player.position) > borrowRange)
            {
                return;
            }

            LoanSharkApeInteractFlowBridge.HandleApeInteract(this);
        }

        private static Transform ResolvePlayerTransform()
        {
            if (PlayerStats.Instance != null)
            {
                return PlayerStats.Instance.transform;
            }

            PlayerStats stats = Object.FindFirstObjectByType<PlayerStats>(FindObjectsInactive.Include);
            return stats != null ? stats.transform : null;
        }
    }
}
