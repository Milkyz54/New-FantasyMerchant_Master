using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    public class DungeonItemPickup : MonoBehaviour
    {
        public static int TotalCollectedCount { get; private set; }
        public static int DailyCollectedCount { get; private set; }

        [SerializeField] private string itemId = "LOOT_HERB";
        [SerializeField, Min(1)] private int amount = 1;
        [SerializeField] private string playerTag = "Player";
        [SerializeField, Min(0.1f)] private float promptIntervalSeconds = 0.75f;

        public string ItemId => itemId;

        private bool playerNearby;
        private float nextPromptTime;

        public void Initialize(string newItemId, int newAmount, InventorySystem targetInventory)
        {
            itemId = string.IsNullOrWhiteSpace(newItemId) ? itemId : newItemId;
            amount = Mathf.Max(1, newAmount);
        }

        private void Awake()
        {
            EnsureCollider();
            EnsureVisual();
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

            InteractionManager.Instance?.RegisterCandidate(this, transform, CanInteract, Collect, priority: 90);
            if (Time.time >= nextPromptTime)
            {
                if (DungeonItemPickupHeroBagBridge.CanCollectToActiveHeroBag(itemId, amount))
                {
                    UIManager.Instance?.ShowPrompt(
                        $"Press E to collect {ItemDatabase.GetItemDisplayName(itemId)} x{amount}");
                }
                else
                {
                    UIManager.Instance?.ShowPrompt(
                        $"Bag full — cannot collect {ItemDatabase.GetItemDisplayName(itemId)} x{amount}");
                }

                nextPromptTime = Time.time + promptIntervalSeconds;
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other != null && other.CompareTag(playerTag))
            {
                playerNearby = true;
                InteractionManager.Instance?.RegisterCandidate(this, transform, CanInteract, Collect, priority: 90);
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

        private void Collect()
        {
            if (!DungeonItemPickupHeroBagBridge.TryCollectToActiveHeroBag(itemId, amount))
            {
                return;
            }

            int collectedAmount = Mathf.Max(1, amount);
            TotalCollectedCount += collectedAmount;
            DailyCollectedCount += collectedAmount;
            Farm.HeroWork.ByHand(transform.position);
            InteractionManager.Instance?.UnregisterCandidate(this);
            Destroy(gameObject);
        }

        public static void ResetDailyCollectedCount()
        {
            DailyCollectedCount = 0;
        }

        private void EnsureCollider()
        {
            CircleCollider2D col = GetComponent<CircleCollider2D>();
            if (col == null)
            {
                col = gameObject.AddComponent<CircleCollider2D>();
            }

            col.isTrigger = true;
            col.radius = 0.45f;
        }

        private void EnsureVisual()
        {
            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr == null)
            {
                sr = gameObject.AddComponent<SpriteRenderer>();
            }

            sr.sprite = CreatePickupSprite();
            sr.color = new Color(1f, 0.9f, 0.2f, 1f);
            sr.sortingOrder = 30;
            transform.localScale = new Vector3(0.45f, 0.45f, 1f);
        }

        private static Sprite CreatePickupSprite()
        {
            Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            texture.SetPixel(0, 0, Color.white);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
        }
    }
}
