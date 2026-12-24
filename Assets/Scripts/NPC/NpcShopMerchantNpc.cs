using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.NPC
{
    [RequireComponent(typeof(Collider2D))]
    public class NpcShopMerchantNpc : MonoBehaviour
    {
        [SerializeField] private string playerTag = "Player";
        [SerializeField] private NpcMerchantShopKind merchantShopKind = NpcMerchantShopKind.SeedShop;

        public NpcMerchantShopKind MerchantShopKind => merchantShopKind;

        public void Configure(NpcMerchantShopKind kind)
        {
            merchantShopKind = kind;
        }

        private bool _playerInRange;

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
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!IsPlayerCollider(other))
            {
                return;
            }

            _playerInRange = true;
            InteractionManager.Instance?.RegisterCandidate(this, transform, CanInteract, Interact, priority: 55);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!IsPlayerCollider(other))
            {
                return;
            }

            _playerInRange = false;
            InteractionManager.Instance?.UnregisterCandidate(this);
        }

        private bool CanInteract()
        {
            return _playerInRange;
        }

        private void Interact()
        {
            if (!_playerInRange || NpcShopPanel.Instance == null)
            {
                return;
            }

            NpcShopWanderPauseBridge.PendingMerchantAnchor = transform;
            NpcShopPanel.Instance.Open(merchantShopKind);
            NpcShopPanel.Instance.KeepNear(this);
        }

        private bool IsPlayerCollider(Collider2D other)
        {
            if (other == null)
            {
                return false;
            }

            return other.CompareTag(playerTag) || other.transform.CompareTag(playerTag);
        }
    }
}
