using FantasyMerchant.Core;
using FantasyMerchant.Player;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>Yellow shop facade on CityIndoor — press E to enter Ape loan interior.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Collider2D))]
    public sealed class LoanSharkShopEntrance : MonoBehaviour
    {
        [SerializeField] private string playerTag = "Player";
        [SerializeField] private int interactPriority = CityIndoorShopInteractPriorityRules.LoanSharkFacadePriority;

        private bool playerNearby;

        private void Awake()
        {
            BoxCollider2D col = GetComponent<BoxCollider2D>();
            col.isTrigger = true;
            if (col.size.x < 0.1f)
            {
                col.size = new Vector2(2.8f, 2.2f);
            }
        }

        private void Start() => ShopHoursBoard.Hang(gameObject);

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
                EnterShop,
                interactPriority);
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

        private void EnterShop()
        {
            if (!playerNearby || !ShopHoursBoard.Admits(gameObject))
            {
                return;
            }

            Vector3 ret = transform.position;
            ret.z = 0f;
            LoanSharkShopInteriorManager.Instance?.TryEnterFromDoor(ret);
        }

        private bool IsPlayer(Collider2D other)
        {
            return other != null &&
                   (other.CompareTag(playerTag) || other.GetComponentInParent<PlayerStats>() != null);
        }
    }
}
