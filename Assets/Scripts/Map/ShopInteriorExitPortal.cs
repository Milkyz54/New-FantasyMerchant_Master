using FantasyMerchant.Core;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>Inside a shop interior — E returns to CityIndoor at the saved door position.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Collider2D))]
    public sealed class ShopInteriorExitPortal : MonoBehaviour
    {
        [SerializeField] private string playerTag = "Player";
        [SerializeField] private int interactPriority = 25;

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
            if (!IsPlayerCollider(other))
            {
                return;
            }

            playerNearby = true;
            InteractionManager.Instance?.RegisterCandidate(
                this,
                transform,
                () => playerNearby,
                ExitToCityIndoor,
                interactPriority);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!IsPlayerCollider(other))
            {
                return;
            }

            playerNearby = false;
            InteractionManager.Instance?.UnregisterCandidate(this);
        }

        public static void ExitToCityIndoor()
        {
            // Without a remembered entry spot this used to hand back Vector3.zero, dropping the hero in
            // the middle of CityIndoor instead of at the shop they just walked out of.
            Vector3 ret = ShopInteriorReturnAnchorBridge.ResolveCityReturnPosition(
                ShopNavContext.HasReturn,
                ShopNavContext.CityReturnWorldPosition);
            ShopNavContext.Clear();
            ZoneSceneTeleport.LoadSceneWithReturn(CityNavContext.CityIndoorSceneName, ret);
        }

        private bool IsPlayerCollider(Collider2D other)
        {
            return other != null &&
                   (other.CompareTag(playerTag) || other.transform.CompareTag(playerTag));
        }
    }
}
