using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class WinterForestDeerInteract : MonoBehaviour, IInteractable
    {
        [SerializeField] private int interactionPriority = 11;
        private string entryId = string.Empty;
        private bool playerNearby;

        public void Configure(WinterForestSpawnEntry entry)
        {
            if (entry == null)
            {
                return;
            }

            entryId = entry.entryId;
            ApplyVisual();
        }

        private void Awake()
        {
            EnsureCollider();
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
            UIManager.Instance?.ShowPrompt("Press E to hunt Deer (Deer Meat)");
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
            InventorySystem inv = InventorySystem.Instance ??
                FindFirstObjectByType<InventorySystem>(FindObjectsInactive.Include);
            if (inv == null)
            {
                UIManager.Instance?.ShowPrompt("Inventory unavailable");
                return;
            }

            inv.AddItem(WinterForestSpawnRules.DeerMeatId, 1);
            WinterForestWorldState.TryRemove(entryId);
            UIManager.Instance?.ShowPrompt("Collected Deer Meat");
            Destroy(gameObject);
        }

        private bool CanInteract() => playerNearby;

        private void ApplyVisual()
        {
            SpriteRenderer sr = GetComponent<SpriteRenderer>() ?? gameObject.AddComponent<SpriteRenderer>();
            sr.sprite = GetWhiteSprite();
            sr.color = new Color(0.78f, 0.48f, 0.22f, 1f);
            sr.sortingOrder = 58;
            transform.localScale = new Vector3(1.45f, 1.45f, 1f);
        }

        private void EnsureCollider()
        {
            if (GetComponent<Collider2D>() == null)
            {
                CircleCollider2D col = gameObject.AddComponent<CircleCollider2D>();
                col.isTrigger = true;
                col.radius = 0.85f;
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
