using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Fishing
{
    /// <summary>Noland ที่เคาน์เตอร์ร้าน Lake — เปิด <see cref="NpcShopPanel"/> แบบร้าน NPC เดิม (§L10).</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Collider2D))]
    public sealed class NolandLakeMerchantNpc : MonoBehaviour
    {
        [SerializeField] private string playerTag = "Player";

        private bool playerNearby;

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
            if (!IsPlayer(other))
            {
                return;
            }

            playerNearby = true;
            InteractionManager.Instance?.RegisterCandidate(
                this,
                transform,
                () => playerNearby,
                OpenShop,
                priority: 56);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!IsPlayer(other))
            {
                return;
            }

            playerNearby = false;
            InteractionManager.Instance?.UnregisterCandidate(this);
        }

        private void OpenShop()
        {
            if (!playerNearby)
            {
                return;
            }

            NpcShopWanderPauseBridge.PendingMerchantAnchor = transform;
            LakeNolandShopOpenGuard.OpenNolandShop(this);
        }

        private bool IsPlayer(Collider2D other)
        {
            return other != null &&
                   (other.CompareTag(playerTag) || other.transform.CompareTag(playerTag));
        }
    }
}
