using FantasyMerchant.Core;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.House
{
    /// <summary>
    /// Press <c>E</c> near a placed TV (via <see cref="InteractionManager"/>) to open news.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Collider2D))]
    public sealed class TVInteraction : MonoBehaviour
    {
        [SerializeField] private string playerTag = "Player";
        private string tvItemId;
        private bool isPlayerNearby;
        private Transform playerTransform;

        public void Configure(string itemId)
        {
            tvItemId = itemId;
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
                priority: 50);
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
            return isPlayerNearby || IsPlayerInRange();
        }

        private void Interact()
        {
            _ = tvItemId;
            TVNewsSystem.EnsureHost();
            TVNewsSystem sys = TVNewsSystem.Instance;
            if (sys == null)
            {
                return;
            }

            sys.EnsureNewsForCurrentDay();
            TVNewsPanel.ShowNews();
            WindowReach.Keep(this, () => TVNewsPanel.IsShown, TVNewsPanel.HideNews);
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
