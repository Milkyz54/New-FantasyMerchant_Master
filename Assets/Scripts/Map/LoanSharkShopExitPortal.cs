using FantasyMerchant.Core;
using FantasyMerchant.Player;
using UnityEngine;

namespace FantasyMerchant.Map
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Collider2D))]
    public sealed class LoanSharkShopExitPortal : MonoBehaviour
    {
        [SerializeField] private string playerTag = "Player";
        [SerializeField] private int interactPriority = CityIndoorShopInteractPriorityRules.LoanSharkInteriorExitPriority;

        private bool playerNearby;

        private void Awake()
        {
            Collider2D col = GetComponent<Collider2D>();
            col.isTrigger = true;
        }

        private void OnDisable()
        {
            InteractionManager.Instance?.UnregisterCandidate(this);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!IsPlayer(other))
            {
                return;
            }

            playerNearby = true;
            InteractionManager.Instance?.RegisterCandidate(
                this,
                transform,
                () => playerNearby,
                ExitShop,
                interactPriority);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!IsPlayer(other))
            {
                return;
            }

            playerNearby = false;
            InteractionManager.Instance?.UnregisterCandidate(this);
        }

        private static void ExitShop()
        {
            LoanSharkShopInteriorManager.Instance?.ExitToCity();
        }

        private bool IsPlayer(Collider2D other)
        {
            return other != null &&
                   (other.CompareTag(playerTag) || other.GetComponentInParent<PlayerStats>() != null);
        }
    }
}
