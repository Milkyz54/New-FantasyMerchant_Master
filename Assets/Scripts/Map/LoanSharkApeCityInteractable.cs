using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>
    /// CityIndoor-only interact for Ape loan NPC via <see cref="InteractionManager"/> (E key).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class LoanSharkApeCityInteractable : MonoBehaviour
    {
        private const string DefaultPlanId = "STARTER_LOAN";

        [SerializeField] private float interactDistance = 6f;
        [SerializeField] private string npcName = "Ape Loan Broker";

        private bool playerNearby;
        private LoanSharkApeNpc boundNpc;

        private void Awake()
        {
            Collider2D col = GetComponent<Collider2D>();
            col.isTrigger = true;
            if (col is BoxCollider2D box)
            {
                box.size = new Vector2(2.2f, 2.2f);
            }

            boundNpc = GetComponent<LoanSharkApeNpc>();
        }

        private void OnDisable()
        {
            InteractionManager.Instance?.UnregisterCandidate(this);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!IsPlayerCollider(other))
            {
                return;
            }

            playerNearby = true;
            InteractionManager.Instance?.RegisterCandidate(
                this,
                transform,
                CanInteract,
                Interact,
                CityIndoorShopInteractPriorityRules.LoanSharkInteriorNpcPriority);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!IsPlayerCollider(other))
            {
                return;
            }

            playerNearby = false;
            InteractionManager.Instance?.UnregisterCandidate(this);
        }

        private bool CanInteract()
        {
            Transform player = ResolvePlayerTransform();
            if (player == null)
            {
                return false;
            }

            float dist = Vector3.Distance(transform.position, player.position);
            return playerNearby || dist <= interactDistance;
        }

        private void Interact()
        {
            CityFinanceSystem finance = LoanSharkFinanceResolveBridge.ResolveFinance();
            LoanSharkFinanceEnsureBridge.EnsureInitialized(finance);
            if (finance == null)
            {
                ShowMessage($"{npcName}: Finance system not ready.");
                return;
            }

            boundNpc?.SetInteractionEnabled(true);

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

        private static bool IsPlayerCollider(Collider2D other)
        {
            return other != null
                && (other.CompareTag("Player") || other.GetComponentInParent<PlayerStats>() != null);
        }

        private static void ShowMessage(string message)
        {
            if (UIManager.Instance != null)
            {
                UIManager.Instance.ShowPrompt(message);
            }
            else
            {
                Debug.Log("[LoanSharkApeCity] " + message);
            }
        }
    }
}
