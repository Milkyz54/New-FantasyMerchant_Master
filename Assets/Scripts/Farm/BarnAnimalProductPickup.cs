using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>World pickup in the barn when a slot is <see cref="AnimalFarmSlotPhase.ReadyToCollect"/> — press E to run <see cref="AnimalFarmSystem.TryCollectSlot"/>.</summary>
    [DisallowMultipleComponent]
    public class BarnAnimalProductPickup : MonoBehaviour
    {
        [SerializeField] private string playerTag = "Player";
        [SerializeField] private int interactPriority = 8;
        [SerializeField, Min(0.1f)] private float promptIntervalSeconds = 0.75f;

        private string penInstanceGuid = string.Empty;
        private int slotIndex;
        private string productItemId = string.Empty;
        private bool playerNearby;

        public string ProductItemId => productItemId;

        private float nextPromptTime;

        public void Configure(string penGuid, int slot, string productId)
        {
            penInstanceGuid = string.IsNullOrWhiteSpace(penGuid) ? string.Empty : penGuid.Trim();
            slotIndex = slot;
            productItemId = string.IsNullOrWhiteSpace(productId) ? string.Empty : productId.Trim();
            EnsureVisual();
            EnsureCollider();
        }

        private void EnsureCollider()
        {
            BoxCollider2D box = GetComponent<BoxCollider2D>();
            if (box == null)
            {
                box = gameObject.AddComponent<BoxCollider2D>();
            }

            box.isTrigger = true;
            box.size = new Vector2(1.15f, 1.15f);
        }

        private void EnsureVisual()
        {
            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr == null)
            {
                sr = gameObject.AddComponent<SpriteRenderer>();
            }

            Texture2D t = Texture2D.whiteTexture;
            sr.sprite = Sprite.Create(t, new Rect(0f, 0f, t.width, t.height), new Vector2(0.5f, 0.5f), 64f);
            sr.color = new Color(0.1f, 0.88f, 1f, 1f);
            sr.sortingOrder = 65;
            transform.localScale = new Vector3(1.35f, 1.35f, 1f);
        }

        private void OnDisable()
        {
            InteractionManager.Instance?.UnregisterCandidate(this);
        }

        private void Update()
        {
            if (!playerNearby)
            {
                return;
            }

            InteractionManager.Instance?.RegisterCandidate(this, transform, CanInteract, Interact, interactPriority);
            if (Time.time >= nextPromptTime)
            {
                string label = ItemDatabase.GetItemDisplayName(productItemId);
                UIManager.Instance?.ShowPrompt($"Press E to collect {label} x1");
                nextPromptTime = Time.time + promptIntervalSeconds;
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other != null && other.CompareTag(playerTag))
            {
                playerNearby = true;
                InteractionManager.Instance?.RegisterCandidate(this, transform, CanInteract, Interact, interactPriority);
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other != null && other.CompareTag(playerTag))
            {
                playerNearby = false;
                InteractionManager.Instance?.UnregisterCandidate(this);
            }
        }

        private bool CanInteract()
        {
            return playerNearby && isActiveAndEnabled;
        }

        private void Interact()
        {
            AnimalFarmSystem afs = AnimalFarmSystem.Instance;
            if (afs == null || !afs.TryCollectSlot(penInstanceGuid, slotIndex, out int qty))
            {
                UIManager.Instance?.ShowPrompt("No product ready or hero bag full.");
                return;
            }

            UIManager.Instance?.ShowPrompt($"Collected {ItemDatabase.GetItemDisplayName(productItemId)} x{qty}.");
            HeroWork.Collect(productItemId, transform.position);
            Destroy(gameObject);
        }
    }
}
