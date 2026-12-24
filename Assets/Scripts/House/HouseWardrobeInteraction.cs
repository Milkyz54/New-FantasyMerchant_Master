using FantasyMerchant.Core;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.House
{
    /// <summary>Press E at home wardrobe to open storage panel (§HS9).</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Collider2D))]
    public sealed class HouseWardrobeInteraction : MonoBehaviour
    {
        [SerializeField] private string playerTag = "Player";
        private string wardrobeItemId;
        private bool isPlayerNearby;
        private Transform playerTransform;

        public void Configure(string itemId)
        {
            wardrobeItemId = itemId;
        }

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
            return HouseInteriorManager.Instance != null && HouseInteriorManager.Instance.IsInsideHouse &&
                (isPlayerNearby || IsPlayerInRange());
        }

        private void Interact()
        {
            _ = wardrobeItemId;
            HouseWardrobePanel.EnsureHost();
            HouseWardrobePanel.Instance?.Open();
            WindowReach.Keep(this, () => HouseWardrobePanel.IsOpen, HouseWardrobePanel.CloseIfOpen);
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
