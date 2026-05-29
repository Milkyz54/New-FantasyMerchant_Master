using FantasyMerchant.Core;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>Floor 1 only — E at ^ down path returns to Forest.</summary>
    [DisallowMultipleComponent]
    public sealed class DungeonFloorEscapeExitInteractable : MonoBehaviour
    {
        [SerializeField] private string playerTag = "Player";
        [SerializeField] private int interactPriority = 15;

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
            UIManager.Instance?.ShowPrompt(DungeonFloorEscapeExitInteractRules.Floor1ExitPrompt);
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

            return DungeonFloorEscapeExitInteractRules.CanExitDungeonViaDownPath(
                DungeonSystem.Instance.CurrentFloor);
        }

        private void Interact()
        {
            if (!CanInteract() || DungeonSystem.Instance == null)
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
