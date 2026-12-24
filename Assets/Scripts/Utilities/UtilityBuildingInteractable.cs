using FantasyMerchant.Core;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Utilities
{
    [DisallowMultipleComponent]
    public sealed class UtilityBuildingInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private UtilityServiceId serviceId = UtilityServiceId.Electricity;
        [SerializeField] private int interactionPriority = 12;
        [SerializeField] private Color buildingColor = new Color(0.55f, 0.55f, 0.6f, 1f);

        private bool playerNearby;

        public UtilityServiceId ServiceId => serviceId;

        public void Configure(UtilityServiceId id, Vector3 worldPosition, Color color)
        {
            serviceId = id;
            buildingColor = color;
            transform.position = worldPosition;
            EnsureVisual();
        }

        private void Awake()
        {
            EnsureVisual();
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
            UIManager.Instance?.ShowPrompt("Press E — Utility building");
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
            UtilitiesManager.GetOrCreateForTests();
            UtilityService service = UtilitiesManager.Instance?.GetUaService(serviceId);
            UtilityServicePanel.EnsureInstance().Open(service);
            UtilityServicePanel.KeepNear(this);
        }

        private bool CanInteract()
        {
            return playerNearby;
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
            sr.color = buildingColor;
            sr.sortingOrder = 4;

            BoxCollider2D box = GetComponent<BoxCollider2D>();
            if (box == null)
            {
                box = gameObject.AddComponent<BoxCollider2D>();
            }

            box.isTrigger = true;
            box.size = new Vector2(1.6f, 1.6f);
        }

        private static bool IsPlayer(Collider2D other)
        {
            return other != null && (other.CompareTag("Player") || other.transform.CompareTag("Player"));
        }
    }
}
