using FantasyMerchant.Core;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>§Dg2 — E at stairs ascends (no full clear required) or exits on floor 10.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Collider2D))]
    public sealed class DungeonFloorStairsInteractable : MonoBehaviour
    {
        [SerializeField] private string playerTag = "Player";
        [SerializeField] private int interactPriority = 11;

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

            // §3b: the way down is earned. Clearing the mobs only opens the boss door; the stairs wait
            // for the floor boss to fall. The always-open escape exit (^) is a separate interactable, so
            // the player is never stranded.
            if (!DungeonFloorBossRules.CanUseStairs(DungeonFloorBossHost.IsFloorBossDefeated))
            {
                return false;
            }

            int floor = DungeonSystem.Instance.CurrentFloor;
            return DungeonFloorAscendRules.CanAscendViaStairs(floor) ||
                   DungeonFloorAscendRules.CanExitViaStairsOnMaxFloor(floor);
        }

        private void Interact()
        {
            if (!CanInteract() || DungeonSystem.Instance == null)
            {
                RefreshPrompt();
                return;
            }

            if (DungeonFloorAscendAuthority.TryAscendViaStairs(DungeonSystem.Instance))
            {
                UIManager.Instance?.ShowPrompt($"Floor {DungeonSystem.Instance.CurrentFloor}");
                return;
            }

            RefreshPrompt();
        }

        private void RefreshPrompt()
        {
            if (!playerNearby || DungeonSystem.Instance == null)
            {
                return;
            }

            int floor = DungeonSystem.Instance.CurrentFloor;
            UIManager.Instance?.ShowPrompt(DungeonFloorWarpLayoutRules.GetAscendPrompt(floor));
        }

        private bool IsPlayerCollider(Collider2D other)
        {
            return other != null &&
                   (other.CompareTag(playerTag) || other.transform.CompareTag(playerTag));
        }
    }
}
