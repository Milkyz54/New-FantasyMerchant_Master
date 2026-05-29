using FantasyMerchant.Core;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>§Dg2 — E at descend warp returns to previous floor.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Collider2D))]
    public sealed class DungeonFloorDescendWarpInteractable : MonoBehaviour
    {
        [SerializeField] private string playerTag = "Player";
        [SerializeField] private int interactPriority = 10;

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
            RefreshPrompt();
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
            if (!playerNearby || DungeonSystem.Instance == null)
            {
                return false;
            }

            return DungeonFloorAscendRules.CanDescendViaStairs(DungeonSystem.Instance.CurrentFloor);
        }

        private void Interact()
        {
            if (!CanInteract() || DungeonSystem.Instance == null)
            {
                RefreshPrompt();
                return;
            }

            if (DungeonFloorAscendAuthority.TryDescendViaStairs(DungeonSystem.Instance))
            {
                UIManager.Instance?.ShowPrompt($"Floor {DungeonSystem.Instance.CurrentFloor}");
            }

            RefreshPrompt();
        }

        private void RefreshPrompt()
        {
            if (!playerNearby || DungeonSystem.Instance == null)
            {
                return;
            }

            UIManager.Instance?.ShowPrompt(DungeonFloorWarpLayoutRules.GetDescendPrompt(DungeonSystem.Instance.CurrentFloor));
        }

        private bool IsPlayerCollider(Collider2D other)
        {
            return other != null &&
                   (other.CompareTag(playerTag) || other.transform.CompareTag(playerTag));
        }
    }
}
