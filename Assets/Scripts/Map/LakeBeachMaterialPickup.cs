using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Inventory;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>§L10.4 — กด E เก็บหอย/ปลาดาวบนชายหาด Lake.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Collider2D))]
    public sealed class LakeBeachMaterialPickup : MonoBehaviour
    {
        [SerializeField] private string itemId = "shell";

        public string ItemId => itemId;
        [SerializeField] private int interactPriority = 48;

        private bool playerNearby;

        public void Configure(string pickupItemId)
        {
            if (!string.IsNullOrWhiteSpace(pickupItemId))
            {
                itemId = pickupItemId.Trim();
            }
        }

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
            UIManager.Instance?.ShowPrompt(string.Empty);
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
                PickUp,
                interactPriority);
            string name = ItemDatabase.GetItemDisplayName(itemId);
            UIManager.Instance?.ShowPrompt($"Press E to pick up {name}");
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!IsPlayer(other))
            {
                return;
            }

            playerNearby = false;
            InteractionManager.Instance?.UnregisterCandidate(this);
            UIManager.Instance?.ShowPrompt(string.Empty);
        }

        private void PickUp()
        {
            if (!playerNearby)
            {
                return;
            }

            ItemDatabase.EnsureLoaded();

            // Into the hero bag, which is what [I] shows — the legacy InventorySystem is invisible there.
            if (!WorldItemPickupHeroBagBridge.TryCollectToActiveHeroBag(itemId, 1))
            {
                return;
            }

            LakeBeachMaterialDailyRules.MarkTaken(gameObject.scene.name, transform.position);
            string name = ItemDatabase.GetItemDisplayName(itemId);
            UIManager.Instance?.ShowPrompt($"Picked up {name}");
            Farm.HeroWork.ByHand(transform.position);
            Destroy(gameObject);
        }

        private bool IsPlayer(Collider2D other)
        {
            return other != null &&
                   (other.CompareTag("Player") || other.transform.CompareTag("Player"));
        }
    }
}
