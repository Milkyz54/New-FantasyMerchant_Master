using FantasyMerchant.Core;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.House
{
    /// <summary>
    /// Press <c>E</c> (via <see cref="InteractionManager"/>) near the bed to open <see cref="SleepPanel"/>.
    /// Sets <see cref="HouseInteriorRuntimeState"/> so the player wakes at the bed anchor.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Collider2D))]
    public sealed class BedInteraction : MonoBehaviour
    {
        [SerializeField] private string playerTag = "Player";
        [SerializeField] private SleepPanel sleepPanel;

        private bool isPlayerNearby;
        private Transform playerTransform;

        private void Awake()
        {
            Collider2D c = GetComponent<Collider2D>();
            c.isTrigger = true;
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

            isPlayerNearby = true;
            playerTransform = other.transform;
            InteractionManager.Instance?.RegisterCandidate(
                this,
                transform,
                CanInteract,
                Interact,
                priority: 55);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!IsPlayerCollider(other))
            {
                return;
            }

            isPlayerNearby = false;
            InteractionManager.Instance?.UnregisterCandidate(this);
        }

        private bool CanInteract()
        {
            ResolveSleepPanel();
            return sleepPanel != null && (isPlayerNearby || IsPlayerInRange());
        }

        private void Interact()
        {
            ResolveSleepPanel();
            if (sleepPanel == null)
            {
                return;
            }

            HouseInteriorRuntimeState.SetPendingWakeWorldPosition(transform.position);
            sleepPanel.Show();
            SleepPanel shown = sleepPanel;
            WindowReach.Keep(this, () => shown != null && shown.gameObject.activeInHierarchy, shown.Hide);
        }

        private void ResolveSleepPanel()
        {
            if (sleepPanel != null)
            {
                return;
            }

            sleepPanel = UnityEngine.Object.FindFirstObjectByType<SleepPanel>(FindObjectsInactive.Include);
        }

        private bool IsPlayerInRange()
        {
            if (playerTransform == null)
            {
                return false;
            }

            return Vector2.Distance(playerTransform.position, transform.position) <= 2.5f;
        }

        private bool IsPlayerCollider(Collider2D other)
        {
            return other != null && (other.CompareTag(playerTag) || other.transform.CompareTag(playerTag));
        }
    }
}
