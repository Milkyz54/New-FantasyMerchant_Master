using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Inventory;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class WildMushroomPickup : MonoBehaviour, IInteractable
    {
        [SerializeField] private int interactionPriority = 12;
        [SerializeField] private string entryId = string.Empty;
        [SerializeField] private string itemId = string.Empty;

        private bool playerNearby;

        public void Configure(WildMushroomSpawnEntry entry)
        {
            if (entry == null)
            {
                return;
            }

            entryId = entry.entryId;
            itemId = entry.itemId;
            ApplyColor();
        }

        private void Awake()
        {
            EnsureCollider();
            ApplyColor();
        }

        private void OnEnable()
        {
            TryRegisterIfPlayerInside();
        }

        private void OnDisable()
        {
            InteractionManager.Instance?.UnregisterCandidate(this);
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
                CanInteract,
                Interact,
                interactionPriority);
            string name = ItemDatabase.GetItemDisplayName(WildMushroomSpawnRules.ResolveBagItemId(itemId));
            UIManager.Instance?.ShowPrompt($"Press E to pick {name}");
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

        public void Interact()
        {
            if (WildMushroomSpawnRules.IsPoisonous(itemId))
            {
                UIManager.Instance?.ShowPrompt("This mushroom is poisonous! Cannot pick up.");
                return;
            }

            // Into the hero bag, which is what [I] shows — the legacy InventorySystem is invisible there.
            string bagItemId = WildMushroomSpawnRules.ResolveBagItemId(itemId);
            if (!WorldItemPickupHeroBagBridge.TryCollectToActiveHeroBag(bagItemId, 1))
            {
                return;
            }

            WildMushroomWorldState.TryRemove(entryId);
            string name = ItemDatabase.GetItemDisplayName(bagItemId);
            UIManager.Instance?.ShowPrompt($"Picked {name}");
            Destroy(gameObject);
        }

        private bool CanInteract() => playerNearby;

        private void ApplyColor()
        {
            SpriteRenderer sr = EnsureSpriteRenderer();
            if (sr == null)
            {
                return;
            }

            sr.sprite = GetWhiteSprite();
            sr.sortingOrder = 55;
            if (WildMushroomSpawnRules.IsPoisonous(itemId))
            {
                sr.color = new Color(0.85f, 0.1f, 0.15f, 1f);
            }
            else if (string.Equals(itemId, WildMushroomSpawnRules.GoldenMushroomId, System.StringComparison.OrdinalIgnoreCase))
            {
                sr.color = new Color(0.95f, 0.85f, 0.15f, 1f);
            }
            else if (string.Equals(itemId, WildMushroomSpawnRules.RedMushroomId, System.StringComparison.OrdinalIgnoreCase))
            {
                sr.color = new Color(0.9f, 0.25f, 0.2f, 1f);
            }
            else
            {
                sr.color = new Color(0.55f, 0.35f, 0.18f, 1f);
            }

            transform.localScale = WildMushroomSpawnRules.IsPoisonous(itemId)
                ? new Vector3(0.85f, 0.85f, 1f)
                : new Vector3(0.7f, 0.7f, 1f);
        }

        private SpriteRenderer EnsureSpriteRenderer()
        {
            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                return sr;
            }

            return gameObject.AddComponent<SpriteRenderer>();
        }

        private void EnsureCollider()
        {
            if (GetComponent<Collider2D>() == null)
            {
                CircleCollider2D col = gameObject.AddComponent<CircleCollider2D>();
                col.isTrigger = true;
                col.radius = 0.45f;
            }

            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            if (rb == null)
            {
                rb = gameObject.AddComponent<Rigidbody2D>();
            }

            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.simulated = true;
        }

        private void TryRegisterIfPlayerInside()
        {
            Collider2D col = GetComponent<Collider2D>();
            if (col == null)
            {
                return;
            }

            ContactFilter2D filter = new ContactFilter2D { useTriggers = true };
            Collider2D[] hits = new Collider2D[4];
            int count = col.Overlap(filter, hits);
            for (int i = 0; i < count; i++)
            {
                if (IsPlayer(hits[i]))
                {
                    OnTriggerEnter2D(hits[i]);
                    return;
                }
            }
        }

        private static bool IsPlayer(Collider2D other) =>
            other != null && (other.CompareTag("Player") || other.transform.CompareTag("Player"));

        private static Sprite s_white;

        private static Sprite GetWhiteSprite()
        {
            if (s_white != null)
            {
                return s_white;
            }

            Texture2D t = Texture2D.whiteTexture;
            s_white = Sprite.Create(t, new Rect(0f, 0f, t.width, t.height), new Vector2(0.5f, 0.5f), 4f);
            return s_white;
        }
    }
}
