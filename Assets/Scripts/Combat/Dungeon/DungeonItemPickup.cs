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

        private InventorySystem inventory;
        private bool playerNearby;
        private float nextPromptTime;

        public void Initialize(string newItemId, int newAmount, InventorySystem targetInventory)
        {
            itemId = string.IsNullOrWhiteSpace(newItemId) ? itemId : newItemId;
            amount = Mathf.Max(1, newAmount);
            inventory = targetInventory;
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
                UIManager.Instance?.ShowPrompt($"Press E to collect {ItemDatabase.GetItemDisplayName(itemId)} x{amount}");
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
            InventorySystem targetInventory = inventory != null ? inventory : InventorySystem.Instance;
            if (targetInventory == null)
            {
                InventorySystem[] inventories = UnityEngine.Object.FindObjectsByType<InventorySystem>(FindObjectsSortMode.None);
                if (inventories != null && inventories.Length > 0)
                {
                    targetInventory = inventories[0];
                }
            }

            if (targetInventory == null)
            {
                GameObject runtimeInventoryHost = GameObject.Find(nameof(InventorySystem)) ?? new GameObject(nameof(InventorySystem));
                targetInventory = runtimeInventoryHost.GetComponent<InventorySystem>();
                if (targetInventory == null)
                {
                    targetInventory = runtimeInventoryHost.AddComponent<InventorySystem>();
                    targetInventory.Initialize();
                }
            }

            if (targetInventory == null)
            {
                return;
            }

            targetInventory.AddItem(itemId, amount);
            int collectedAmount = Mathf.Max(1, amount);
            TotalCollectedCount += collectedAmount;
            DailyCollectedCount += collectedAmount;
            UIManager.Instance?.ShowPrompt($"Collected: {ItemDatabase.GetItemDisplayName(itemId)} x{amount}");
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
