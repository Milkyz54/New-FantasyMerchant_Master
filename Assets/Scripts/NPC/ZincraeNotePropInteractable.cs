using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.NPC
{
    /// <summary>Zincrae note when she does not spawn (§HS11).</summary>
    [DisallowMultipleComponent]
    public sealed class ZincraeNotePropInteractable : MonoBehaviour
    {
        private const int InteractionPriority = 12;
        private const string NoteDialog =
            "I'm busy tonight.\nSee you next time.\n— Z";

        [SerializeField] private float interactDistance = 4f;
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
            UIManager.Instance?.ShowPrompt("Press E — Zincrae left a note");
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

            return playerNearby || Vector3.Distance(transform.position, player.position) <= interactDistance;
        }

        private void Interact()
        {
            ZincraeNoteBusyPopupBridge.ShowBusyTonight(NoteDialog);
            WindowReach.Keep(this, () => ZincraeBossHeartGachaResultPanel.IsShown, ZincraeBossHeartGachaResultPanel.DismissIfVisible);
            UIManager.Instance?.ShowPrompt(NoteDialog);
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
