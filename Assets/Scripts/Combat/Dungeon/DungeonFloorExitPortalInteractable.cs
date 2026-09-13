using FantasyMerchant.Core;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>E at layout ExitPortal (gray/blue tile) — returns to Forest at saved position.</summary>
    [DisallowMultipleComponent]
    public sealed class DungeonFloorExitPortalInteractable : MonoBehaviour
    {
        [SerializeField] private string playerTag = "Player";
        [SerializeField] private int interactPriority = 12;

        private bool playerNearby;

        private void OnDisable()
        {
            InteractionManager.Instance?.UnregisterCandidate(this);
            UIManager.Instance?.ShowPrompt(string.Empty);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!IsPlayerCollider(other))
            {
                return;
            }

            playerNearby = true;
            UIManager.Instance?.ShowPrompt(DungeonFloorExitPortalInteractRules.ExitPrompt);
            InteractionManager.Instance?.RegisterCandidate(
                this,
                transform,
                CanInteract,
                Interact,
                interactPriority);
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
            return playerNearby && DungeonSystem.Instance != null;
        }

        private void Interact()
        {
            if (!CanInteract())
            {
                return;
            }

            DungeonSystem.Instance.RequestExitFromDungeon();
            UIManager.Instance?.ShowPrompt(string.Empty);
        }

        private static bool IsPlayerCollider(Collider2D other)
        {
            return other != null &&
                   (other.CompareTag("Player") || other.transform.CompareTag("Player"));
        }
    }
}
