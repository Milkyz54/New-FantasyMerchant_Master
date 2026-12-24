using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.NPC
{
    /// <summary>E-key Zincrae talk + mushroom gift at Night Market (§HS10).</summary>
    [DisallowMultipleComponent]
    public sealed class ZincraeNightMarketInteractable : MonoBehaviour
    {
        private const int InteractionPriority = 13;

        [SerializeField] private float interactDistance = 5f;
        private bool playerNearby;

        private void Awake()
        {
            Collider2D col = GetComponent<Collider2D>();
            if (col != null)
            {
                col.isTrigger = true;
            }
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
                InteractionPriority);
            UIManager.Instance?.ShowPrompt("Press E — Zincrae (mushroom gifts)");
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!IsPlayerCollider(other))
            {
                return;
            }

            playerNearby = false;
            InteractionManager.Instance?.UnregisterCandidate(this);
            UIManager.Instance?.ShowPrompt(string.Empty);
        }

        private bool CanInteract()
        {
            NightMarketController market = Object.FindFirstObjectByType<NightMarketController>(FindObjectsInactive.Include);
            if (market == null || !market.IsNightMarketOpen)
            {
                return false;
            }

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
            ZincraeDialogController.ShowGreeting();
            ZincraeGiftUiBridge.OpenGiftMenu();
            WindowReach.Keep(this, () => ZincraeGiftUiBridge.IsMenuOpen, ZincraeGiftUiBridge.CloseGiftMenu);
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
    }
}
